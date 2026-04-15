using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000271 RID: 625
public class BeginnerSaleUI : PopupScript
{
	// Token: 0x06000F8E RID: 3982 RVA: 0x00064BDC File Offset: 0x00062DDC
	public static string GetSaleTime()
	{
		int beginnerSaleTimeRemaining = Profile.Instance.GetBeginnerSaleTimeRemaining();
		if (beginnerSaleTimeRemaining < 0)
		{
			return "ID_UI_BEGINNERSALE_EXPIRED";
		}
		int num = beginnerSaleTimeRemaining / 3600;
		int num2 = beginnerSaleTimeRemaining / 60 % 60;
		int num3 = beginnerSaleTimeRemaining % 60;
		string text = string.Empty;
		if (num > 0)
		{
			text += string.Format("{0:00}:", num);
		}
		if (num > 0 || num2 > 0)
		{
			text += string.Format("{0:00}:", num2);
		}
		return text + string.Format("{0:00}", num3);
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x00064C88 File Offset: 0x00062E88
	protected override void OnStart()
	{
		this._thumbnailName = string.Empty;
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnNo;
		}
		this._timerText = BeginnerSaleUI.GetSaleTime();
		UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
		string text = string.Empty;
		List<string> beginnerSaleItems = BeginnerSaleManager.Instance.BeginnerSaleItems;
		foreach (string text2 in beginnerSaleItems)
		{
			text += text2;
		}
		text += Localizer.Format("ID_UI_BEGINNERSALE_DESCRIPTION", new object[] { BeginnerSaleManager.Instance.BeginnerSaleMinValue });
		UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
		this._thumbnailName = BeginnerSaleManager.Instance.BeginnerSaleBigArtName;
		TexturePoolManager.Instance.LoadTexture(this._thumbnailName, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		if (beginnerSaleItems.Count > 2)
		{
			this.ExpandPopup();
		}
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x00064E10 File Offset: 0x00063010
	private void ExpandPopup()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "bg_front");
		Vector3 localScale = objectExactMatch.transform.localScale;
		localScale.y += this.expansionOffset;
		objectExactMatch.transform.localScale = localScale;
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ExpansionContainer");
		Vector3 localPosition = objectExactMatch2.transform.localPosition;
		localPosition.y -= this.expansionOffset;
		objectExactMatch2.transform.localPosition = localPosition;
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x00064E98 File Offset: 0x00063098
	protected override void OnUpdate()
	{
		string saleTime = BeginnerSaleUI.GetSaleTime();
		if (this._timerText != saleTime)
		{
			this._timerText = saleTime;
			UIUtils.SetLabelContents(base.gameObject, "LabelTimer", this._timerText);
		}
	}

	// Token: 0x06000F92 RID: 3986 RVA: 0x0000BE5C File Offset: 0x0000A05C
	protected override void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._thumbnailName);
		base.OnDestroy();
	}

	// Token: 0x06000F93 RID: 3987 RVA: 0x0000BE74 File Offset: 0x0000A074
	protected override void OnTransitionOutComplete()
	{
		base.OnTransitionOutComplete();
		if (this._transitionToStore && !ScreenManager.Instance.IsPopupOpen("StoreCurrencyUI"))
		{
			ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
		}
	}

	// Token: 0x06000F94 RID: 3988 RVA: 0x0000BEAC File Offset: 0x0000A0AC
	private void OnYes(GameObject caller)
	{
		this._transitionToStore = true;
		base.ClosePopup();
	}

	// Token: 0x06000F95 RID: 3989 RVA: 0x0000BEBB File Offset: 0x0000A0BB
	private void OnNo(GameObject caller)
	{
		this._transitionToStore = false;
		base.ClosePopup();
	}

	// Token: 0x06000F96 RID: 3990 RVA: 0x00064EDC File Offset: 0x000630DC
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x040010B8 RID: 4280
	public float expansionOffset = 110f;

	// Token: 0x040010B9 RID: 4281
	private string _timerText;

	// Token: 0x040010BA RID: 4282
	private bool _transitionToStore;

	// Token: 0x040010BB RID: 4283
	private string _thumbnailName;
}
