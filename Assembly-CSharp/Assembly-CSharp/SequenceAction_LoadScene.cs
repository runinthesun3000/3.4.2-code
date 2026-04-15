using System;
using System.Collections;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000BD RID: 189
[MenuItem(Path = "Actions/Load Scene")]
public class SequenceAction_LoadScene : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060004ED RID: 1261 RVA: 0x000058A3 File Offset: 0x00003AA3
	[Entry]
	public void LoadScene()
	{
		base.Parent.StartCoroutine(this.LoadAsync());
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0002A8A4 File Offset: 0x00028AA4
	private IEnumerator LoadAsync()
	{
		if (this.Additive)
		{
			yield return Assets.LoadLevelAdditive(this.LevelName);
		}
		else
		{
			yield return Assets.ForceLoadLevel(this.LevelName);
		}
		this.Finished.Invoke();
		yield break;
	}

	// Token: 0x040004ED RID: 1261
	[Property]
	public string LevelName = string.Empty;

	// Token: 0x040004EE RID: 1262
	[Property]
	public bool Additive;

	// Token: 0x040004EF RID: 1263
	[Property]
	public bool Async;

	// Token: 0x040004F0 RID: 1264
	[Trigger]
	public Trigger Finished = new Trigger();
}
