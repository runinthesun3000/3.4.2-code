using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200027A RID: 634
public class CarPurchasedUI : PopupScript
{
	// Token: 0x06000FCD RID: 4045 RVA: 0x00065DFC File Offset: 0x00063FFC
	protected override void OnStart()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		this._frameCount = global::UnityEngine.Time.frameCount;
	}

	// Token: 0x06000FCE RID: 4046 RVA: 0x00065E50 File Offset: 0x00064050
	public void SetParamsPinkSlip(CarDB.CarMetaData carMetaData, string title, string sub, string desc, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		if (carMetaData != null)
		{
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", desc);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", title);
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", sub);
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
			this._callback = callback;
		}
	}

	// Token: 0x06000FCF RID: 4047 RVA: 0x00065ED8 File Offset: 0x000640D8
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_PURCHASE_CONFIRM_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x06000FD0 RID: 4048 RVA: 0x00002A75 File Offset: 0x00000C75
	protected override void OnUpdate()
	{
	}

	// Token: 0x06000FD1 RID: 4049 RVA: 0x0000C02B File Offset: 0x0000A22B
	private void OnYes(GameObject caller)
	{
		if (global::UnityEngine.Time.frameCount > this._frameCount + 2)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
			base.ClosePopup();
		}
	}

	// Token: 0x06000FD2 RID: 4050 RVA: 0x00065D14 File Offset: 0x00063F14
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
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TopGlow");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "BottomGlow");
			if (objectExactMatch2 != null)
			{
				AnimatePosition.Do(objectExactMatch2, EZAnimation.ANIM_MODE.By, new Vector3(-2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
			if (objectExactMatch3 != null)
			{
				AnimatePosition.Do(objectExactMatch3, EZAnimation.ANIM_MODE.By, new Vector3(2000f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.linear), 0.9f, 0.1f, null, null);
			}
		}
	}

	// Token: 0x06000FD3 RID: 4051 RVA: 0x0000C05F File Offset: 0x0000A25F
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06000FD4 RID: 4052 RVA: 0x0000C071 File Offset: 0x0000A271
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x040010F3 RID: 4339
	private string _curTexturePath;

	// Token: 0x040010F4 RID: 4340
	private int _frameCount;
}
