using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002BA RID: 698
public class ItemDeliveredUI : PopupScript
{
	// Token: 0x060011AD RID: 4525 RVA: 0x000705DC File Offset: 0x0006E7DC
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonLater");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnLater;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonShowMe");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnShowMe;
		}
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this.engineUpgradeCategory.ToString();
		this._levelNumber.text = (Profile.Instance.Recipe._engineUpgradeList[(int)this.engineUpgradeCategory] + 1).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this.engineUpgradeCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
	}

	// Token: 0x060011AE RID: 4526 RVA: 0x00056B14 File Offset: 0x00054D14
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)(engineUpgradeCategory + 1);
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x060011AF RID: 4527 RVA: 0x0000D30B File Offset: 0x0000B50B
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060011B0 RID: 4528 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnLater(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x060011B1 RID: 4529 RVA: 0x000706CC File Offset: 0x0006E8CC
	private void OnShowMe(GameObject caller)
	{
		GameObject gameObject = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI");
		if (gameObject == null)
		{
			gameObject = ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
		}
		UICameraController.Instance.SelectionMade("PERFORMANCE");
		ScreenManager.Instance.BroadcastMessage("ToggleEnableBackButton", true);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGaragePartsClicked", typeof(SequenceEvent_GameEvent));
		PerformanceUpgradeUI performanceUpgradeUI = Util.FindComponent<PerformanceUpgradeUI>(gameObject);
		performanceUpgradeUI.PartDelivered = this.engineUpgradeCategory;
		performanceUpgradeUI.StartCoroutine("OnPartDelivered");
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x040012A6 RID: 4774
	internal CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory;

	// Token: 0x040012A7 RID: 4775
	public UILabel _levelNumber;

	// Token: 0x040012A8 RID: 4776
	public UILabel _partName;

	// Token: 0x040012A9 RID: 4777
	public UITexture _thumbnail;
}
