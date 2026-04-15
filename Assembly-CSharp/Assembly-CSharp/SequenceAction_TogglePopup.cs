using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000F1 RID: 241
[MenuItem(Path = "Actions/Toggle Popup")]
public class SequenceAction_TogglePopup : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600057E RID: 1406 RVA: 0x00006333 File Offset: 0x00004533
	[Entry]
	public void Open()
	{
		ScreenManager.Instance.OpenPopup(this.UIPopupName, this.EnableBlocker);
		this.Out.Invoke();
	}

	// Token: 0x0600057F RID: 1407 RVA: 0x0002D810 File Offset: 0x0002BA10
	[Entry]
	public void Close()
	{
		Debug.Log("Closing: " + this.UIPopupName + ", in : " + this.ToString(), new object[0]);
		ScreenManager.Instance.ClosePopup(this.UIPopupName);
		this.Out.Invoke();
	}

	// Token: 0x04000595 RID: 1429
	[Property]
	public string UIPopupName;

	// Token: 0x04000596 RID: 1430
	[Property]
	public bool EnableBlocker;

	// Token: 0x04000597 RID: 1431
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
