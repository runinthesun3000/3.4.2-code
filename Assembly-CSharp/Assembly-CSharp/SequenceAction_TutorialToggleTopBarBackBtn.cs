using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000102 RID: 258
[MenuItem(Path = "Actions/Tutorial Toggle Top Bar Back Btn")]
public class SequenceAction_TutorialToggleTopBarBackBtn : EB.Sequence.Runtime.Action
{
	// Token: 0x060005B9 RID: 1465 RVA: 0x000066B9 File Offset: 0x000048B9
	[Entry]
	public void EnableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(true);
		this.Enabled.Invoke();
	}

	// Token: 0x060005BA RID: 1466 RVA: 0x000066EA File Offset: 0x000048EA
	[Entry]
	public void DisableBackButton()
	{
		this.Initialize();
		if (this._topBarUI == null)
		{
			return;
		}
		this._topBarUI.ToggleEnableBackButton(false);
		this.Disabled.Invoke();
	}

	// Token: 0x060005BB RID: 1467 RVA: 0x0000671B File Offset: 0x0000491B
	private void Initialize()
	{
		if (this._topBarUI != null)
		{
			return;
		}
		this._topBarUI = ScreenManager.Instance.gameObject.GetComponentInChildren<TopBarUI>();
	}

	// Token: 0x040005E3 RID: 1507
	[Trigger(EditorName = "Enabled")]
	public Trigger Enabled = new Trigger();

	// Token: 0x040005E4 RID: 1508
	[Trigger(EditorName = "Disabled")]
	public Trigger Disabled = new Trigger();

	// Token: 0x040005E5 RID: 1509
	private TopBarUI _topBarUI;
}
