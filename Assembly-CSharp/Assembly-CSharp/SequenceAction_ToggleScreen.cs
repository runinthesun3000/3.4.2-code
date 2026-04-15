using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F3 RID: 243
[MenuItem(Path = "Actions/Toggle Screen")]
public class SequenceAction_ToggleScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000585 RID: 1413 RVA: 0x000063BB File Offset: 0x000045BB
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenScreen(this.UIScreenName, this.ShowPreviousScreen);
		this.Out.Invoke();
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x0002D898 File Offset: 0x0002BA98
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIScreenName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.CloseScreen(this.UIScreenName);
		this.Out.Invoke();
	}

	// Token: 0x0400059B RID: 1435
	[Property]
	public string UIScreenName;

	// Token: 0x0400059C RID: 1436
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x0400059D RID: 1437
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
