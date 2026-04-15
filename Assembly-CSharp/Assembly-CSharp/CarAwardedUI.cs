using System;
using EB;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class CarAwardedUI : PopupScript
{
	// Token: 0x06000FC6 RID: 4038 RVA: 0x00065C20 File Offset: 0x00063E20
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

	// Token: 0x06000FC7 RID: 4039 RVA: 0x00065C74 File Offset: 0x00063E74
	public void SetParams(CarDB.CarMetaData carMetaData)
	{
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_CAR_REWARD_DELIVERY_DESC", new object[] { carMetaData.friendlyName });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelPopupTitle", "ID_UI_PURCHASE_CONFIRM_TITLE");
			UIUtils.SetLabelContents(base.gameObject, "LabelSubtitle", "ID_UI_CAR_REWARD_DELIVERY_SUB");
			this._curTexturePath = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(this._curTexturePath, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
	}

	// Token: 0x06000FC8 RID: 4040 RVA: 0x0000C009 File Offset: 0x0000A209
	private void OnYes(GameObject caller)
	{
		base.ClosePopup();
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x00065D14 File Offset: 0x00063F14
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

	// Token: 0x06000FCA RID: 4042 RVA: 0x0000C011 File Offset: 0x0000A211
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._curTexturePath);
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x0000C023 File Offset: 0x0000A223
	private new void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x040010F1 RID: 4337
	private string _curTexturePath;

	// Token: 0x040010F2 RID: 4338
	private int _frameCount;
}
