using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001AC RID: 428
public class BeginnerSaleManager : MonoBehaviour
{
	// Token: 0x170001BE RID: 446
	// (get) Token: 0x060009C0 RID: 2496 RVA: 0x00008E37 File Offset: 0x00007037
	public static BeginnerSaleManager Instance
	{
		get
		{
			return BeginnerSaleManager._this;
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00008E3E File Offset: 0x0000703E
	public bool IsBeginnerSale
	{
		get
		{
			return this._isBeginnerSale;
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x060009C2 RID: 2498 RVA: 0x00008E46 File Offset: 0x00007046
	public string BeginnerSaleBigArtName
	{
		get
		{
			return this._beginnerSaleBigArtName;
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x060009C3 RID: 2499 RVA: 0x00008E4E File Offset: 0x0000704E
	public string BeginnerSaleSmallArtName
	{
		get
		{
			return this._beginnerSaleSmallArtName;
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x060009C4 RID: 2500 RVA: 0x00008E56 File Offset: 0x00007056
	public List<string> BeginnerSaleItems
	{
		get
		{
			return this._beginnerSaleItems;
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00008E5E File Offset: 0x0000705E
	public string BeginnerSaleMinValue
	{
		get
		{
			return this._beginnerSaleMinValue;
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x060009C6 RID: 2502 RVA: 0x00008E66 File Offset: 0x00007066
	public int BeginnerSaleEndTime
	{
		get
		{
			return Hub.Instance.LoginManager.LocalUser.CohortDate + Tuning.Instance.BeginnerSaleDuration;
		}
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x00008E87 File Offset: 0x00007087
	public int GetBeginnerSaleTimeRemaining()
	{
		return this.BeginnerSaleEndTime - global::EB.Time.Now;
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x00008E95 File Offset: 0x00007095
	private void Awake()
	{
		BeginnerSaleManager._this = this;
		this._beginnerSaleItems = new List<string>();
		this._fetching = false;
		this.Reset();
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x00008EB5 File Offset: 0x000070B5
	private void Reset()
	{
		this._isBeginnerSale = false;
		this._beginnerSaleSmallArtName = string.Empty;
		this._beginnerSaleBigArtName = string.Empty;
		this._beginnerSaleItems.Clear();
		this._beginnerSaleMinValue = string.Empty;
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x00008EEA File Offset: 0x000070EA
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.wm = Hub.Instance.WalletManager;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x00008F07 File Offset: 0x00007107
	private void Fetch()
	{
		global::EB.Debug.LogWarning(string.Format("[{0}] Requesting offers from server ...", global::UnityEngine.Time.frameCount), new object[0]);
		this._fetching = true;
		this.hub.WalletManager.FetchOffers();
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x00048C8C File Offset: 0x00046E8C
	public void OnOffersFetched()
	{
		bool isBeginnerSale = this._isBeginnerSale;
		this.Reset();
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		global::EB.Debug.LogWarning(string.Format("[{0}] Got callback with {1} offers.", global::UnityEngine.Time.frameCount, payouts.Length), new object[0]);
		this._fetching = false;
		if (payouts == null || payouts.Length < 1)
		{
			global::EB.Debug.Log("Fetch failed ...", new object[0]);
			return;
		}
		foreach (Item item in payouts)
		{
			if (!item.show)
			{
				global::UnityEngine.Debug.Log("offer.show is false, skipping " + item.ToString());
			}
			else if (Dot.Integer("visible", item.info, 0) == 1)
			{
				int num = Dot.Integer("beginner_art", item.info, 0);
				if (num > 0)
				{
					this._isBeginnerSale = true;
					this._beginnerSaleBigArtName = "ui_beginnersale/BeginnerSale_Large_0" + num;
					this._beginnerSaleSmallArtName = "ui_beginnersale/BeginnerSale_Small_0" + num;
					this._beginnerSaleMinValue = item.localizedCost;
					global::UnityEngine.Debug.Log("big art name: " + this._beginnerSaleBigArtName);
					global::UnityEngine.Debug.Log("small art name: " + this._beginnerSaleSmallArtName);
					global::UnityEngine.Debug.Log("min value: " + this._beginnerSaleMinValue);
					ArrayList arrayList = Dot.Array("catalogItems", item.info, new ArrayList());
					foreach (object obj in arrayList)
					{
						string text = Dot.String("title", obj, string.Empty);
						CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text);
						if (carMetaData != null)
						{
							this._beginnerSaleItems.Add("+ " + carMetaData.friendlyName + "\n");
						}
						else
						{
							int num2 = 0;
							string[] array2 = text.Split(new char[] { '@' });
							if (array2.Length > 1)
							{
								int.TryParse(array2[1], out num2);
							}
							if (num2 > 0)
							{
								if (text.ToLower().Contains("coins"))
								{
									this._beginnerSaleItems.Add(Localizer.Format("ID_UI_BEGINNERSALE_CURRENCYGIFT", new object[] { num2 }) + "\n");
								}
								else if (text.ToLower().Contains("pu"))
								{
									this._beginnerSaleItems.Add(Localizer.Format("ID_UI_BEGINNERSALE_PARTGIFT", new object[] { num2 }) + "\n");
								}
							}
						}
					}
					break;
				}
			}
		}
		if (isBeginnerSale && !this._isBeginnerSale)
		{
			this.EndBeginnerSale();
		}
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x00048FA4 File Offset: 0x000471A4
	private void Update()
	{
		if (this.wm != null)
		{
			Item[] payouts = this.wm.Payouts;
			if (!this._fetching && (payouts == null || payouts.Length < 1) && this.wm.State == SubSystemState.Connected)
			{
				this.Fetch();
			}
		}
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x00008F3F File Offset: 0x0000713F
	public void OnOfferPurchaseSuceeded()
	{
		this.Fetch();
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x00008F47 File Offset: 0x00007147
	private void EndBeginnerSale()
	{
		LocalNotificationManager.Instance.RemoveNotifications(LocalNotificationManager.NotificationType.BeginnerSaleExpiryWarning);
		ScreenManager.Instance.BroadcastMessage("OnBeginnerSaleUsed", SendMessageOptions.DontRequireReceiver);
		ScreenManager.Instance.BroadcastMessage("OnBannerStateChange", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x00048FFC File Offset: 0x000471FC
	private void UpdateBeginnerSaleLocalNotification()
	{
		int beginnerSaleNotificationTime = Tuning.Instance.BeginnerSaleNotificationTime;
		int num = Tuning.Instance.BeginnerSaleNotificationTime / 3600;
		string text = Localizer.Format("ID_UI_NOTIFICATION_BEGINNERSALE_X_HOURS_REMAINING", new object[] { num });
		int num2 = this.BeginnerSaleEndTime - global::EB.Time.Now - beginnerSaleNotificationTime;
		DateTime dateTime = DateTime.Now.AddSeconds((double)num2);
		LocalNotificationManager.Instance.AddUniqueNotification(text, dateTime, LocalNotificationManager.NotificationType.BeginnerSaleExpiryWarning);
	}

	// Token: 0x060009D1 RID: 2513 RVA: 0x00008F74 File Offset: 0x00007174
	private void RemoveBeginnerSaleLocalNotification()
	{
		LocalNotificationManager.Instance.RemoveNotifications(LocalNotificationManager.NotificationType.BeginnerSaleExpiryWarning);
	}

	// Token: 0x060009D2 RID: 2514 RVA: 0x00008F81 File Offset: 0x00007181
	private void RemoveBeginnerSaleBanner()
	{
		ScreenManager.Instance.BroadcastMessage("OnBeginnerSaleUsed", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x04000A6F RID: 2671
	private static BeginnerSaleManager _this;

	// Token: 0x04000A70 RID: 2672
	private Hub hub;

	// Token: 0x04000A71 RID: 2673
	private WalletManager wm;

	// Token: 0x04000A72 RID: 2674
	private bool _fetching;

	// Token: 0x04000A73 RID: 2675
	private bool _isBeginnerSale;

	// Token: 0x04000A74 RID: 2676
	private string _beginnerSaleBigArtName;

	// Token: 0x04000A75 RID: 2677
	private string _beginnerSaleSmallArtName;

	// Token: 0x04000A76 RID: 2678
	private List<string> _beginnerSaleItems;

	// Token: 0x04000A77 RID: 2679
	private string _beginnerSaleMinValue;
}
