using System;
using EB;
using UnityEngine;

// Token: 0x0200039E RID: 926
public class WebViewPopupUI : PopupScript
{
	// Token: 0x060018BB RID: 6331 RVA: 0x0001084C File Offset: 0x0000EA4C
	public static void SetupPopup(ScreenManager.PopupType s, string title, string label, bool prize = false, string url = "")
	{
		WebViewPopupUI.screenToOpen = s;
		WebViewPopupUI.titleLabel = title;
		WebViewPopupUI.buttonLabel = label;
		WebViewPopupUI.wonPrize = prize;
		WebViewPopupUI.customurl = url;
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x000A74C0 File Offset: 0x000A56C0
	private void Start()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle");
		if (objectExactMatch != null)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
			uilabel.text = WebViewPopupUI.titleLabel;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript.onButtonClick += this.OnButtonPress;
			UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch2);
			uilabel2.text = WebViewPopupUI.buttonLabel;
			ControllerCursor.LockToPos(objectExactMatch2.transform.position);
		}
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
		Transform transform = Util.GetObject(base.gameObject, "bg_inner", true).transform;
		Vector3 localScale = transform.localScale;
		Vector3 localPosition = transform.localPosition;
		float num = localScale.y / (float)uiroot.manualHeight;
		float num2 = 0.5f - num * 0.5f - localPosition.y / (float)uiroot.manualHeight;
		ScreenManager.Instance.OpenWebPopup(WebViewPopupUI.screenToOpen, 0f, num2, 1f, num, WebViewPopupUI.customurl);
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x0001086D File Offset: 0x0000EA6D
	protected override void OnClose()
	{
		ScreenManager.Instance.CloseWebPopup();
		base.OnClose();
		if (WebViewPopupUI.screenToOpen == ScreenManager.PopupType.Message)
		{
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
		}
		ControllerCursor.UnlockPos();
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x0001089F File Offset: 0x0000EA9F
	private void OnApplicationPause(bool pause)
	{
		if (pause)
		{
			this.OnClose();
		}
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x000A75F0 File Offset: 0x000A57F0
	private void OnButtonPress(GameObject caller)
	{
		switch (WebViewPopupUI.screenToOpen)
		{
		case ScreenManager.PopupType.TournamentStarted:
			base.ClosePopup();
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			break;
		case ScreenManager.PopupType.TournamentEnded:
			base.ClosePopup();
			if (WebViewPopupUI.wonPrize)
			{
				ScreenManager.OpenWebView(ScreenManager.PageType.Prizes, false);
			}
			break;
		case ScreenManager.PopupType.Message:
			base.ClosePopup();
			ScreenManager.Instance.BroadcastMessage("MOTDClosed");
			break;
		default:
			base.ClosePopup();
			break;
		}
	}

	// Token: 0x04001AE9 RID: 6889
	private static ScreenManager.PopupType screenToOpen;

	// Token: 0x04001AEA RID: 6890
	private static bool wonPrize = false;

	// Token: 0x04001AEB RID: 6891
	private static string customurl = string.Empty;

	// Token: 0x04001AEC RID: 6892
	private static string titleLabel = string.Empty;

	// Token: 0x04001AED RID: 6893
	private static string buttonLabel = string.Empty;
}
