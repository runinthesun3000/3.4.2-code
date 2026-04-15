using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000124 RID: 292
[MenuItem(Path = "Conditions/Load Main Scene In Tutorial")]
public class SequenceCondition_LoadMainSceneInTutorial : Condition
{
	// Token: 0x06000607 RID: 1543 RVA: 0x0002F870 File Offset: 0x0002DA70
	public override bool Update()
	{
		if (this._tutorialList.Count == 0)
		{
			string[] array = this.TutorialsToLoadMainScene.Split(new char[] { ',' });
			foreach (string text in array)
			{
				this._tutorialList.Add(Convert.ToInt32(text));
			}
		}
		if (this._tutorialList.Contains(TutorialManager.Instance.CurrentTutorialId))
		{
			this.LoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.DonotLoadMainScene.Invoke();
			if (this.onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000658 RID: 1624
	[Trigger(EditorName = "Load Main Scene")]
	public Trigger LoadMainScene = new Trigger();

	// Token: 0x04000659 RID: 1625
	[Trigger(EditorName = "Do Not Load Main Scene")]
	public Trigger DonotLoadMainScene = new Trigger();

	// Token: 0x0400065A RID: 1626
	[Property]
	public string TutorialsToLoadMainScene = string.Empty;

	// Token: 0x0400065B RID: 1627
	[Property]
	public bool onlyTriggerOnce;

	// Token: 0x0400065C RID: 1628
	private List<int> _tutorialList = new List<int>();
}
