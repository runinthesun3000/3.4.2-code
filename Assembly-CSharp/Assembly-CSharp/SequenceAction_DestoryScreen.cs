using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200009D RID: 157
[MenuItem(Path = "Actions/Destroy Screen")]
public class SequenceAction_DestoryScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x0600045E RID: 1118 RVA: 0x00004EF9 File Offset: 0x000030F9
	[Entry]
	public void DestoryAll()
	{
		ScreenManager.Instance.CloseAllScreens();
		ScreenManager.Instance.CloseAllPopups();
		ScreenManager.Instance.ClearPersistentScreens();
		this.Out.Invoke();
	}

	// Token: 0x0600045F RID: 1119 RVA: 0x00028954 File Offset: 0x00026B54
	[Entry]
	public void Destroy()
	{
		switch (this._screenType)
		{
		case 0:
			ScreenManager.Instance.CloseScreen(this.UIScreenName);
			break;
		case 1:
			ScreenManager.Instance.RmvPersistentScreen(this.UIScreenName);
			break;
		case 2:
			ScreenManager.Instance.ClosePopup(this.UIScreenName);
			break;
		case 3:
			ScreenManager.Instance.CloseSocial();
			break;
		}
		this.Out.Invoke();
	}

	// Token: 0x0400047E RID: 1150
	[Property]
	public string UIScreenName;

	// Token: 0x0400047F RID: 1151
	[Property(MapTo = typeof(ScreenManager.SCREEN_TYPE))]
	public int _screenType;

	// Token: 0x04000480 RID: 1152
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
