using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001AE RID: 430
public class FastGachaManager : MonoBehaviour
{
	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x060009E4 RID: 2532 RVA: 0x00009081 File Offset: 0x00007281
	public static string[] Groups
	{
		get
		{
			return new string[] { "base", "trials", "racewars" };
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x060009E5 RID: 2533 RVA: 0x000090A1 File Offset: 0x000072A1
	public static FastGachaManager Instance
	{
		get
		{
			return FastGachaManager._this;
		}
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x000090A8 File Offset: 0x000072A8
	public void Initialize()
	{
		this.hub = Hub.Instance;
		this.GetTables();
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x000090BB File Offset: 0x000072BB
	public bool IsReady()
	{
		return this.carTokenCosts != null;
	}

	// Token: 0x060009E8 RID: 2536 RVA: 0x00049284 File Offset: 0x00047484
	public List<string> GetRewardCars(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.RewardCars;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x060009E9 RID: 2537 RVA: 0x000492BC File Offset: 0x000474BC
	public List<string> GetAttractImages(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.AttractImages;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x060009EA RID: 2538 RVA: 0x000492F4 File Offset: 0x000474F4
	public List<string> GetSetPossiblePrizes(string group)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.SetPossiblePrizes;
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x060009EB RID: 2539 RVA: 0x00049330 File Offset: 0x00047530
	public List<string> GetBoxPossiblePrizes(string group, string box)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		List<string> list;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			list = groupInfo.PossiblePrizes.GetBoxPossiblePrizes(box);
		}
		else
		{
			list = new List<string>();
		}
		return list;
	}

	// Token: 0x060009EC RID: 2540 RVA: 0x00049370 File Offset: 0x00047570
	public int GetCarTokenCost(string carName)
	{
		int num = 0;
		if (this.carTokenCosts != null && this.carTokenCosts.ContainsKey(carName))
		{
			num = this.carTokenCosts[carName];
		}
		return num;
	}

	// Token: 0x060009ED RID: 2541 RVA: 0x000090C9 File Offset: 0x000072C9
	public int GetTokenCount(string box)
	{
		return this.hub.GachaManager.GetTokenCount(box);
	}

	// Token: 0x060009EE RID: 2542 RVA: 0x000493AC File Offset: 0x000475AC
	public GachaBox GetBox(string group, int index)
	{
		GachaBox gachaBox = null;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			gachaBox = groupInfo.GetBoxByIndex(index);
		}
		return gachaBox;
	}

	// Token: 0x060009EF RID: 2543 RVA: 0x000493DC File Offset: 0x000475DC
	public int GetNumBoxes(string group)
	{
		int num = 0;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetNumBoxes();
		}
		return num;
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x00049408 File Offset: 0x00047608
	public int GetIndexFromBox(string group, string box)
	{
		int num = -1;
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			num = groupInfo.GetIndexFromBox(box);
		}
		return num;
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x00049438 File Offset: 0x00047638
	public void DoGachaPick(string group, string box, int softPaid, string payment, global::EB.Action<FastGachaManager.GachaResult> resultCallback)
	{
		FastGachaManager.GroupInfo groupInfo = null;
		if (this._groups.TryGetValue(group, out groupInfo))
		{
			this.hub.GachaManager.PickFromBox(group, groupInfo.Set, box, payment, delegate(string error, GachaPickResult pickResult)
			{
				if (pickResult != null)
				{
					FastGachaManager.GachaResult gachaResult = new FastGachaManager.GachaResult(pickResult);
					global::EB.Debug.Log(string.Concat(new object[] { "> Awarded item was: ", gachaResult.rewardType, " x", gachaResult.rewardCount }), new object[0]);
					if (gachaResult.rewardType == "fuel")
					{
						Profile.Instance.AddEnergy(gachaResult.rewardCount);
					}
					if (gachaResult.rewardType == "sc")
					{
						Profile.Instance.AddSoftCurrency(gachaResult.rewardCount);
						this.hub.InventoryManager.UseItem("coins", gachaResult.rewardCount);
					}
					Hub.Instance.InventoryManager.Sync();
					int num = softPaid - pickResult.SoftCurrentToPay;
					if (num != 0)
					{
						Profile.Instance.AdjustSoftCurrency(num);
					}
					if (pickResult.XpToGive > 0)
					{
						float num2 = ((!PremiumAccountManager.Instance.IsMember()) ? 1f : (1f + Tuning.Instance.PremiumAccountXpBonus));
						Profile.Instance.AddXP(Mathf.RoundToInt((float)pickResult.XpToGive * num2));
					}
					resultCallback(gachaResult);
				}
				else
				{
					resultCallback(null);
				}
			});
		}
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x000090DC File Offset: 0x000072DC
	private void Awake()
	{
		FastGachaManager._this = this;
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x0004949C File Offset: 0x0004769C
	private void GetTables()
	{
		global::EB.Debug.Log("GachaManager > GetTables > Do request ...", new object[0]);
		Request request = this.hub.ApiEndPoint.Get("/carinfo/getCarTokenCosts");
		request.AddData("version", this.version);
		this.hub.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
		{
			if (response.sucessful)
			{
				this.carTokenCosts = new Dictionary<string, int>();
				foreach (object obj in response.arrayList)
				{
					Hashtable hashtable = (Hashtable)obj;
					string text2 = Dot.String("car", hashtable, string.Empty);
					if (!string.IsNullOrEmpty(text2))
					{
						int num = Dot.Integer("tokens", hashtable, 0);
						if (num > 0)
						{
							this.carTokenCosts.Add(text2, num);
						}
					}
				}
			}
			else
			{
				global::EB.Debug.LogError("Error: /carinfo/getCarTokenCosts '{0}'", new object[] { response.error.ToString() });
				Coroutines.SetTimeout(SafeAction.Wrap(this, delegate
				{
					this.GetTables();
				}), 5000);
			}
		}));
		foreach (string text in FastGachaManager.Groups)
		{
			GachaSet gachaSet = this.hub.GachaManager.GetGachaSet(text);
			if (gachaSet != null)
			{
				FastGachaManager.GroupInfo groupInfo = new FastGachaManager.GroupInfo(gachaSet);
				this._groups[text] = groupInfo;
			}
		}
	}

	// Token: 0x04000A81 RID: 2689
	public const int NumVisibleGachaTables = 4;

	// Token: 0x04000A82 RID: 2690
	private const int GetTablesRetryTime = 5000;

	// Token: 0x04000A83 RID: 2691
	public readonly int version = 2;

	// Token: 0x04000A84 RID: 2692
	private Dictionary<string, FastGachaManager.GroupInfo> _groups = new Dictionary<string, FastGachaManager.GroupInfo>();

	// Token: 0x04000A85 RID: 2693
	private Dictionary<string, int> carTokenCosts;

	// Token: 0x04000A86 RID: 2694
	private Hub hub;

	// Token: 0x04000A87 RID: 2695
	private static FastGachaManager _this;

	// Token: 0x020001AF RID: 431
	public class GachaResult
	{
		// Token: 0x060009F6 RID: 2550 RVA: 0x0004964C File Offset: 0x0004784C
		public GachaResult(GachaPickResult result)
		{
			GachaPickItem gachaPickItem = ((result.Items.Length <= 0) ? new GachaPickItem(null) : result.Items[0]);
			string rewardData = gachaPickItem.RewardData;
			this.rewardType = gachaPickItem.RewardType;
			this.rewardCount = gachaPickItem.RewardCount;
			this.carName = string.Empty;
			if (rewardData.Length > 0)
			{
				string rewardType = this.rewardType;
				switch (rewardType)
				{
				case "car":
					this.carName = "car_attribute_" + rewardData;
					this.rewardType = "hc";
					goto IL_0139;
				case "gs":
					this.rewardType = "gs_" + rewardData;
					goto IL_0139;
				case "elite":
					this.carName = "car_attribute_" + rewardData;
					this.rewardType = "elite";
					goto IL_0139;
				}
				this.rewardType = rewardData;
			}
			IL_0139:
			if (!string.IsNullOrEmpty(this.carName))
			{
				CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(this.carName);
				if (carMetaData != null)
				{
					this.rewardName = carMetaData.friendlyName;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_GS");
			}
			else if (this.rewardType.StartsWith("ecl"))
			{
				this.rewardName = Localizer.GetString("ID_UI_RACEWARS_PROMO_LICENSE");
			}
			if (string.IsNullOrEmpty(this.rewardName))
			{
				this.rewardName = Localizer.GetString("ID_UI_GACHA_REWARDTYPE_" + this.rewardType.ToUpper());
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x000090EC File Offset: 0x000072EC
		// (set) Token: 0x060009F8 RID: 2552 RVA: 0x000090F4 File Offset: 0x000072F4
		public string rewardType { get; private set; }

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060009F9 RID: 2553 RVA: 0x000090FD File Offset: 0x000072FD
		// (set) Token: 0x060009FA RID: 2554 RVA: 0x00009105 File Offset: 0x00007305
		public int rewardCount { get; private set; }

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060009FB RID: 2555 RVA: 0x0000910E File Offset: 0x0000730E
		// (set) Token: 0x060009FC RID: 2556 RVA: 0x00009116 File Offset: 0x00007316
		public string rewardName { get; private set; }

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0000911F File Offset: 0x0000731F
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x00009127 File Offset: 0x00007327
		public string carName { get; private set; }

		// Token: 0x060009FF RID: 2559 RVA: 0x00049844 File Offset: 0x00047A44
		public string GetGachaIconPath()
		{
			string text = "ui_gacha/";
			string text2 = text + "Gacha_Icons_";
			string rewardType = this.rewardType;
			switch (rewardType)
			{
			case "ct":
				return text2 + "Token";
			case "fuel":
				return text2 + "Fuel";
			case "jcan":
			case "pvp_f_b":
				return text2 + "Jerrytank";
			case "pvp_f_p":
			case "refill":
				return text2 + "Refill";
			case "sc":
				return text2 + "Silver";
			case "pu":
				return text2 + "Perf";
			case "vu":
				return text2 + "Visual";
			case "gs_bronze":
				return text + "free_gagha_spin_black";
			case "gs_silver":
				return text + "free_gagha_spin_bronze";
			case "gs_gold":
				return text + "free_gagha_spin_silver";
			case "gs_platinum":
				return text + "free_gagha_spin_gold";
			case "hc":
			case "lc":
				return "ui_thumbnails/" + this.carName + "_large";
			case "elite":
				return "ui_elite_thumbnails/" + this.carName;
			}
			if (this.rewardType.StartsWith("ecl"))
			{
				return text2 + "Promote_license";
			}
			if (this.rewardType.StartsWith("all_"))
			{
				string text3 = this.rewardType.Substring(4);
				int num2 = 0;
				int.TryParse(text3, out num2);
				CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num2);
				if (visualUpgradeMetaData != null)
				{
					string text4 = ((!string.IsNullOrEmpty(visualUpgradeMetaData.visualUpgradeUIIconNameLarge)) ? visualUpgradeMetaData.visualUpgradeUIIconNameLarge : visualUpgradeMetaData.visualUpgradeUIIconName);
					return "ui_visualupgrade/" + text4;
				}
			}
			else if (this.rewardType.StartsWith("gs_"))
			{
				return text + "Gacha_Box_" + this.rewardType.Substring(3);
			}
			global::EB.Debug.LogError("GachaManager > GachaResult > missing path for reward: '{0}'", new object[] { this.rewardType });
			return string.Empty;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x00009130 File Offset: 0x00007330
		public override string ToString()
		{
			return string.Format("rewardType:{0} rewardCount:{1}", this.rewardType, this.rewardCount);
		}
	}

	// Token: 0x020001B0 RID: 432
	private class PossiblePrizes
	{
		// Token: 0x06000A01 RID: 2561 RVA: 0x00049B44 File Offset: 0x00047D44
		public PossiblePrizes(GachaSet set, List<string> cars)
		{
			this.SetPossiblePrizes = new List<string>();
			if (set != null)
			{
				this.SetPossiblePrizes = this.ConvertPossiblePrizes(set.PossiblePrizes, cars);
				foreach (GachaBox gachaBox in set.Boxes)
				{
					List<string> list = this.ConvertPossiblePrizes(gachaBox.PossiblePrizes, null);
					this.BoxPossiblePrizes[gachaBox.Name] = list;
				}
			}
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x00049BEC File Offset: 0x00047DEC
		private List<string> ConvertPossiblePrizes(List<GachaPossiblePrize> prizes, List<string> cars)
		{
			List<string> list = new List<string>();
			foreach (GachaPossiblePrize gachaPossiblePrize in prizes)
			{
				string text = gachaPossiblePrize.Data;
				if (!string.IsNullOrEmpty(text))
				{
					bool flag = gachaPossiblePrize.Data.StartsWith("car_attribute_") || gachaPossiblePrize.Type == "car";
					bool flag2 = gachaPossiblePrize.Type == "elite";
					if (cars != null && flag)
					{
						cars.Add(text);
					}
					if (flag && !text.StartsWith("car_attribute_"))
					{
						text = "car_attribute_" + text;
					}
					if (flag2)
					{
						text = "elite_car_attribute_" + text;
					}
					list.Add(text);
				}
			}
			return list;
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x00049CE0 File Offset: 0x00047EE0
		public List<string> GetBoxPossiblePrizes(string box)
		{
			List<string> list = null;
			if (!this.BoxPossiblePrizes.TryGetValue(box, out list))
			{
				list = new List<string>();
			}
			return list;
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000A04 RID: 2564 RVA: 0x0000914D File Offset: 0x0000734D
		// (set) Token: 0x06000A05 RID: 2565 RVA: 0x00009155 File Offset: 0x00007355
		public List<string> SetPossiblePrizes { get; private set; }

		// Token: 0x04000A8E RID: 2702
		private Dictionary<string, List<string>> BoxPossiblePrizes = new Dictionary<string, List<string>>();
	}

	// Token: 0x020001B1 RID: 433
	private class GroupInfo
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x00049D0C File Offset: 0x00047F0C
		public GroupInfo(GachaSet set)
		{
			this.RewardCars = new List<string>();
			this.PossiblePrizes = new FastGachaManager.PossiblePrizes(set, this.RewardCars);
			this._set = set;
			if (set != null)
			{
				this.AttractImages = set.AttractImages;
				this.Set = set.Name;
			}
			else
			{
				this.AttractImages = new List<string>();
				this.Set = "Unknown";
			}
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x00049D7C File Offset: 0x00047F7C
		public int GetNumBoxes()
		{
			int num = 0;
			if (this._set != null)
			{
				num = this._set.Boxes.Count;
			}
			return num;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x00049DA8 File Offset: 0x00047FA8
		public GachaBox GetBoxByIndex(int index)
		{
			GachaBox gachaBox = null;
			if (this._set != null && index < this._set.Boxes.Count)
			{
				gachaBox = this._set.Boxes[index];
			}
			return gachaBox;
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x00049DEC File Offset: 0x00047FEC
		public int GetIndexFromBox(string boxName)
		{
			int num = -1;
			if (this._set != null)
			{
				foreach (GachaBox gachaBox in this._set.Boxes)
				{
					if (gachaBox.Name == boxName)
					{
						num = gachaBox.Index;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x0000915E File Offset: 0x0000735E
		// (set) Token: 0x06000A0B RID: 2571 RVA: 0x00009166 File Offset: 0x00007366
		public string Set { get; private set; }

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0000916F File Offset: 0x0000736F
		// (set) Token: 0x06000A0D RID: 2573 RVA: 0x00009177 File Offset: 0x00007377
		public FastGachaManager.PossiblePrizes PossiblePrizes { get; private set; }

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00009180 File Offset: 0x00007380
		// (set) Token: 0x06000A0F RID: 2575 RVA: 0x00009188 File Offset: 0x00007388
		public List<string> RewardCars { get; private set; }

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x00009191 File Offset: 0x00007391
		// (set) Token: 0x06000A11 RID: 2577 RVA: 0x00009199 File Offset: 0x00007399
		public List<string> AttractImages { get; private set; }

		// Token: 0x04000A90 RID: 2704
		private GachaSet _set;
	}
}
