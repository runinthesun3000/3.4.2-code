using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000287 RID: 647
public class DeliveryTimeUI : PopupScript
{
	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x0600103E RID: 4158 RVA: 0x0000C46C File Offset: 0x0000A66C
	// (set) Token: 0x0600103D RID: 4157 RVA: 0x00068470 File Offset: 0x00066670
	private bool TransactionInProgress
	{
		get
		{
			return this._transactionInProgress;
		}
		set
		{
			if (value == this._transactionInProgress)
			{
				return;
			}
			this._transactionInProgress = value;
			if (this._transactionInProgress)
			{
				ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
			}
			else
			{
				ScreenManager.Instance.HideBlockingOperationUI();
			}
		}
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x000684C0 File Offset: 0x000666C0
	protected override void OnStart()
	{
		this.StartTime = this.upgradeAttributes.StartDeliveryTime;
		int num = Profile.Instance.Recipe._engineUpgradeList[(int)this._SelectedCategory] + 1;
		this._cost = Tuning.Instance.GetDeliveryCost(num);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOk");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonPay");
		if (objectExactMatch2 != null)
		{
			UIUtils.SetLabelContents(objectExactMatch2, "LabelCost", this._cost);
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.Pay;
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "XPLabel");
			if (objectExactMatch3 != null)
			{
				UILabel component = objectExactMatch3.GetComponent<UILabel>();
				component.text = "ID_UI_HUD_BONUS";
				UILabel uilabel = component;
				uilabel.text = uilabel.text + " +" + string.Format("{0:0}", Economy.CalculateXPForHardSpent(this._cost, true));
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "ButtonWait");
		if (objectExactMatch4 != null)
		{
			ButtonScript buttonScript3 = Util.FindComponent<ButtonScript>(objectExactMatch4);
			buttonScript3.onButtonClick += this.OnOk;
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.transform.parent.gameObject, "PerformanceUpgradeUI");
		this.pui = Util.FindComponent<PerformanceUpgradeUI>(objectExactMatch5);
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc");
		string text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString().ToUpper();
		string text2 = Localizer.Format(text, new object[0]);
		UIUtils.SetLabelContents(objectExactMatch6, Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TEXT", new object[] { text2.ToLower() }));
		base.StartCoroutine(this.UpdateClock());
		this._partName.text = "ID_UI_PERF_UPGRADE_" + this._SelectedCategory.ToString();
		this._levelNumber.text = (Profile.Instance.Recipe._engineUpgradeList[(int)this._SelectedCategory] + 2).ToString();
		TexturePoolManager.Instance.LoadTexture(this.GetThumbnailPath(this._SelectedCategory), this, new global::EB.Action<Texture2D>(this.OnThumbnailLoaded));
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		if (!this._transactionInProgress)
		{
			recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.Recipe = recipe;
		}
		base.OnStart();
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00068788 File Offset: 0x00066988
	private string GetThumbnailPath(CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory)
	{
		int num = (int)this._SelectedCategory;
		num++;
		string text = "ui_performanceupgrade/part_thumbnail_";
		if (num < 10)
		{
			text += "0";
		}
		return text + num.ToString();
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x0000C474 File Offset: 0x0000A674
	public void OnThumbnailLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x000687CC File Offset: 0x000669CC
	private IEnumerator UpdateClock()
	{
		for (;;)
		{
			this._remaining = Profile.Instance.TimeToDelivery(this.StartTime + this.upgradeAttributes._deliveryTime);
			if (this._remaining < 0)
			{
				this._remaining = 0;
			}
			string delvieryString = Localizer.Format("ID_UI_PURCHASE_CONFIRM_DELIVER_TIME", new object[] { Localizer.FormatTime(this._remaining, true) });
			UIUtils.SetLabelContents(base.gameObject, "LabelTime", delvieryString);
			if (global::EB.Time.Now >= this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime)
			{
				break;
			}
			yield return new WaitForSeconds(1f);
		}
		if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
		{
			ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
		}
		this.OnOk(base.gameObject);
		Profile.Instance.Recipe.savingUpgrades();
		this.pui.RefreshScreen(this._SelectedCategory, false, true);
		yield break;
		yield break;
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x000687E8 File Offset: 0x000669E8
	private void OnOk(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnClosePurchaseConfirmUI", typeof(SequenceEvent_GameEvent));
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		if (!this._transactionInProgress)
		{
			recipe._upgradeTimesList[(int)this._SelectedCategory] = this.upgradeAttributes.StartDeliveryTime + this.upgradeAttributes._deliveryTime;
			Profile.Instance.Recipe = recipe;
		}
		if (this.isWaitingCallback != null)
		{
			this.isWaitingCallback(true);
		}
		if (ScreenManager.Instance.IsPopupOpen("DeliveryTimeUI"))
		{
			ScreenManager.Instance.ClosePopup("DeliveryTimeUI");
		}
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x0000C48E File Offset: 0x0000A68E
	private void Pay(GameObject caller)
	{
		this.TransactionInProgress = true;
		WalletListener.Instance.Debit(this._cost, "deliverytime", -1, SafeAction.Wrap<bool>(this, SafeAction.Wrap<bool>(this, delegate(bool result)
		{
			if (result)
			{
				CarDB.Recipe recipe = Profile.Instance.Recipe;
				recipe._upgradeTimesList[(int)this._SelectedCategory] = 0;
				Profile.Instance.Recipe = recipe;
				this.upgradeAttributes.StartDeliveryTime = 0;
				this.pui.UpgradeCar(this._SelectedCategory);
				this.TransactionInProgress = false;
				if (this.isWaitingCallback != null)
				{
					this.isWaitingCallback(false);
				}
				ScreenManager.Instance.ClosePopup();
				Hashtable hashtable = new Hashtable();
				hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
				hashtable["type"] = this._SelectedCategory;
				hashtable["index"] = this._itemIndex;
				hashtable["hard"] = this._cost;
				hashtable["remaining"] = this._remaining;
				hashtable["xp"] = Economy.CalculateXPForHardSpent(this._cost, true);
				Telemetry.Event("custom/deliver", 1, hashtable);
			}
			else
			{
				ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
			}
			this.TransactionInProgress = false;
		})));
	}

	// Token: 0x04001134 RID: 4404
	private PerformanceUpgradeUI pui;

	// Token: 0x04001135 RID: 4405
	public CarEngineUpgrade.UpgradeAttributes upgradeAttributes;

	// Token: 0x04001136 RID: 4406
	public CarDB.ENGINE_UPGRADE_CATEGORY _SelectedCategory;

	// Token: 0x04001137 RID: 4407
	public int _itemIndex;

	// Token: 0x04001138 RID: 4408
	public UILabel _levelNumber;

	// Token: 0x04001139 RID: 4409
	public UILabel _partName;

	// Token: 0x0400113A RID: 4410
	public UITexture _thumbnail;

	// Token: 0x0400113B RID: 4411
	private int StartTime;

	// Token: 0x0400113C RID: 4412
	private int _remaining;

	// Token: 0x0400113D RID: 4413
	private int _cost;

	// Token: 0x0400113E RID: 4414
	public global::EB.Action<bool> isWaitingCallback;

	// Token: 0x0400113F RID: 4415
	private bool _transactionInProgress;
}
