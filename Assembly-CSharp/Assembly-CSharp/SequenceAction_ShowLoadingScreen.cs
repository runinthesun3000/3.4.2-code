using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000E0 RID: 224
[MenuItem(Path = "Actions/Show Loading Screen")]
public class SequenceAction_ShowLoadingScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600054D RID: 1357 RVA: 0x0002C134 File Offset: 0x0002A334
	[Entry]
	public void Open()
	{
		global::UnityEngine.Debug.Log("ShowLoadingScreen: " + this.Show.ToString());
		ScreenManager.Instance.DisplayLoadingScreen(this.Show, "ResetGarage");
		if (!this.Show)
		{
			this.Out.Invoke();
		}
		else
		{
			this.Activate();
		}
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0002C194 File Offset: 0x0002A394
	public override bool Update()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(ScreenManager.Instance.gameObject, "LoadingUI");
		if (objectExactMatch != null && objectExactMatch.activeInHierarchy)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000559 RID: 1369
	[Property]
	public bool Show = true;

	// Token: 0x0400055A RID: 1370
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
