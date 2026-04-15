using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000134 RID: 308
[MenuItem(Path = "Actions/Show Confirmation Popup")]
public class SequenceAction_ShowConfirmationPopup : EB.Sequence.Runtime.Action
{
	// Token: 0x0600062F RID: 1583 RVA: 0x00030300 File Offset: 0x0002E500
	[Entry]
	public void Open()
	{
		if (string.IsNullOrEmpty(this.TextureName))
		{
			this._useTexture = false;
		}
		this._opened = false;
		if (this._useTexture)
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationWithTexutreUI", true, null);
		}
		else
		{
			this._screenInfo = ScreenManager.Instance.QueuePopup("ConfirmationUI", true, null);
		}
		this.SetupScreen();
		this.Activate();
	}

	// Token: 0x06000630 RID: 1584 RVA: 0x00007036 File Offset: 0x00005236
	public override bool Update()
	{
		if (this._opened)
		{
			return false;
		}
		if (this._screenInfo.screenObj == null)
		{
			return true;
		}
		this.SetupScreen();
		return false;
	}

	// Token: 0x06000631 RID: 1585 RVA: 0x00030378 File Offset: 0x0002E578
	private void SetupScreen()
	{
		if (this._screenInfo.screenObj == null)
		{
			return;
		}
		string text = this.Description;
		if (this._description.Value != null && !string.IsNullOrEmpty(this._description.Value.ToString()))
		{
			text = this._description.Value.ToString();
		}
		if (this._useTexture)
		{
			ConfirmationWithTexutreUI component = this._screenInfo.screenObj.GetComponent<ConfirmationWithTexutreUI>();
			if (component != null)
			{
				component.SetParameters(this.Title, this.SubTitle, text, this.TextureName, 0, this.DisableBackButton, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		else
		{
			ConfirmationUI component2 = this._screenInfo.screenObj.GetComponent<ConfirmationUI>();
			if (component2 != null)
			{
				component2.SetParameters(this.Title, text, (PopupScript.POPUP_TYPE)this.PopupType, this.OkLabel, this.CancelLabel, delegate(PopupScript.CALLBACK_BUTTON pressedButton)
				{
					if (pressedButton == PopupScript.CALLBACK_BUTTON.OK)
					{
						this.Ok.Invoke();
					}
					else if (pressedButton == PopupScript.CALLBACK_BUTTON.CANCEL)
					{
						this.Cancel.Invoke();
					}
				});
			}
		}
		this._opened = true;
		this.Opened.Invoke();
	}

	// Token: 0x06000632 RID: 1586 RVA: 0x00007064 File Offset: 0x00005264
	[Entry]
	public void Close()
	{
		if (this._useTexture)
		{
			ScreenManager.Instance.ClosePopup("ConfirmationWithTexutreUI");
		}
		else
		{
			ScreenManager.Instance.ClosePopup("ConfirmationUI");
		}
		this.Cancel.Invoke();
	}

	// Token: 0x040006A1 RID: 1697
	[Property(MapTo = typeof(PopupScript.POPUP_TYPE))]
	public int PopupType;

	// Token: 0x040006A2 RID: 1698
	[Property]
	public string Title = string.Empty;

	// Token: 0x040006A3 RID: 1699
	[Property]
	public string SubTitle = string.Empty;

	// Token: 0x040006A4 RID: 1700
	[Property]
	public string Description = string.Empty;

	// Token: 0x040006A5 RID: 1701
	[Property]
	public string TextureName = string.Empty;

	// Token: 0x040006A6 RID: 1702
	[Property]
	public string OkLabel = string.Empty;

	// Token: 0x040006A7 RID: 1703
	[Property]
	public string CancelLabel = string.Empty;

	// Token: 0x040006A8 RID: 1704
	[Property]
	public bool DisableBackButton;

	// Token: 0x040006A9 RID: 1705
	[Trigger]
	public Trigger Opened = new Trigger();

	// Token: 0x040006AA RID: 1706
	[Trigger]
	public Trigger Ok = new Trigger();

	// Token: 0x040006AB RID: 1707
	[Trigger]
	public Trigger Cancel = new Trigger();

	// Token: 0x040006AC RID: 1708
	[Variable(ExpectedType = typeof(string), Direction = Direction.In)]
	public Variable _description = Variable.Null;

	// Token: 0x040006AD RID: 1709
	private ScreenManager.ScreenInfo _screenInfo;

	// Token: 0x040006AE RID: 1710
	private bool _opened;

	// Token: 0x040006AF RID: 1711
	private bool _useTexture = true;
}
