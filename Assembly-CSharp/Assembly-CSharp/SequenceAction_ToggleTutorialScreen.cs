using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F5 RID: 245
[MenuItem(Path = "Actions/Toggle Tutorial Screen")]
public class SequenceAction_ToggleTutorialScreen : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600058C RID: 1420 RVA: 0x000063DF File Offset: 0x000045DF
	[Entry]
	public void Open()
	{
		this._isReady = false;
		this._inProgress = false;
		if (Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		this.Activate();
		AudioControl.Pause(true);
	}

	// Token: 0x0600058D RID: 1421 RVA: 0x0002DA78 File Offset: 0x0002BC78
	private void DoOpen()
	{
		if (!ScreenManager.Instance.IsPopupOpen("TutorialUI"))
		{
			GameObject gameObject = ScreenManager.Instance.OpenPopup("TutorialUI", false);
			this._tutorialUI = gameObject.GetComponent<TutorialUI>();
		}
		else
		{
			this._tutorialUI = ScreenManager.Instance.GetPopup("TutorialUI").GetComponent<TutorialUI>();
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.Opened.Invoke();
	}

	// Token: 0x0600058E RID: 1422 RVA: 0x0002DB10 File Offset: 0x0002BD10
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			this.DoOpen();
			return false;
		}
		return true;
	}

	// Token: 0x0600058F RID: 1423 RVA: 0x0002DB64 File Offset: 0x0002BD64
	[Entry]
	public void Close()
	{
		string text = "TutorialUI";
		if (ScreenManager.Instance.IsPopupOpen(text))
		{
			global::EB.Debug.Log("Closing: TutorialUI, in : " + this.ToString() + " in sequence: " + base.Parent.name, new object[0]);
			ScreenManager.Instance.ClosePopup("TutorialUI");
		}
		else
		{
			global::EB.Debug.LogWarning("Screen " + text + " is already closed! Trying to close again in sequence: " + base.Parent.name, new object[0]);
		}
		AudioControl.Pause(false);
		this.Closed.Invoke();
	}

	// Token: 0x040005A5 RID: 1445
	private bool _isReady;

	// Token: 0x040005A6 RID: 1446
	private bool _inProgress;

	// Token: 0x040005A7 RID: 1447
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x040005A8 RID: 1448
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x040005A9 RID: 1449
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x040005AA RID: 1450
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x040005AB RID: 1451
	private TutorialUI _tutorialUI;

	// Token: 0x040005AC RID: 1452
	[Trigger(EditorName = "Opened")]
	public Trigger Opened = new Trigger();

	// Token: 0x040005AD RID: 1453
	[Trigger(EditorName = "Closed")]
	public Trigger Closed = new Trigger();
}
