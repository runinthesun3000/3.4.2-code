using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F4 RID: 244
[MenuItem(Path = "Actions/Toggle Tutorial Element")]
public class SequenceAction_ToggleTutorialElement : EB.Sequence.Runtime.Action
{
	// Token: 0x06000588 RID: 1416 RVA: 0x0002D93C File Offset: 0x0002BB3C
	[Entry]
	public void TurnOn()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, true);
		this._tutorialUI.SetMessage(this._messageStringId);
		this.TurnedOn.Invoke();
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x0002D99C File Offset: 0x0002BB9C
	[Entry]
	public void TurnOff()
	{
		this.Initialize();
		if (this._tutorialUI == null)
		{
			return;
		}
		this._tutorialUI.ToggleTutorialElement((TutorialManager.TUTORIAL_UI_ELEMENTS)this._tutorialUIElement, this._offset, this._parentName, false);
		this.TurnedOff.Invoke();
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0002D9EC File Offset: 0x0002BBEC
	private void Initialize()
	{
		GameObject popup = ScreenManager.Instance.GetPopup("TutorialUI");
		if (popup == null)
		{
			return;
		}
		this._tutorialUI = popup.GetComponent<TutorialUI>();
	}

	// Token: 0x0400059E RID: 1438
	private TutorialUI _tutorialUI;

	// Token: 0x0400059F RID: 1439
	[Property(MapTo = typeof(TutorialManager.TUTORIAL_UI_ELEMENTS))]
	public int _tutorialUIElement = 1;

	// Token: 0x040005A0 RID: 1440
	[Property]
	public string _messageStringId = string.Empty;

	// Token: 0x040005A1 RID: 1441
	[Property]
	public Vector3 _offset = Vector3.zero;

	// Token: 0x040005A2 RID: 1442
	[Property]
	public string _parentName = string.Empty;

	// Token: 0x040005A3 RID: 1443
	[Trigger(EditorName = "Turned On")]
	public Trigger TurnedOn = new Trigger();

	// Token: 0x040005A4 RID: 1444
	[Trigger(EditorName = "Turned Off")]
	public Trigger TurnedOff = new Trigger();
}
