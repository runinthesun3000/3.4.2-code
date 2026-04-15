using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000A1 RID: 161
[MenuItem(Path = "Actions/EnableTutorialHook")]
public class SequenceAction_EnableTutorialHook : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000469 RID: 1129 RVA: 0x00028BE0 File Offset: 0x00026DE0
	[Entry]
	public void Process()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		parameters.alpha = this.alpha;
		parameters.toggleCollidersRecursively = this.toggleCollidersRecursively;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("EnableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("DisableButton", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x00028C64 File Offset: 0x00026E64
	[Entry]
	public void Glow()
	{
		TutorialHook.Parameters parameters = new TutorialHook.Parameters();
		parameters.tutorialId = this.TutorialId;
		GameObject @object = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
		if (this.Enable)
		{
			@object.BroadcastMessage("TutorialHookEnableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			@object.BroadcastMessage("TutorialHookDisableGlow", parameters, SendMessageOptions.DontRequireReceiver);
		}
		this.Finished.Invoke();
	}

	// Token: 0x04000488 RID: 1160
	[Property]
	public bool Enable;

	// Token: 0x04000489 RID: 1161
	[Property]
	public string TutorialId;

	// Token: 0x0400048A RID: 1162
	[Property]
	public float alpha;

	// Token: 0x0400048B RID: 1163
	[Property]
	public bool toggleCollidersRecursively;

	// Token: 0x0400048C RID: 1164
	[Trigger]
	public Trigger Finished = new Trigger();
}
