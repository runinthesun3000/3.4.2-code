using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000B9 RID: 185
[MenuItem(Path = "Actions/Load Current Race Scene")]
public class SequenceAction_LoadCurrentRaceScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060004E0 RID: 1248 RVA: 0x0000580C File Offset: 0x00003A0C
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0002A7D0 File Offset: 0x000289D0
	private IEnumerator LoadAsync()
	{
		string sceneName = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).sceneName;
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(sceneName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(sceneName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x040004E4 RID: 1252
	[Property]
	public bool Additive;

	// Token: 0x040004E5 RID: 1253
	[Property]
	public bool Async;

	// Token: 0x040004E6 RID: 1254
	[Trigger]
	public Trigger Finished = new Trigger();
}
