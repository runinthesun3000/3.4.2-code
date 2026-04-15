using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002E7 RID: 743
public class OnlineRaceWhileAwayUI : MonoBehaviour
{
	// Token: 0x06001328 RID: 4904 RVA: 0x0000DF17 File Offset: 0x0000C117
	private void Awake()
	{
		this.InitializeOnlineAwayScrollList(this._scrollListItem);
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x0007D3E8 File Offset: 0x0007B5E8
	private void Start()
	{
		this.PopulateScreenData();
		Profile.Instance.CacheSoftCurrency("OnlineWAwayCur", this._totalRewardedCurrency);
		Profile.Instance.CacheRespect("OnlineWAwayResp", this._totalRewardedRespect);
		Hashtable hashtable = new Hashtable();
		hashtable["respect"] = this._totalRewardedRespect;
		hashtable["coins"] = this._totalRewardedCurrency;
		hashtable["totalXp"] = Profile.Instance.XP;
		hashtable["totalCoins"] = Profile.Instance.SoftCurrency + this._totalRewardedCurrency;
		Telemetry.Event("custom/online_while_away", 1, hashtable);
		this.ReportTournamentStats();
		OnlineRaceManager.Instance.SetWhileAwayRewardScreenDisplayed();
		base.StartCoroutine(this.SetClipping());
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x0007D4BC File Offset: 0x0007B6BC
	private void ReportTournamentStats()
	{
		Hashtable hashtable = new Hashtable();
		Hashtable hashtable2 = new Hashtable();
		Hashtable hashtable3 = new Hashtable();
		hashtable["coins"] = this._totalRewardedCurrency;
		hashtable["respect"] = this._totalRewardedRespect;
		TournamentManager.Instance.Report(hashtable, hashtable2, hashtable3);
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x0007D514 File Offset: 0x0007B714
	private void InitializeOnlineAwayScrollList(GameObject scrollListItem)
	{
		if (this._scrollBar != null)
		{
			global::UnityEngine.Object.Destroy(this._scrollBar.gameObject);
		}
		this._scrollBar = (global::UnityEngine.Object.Instantiate(Resources.Load("UI/Widgets/ScrollList/ScrollListPanelSimplified")) as GameObject).GetComponent<ScrollListPanel>();
		this._scrollBar.GridItemPrefab = scrollListItem;
		this._scrollBar.gameObject.transform.parent = base.gameObject.transform;
		this._scrollBar.gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		this._scrollBar.gameObject.transform.localPosition = new Vector3(-380f, -530f, -10f);
		UIAnchor uianchor = this._scrollBar.gameObject.AddComponent<UIAnchor>();
		uianchor.uiCamera = GameObject.Find("Camera").camera;
		uianchor.side = UIAnchor.Side.Center;
		uianchor.relativeOffset = new Vector2(0f, 0.06f);
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x0007D624 File Offset: 0x0007B824
	private void PopulateScreenData()
	{
		int num = 0;
		int num2 = 0;
		this._totalRewardedCurrency = 0;
		this._totalRewardedRespect = 0;
		List<OnlineRaceManager.AwayRaceResult> list = OnlineRaceManager.Instance.CalculateAwayWinLoss(Profile.Instance.TotalAwayTimeSinceLastLogout);
		foreach (OnlineRaceManager.AwayRaceResult awayRaceResult in list)
		{
			string text = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				awayRaceResult.CarRecord.carId.ToString(),
				".jpg"
			});
			string text2 = string.Concat(new string[]
			{
				"file://",
				Application.persistentDataPath,
				"/CarThumb_",
				Hub.Instance.LoginManager.LocalUserId.Value.ToString(),
				"_",
				awayRaceResult.CarRecord.recipe.hash.ToString(),
				".jpg"
			});
			ScrollListItemOnline scrollListItemOnline = this._scrollBar.AddItemToPanel((float)awayRaceResult.Wins, (float)awayRaceResult.Losses, (float)awayRaceResult.RewardedCurrency, (float)awayRaceResult.RewardedRespect, text, text2, awayRaceResult.CarRecord.recipe.Name, 2f);
			this._scrollItemList.Add(scrollListItemOnline);
			num += awayRaceResult.Wins;
			num2 += awayRaceResult.Losses;
			this._totalRewardedCurrency += awayRaceResult.RewardedCurrency;
			this._totalRewardedRespect += awayRaceResult.RewardedRespect;
		}
		if (this._scrollItemList.Count > 0)
		{
			this._scrollItemList[this._scrollItemList.Count - 1].ToggleSeparator(false);
		}
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageWon").GetComponent<UILabel>().text = Localizer.FormatNumber((float)num, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageLost").GetComponent<UILabel>().text = Localizer.FormatNumber((float)num2, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageCurrency").GetComponent<UILabel>().text = Localizer.FormatNumber((float)this._totalRewardedCurrency, true);
		Util.GetObjectExactMatch(base.gameObject, "LabelMessageRespect").GetComponent<UILabel>().text = Localizer.FormatNumber((float)this._totalRewardedRespect, true);
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x0007D8C8 File Offset: 0x0007BAC8
	private void Update()
	{
		if (this._repositionNow)
		{
			this._repositionNow = false;
			UIGrid componentInChildren = this._scrollBar.GetComponentInChildren<UIGrid>();
			UICenterOnChild componentInChildren2 = this._scrollBar.GetComponentInChildren<UICenterOnChild>();
			componentInChildren2.Recenter();
			componentInChildren.repositionNow = true;
		}
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x0007D90C File Offset: 0x0007BB0C
	private IEnumerator SetClipping()
	{
		yield return new WaitForEndOfFrame();
		GameObject contents = Util.GetObjectExactMatch(base.gameObject, "contents");
		UIPanel panel = Util.FindComponent<UIPanel>(contents);
		panel.clipping = UIDrawCall.Clipping.SoftClip;
		panel.clipRange = new Vector4(0f, 0f, 1024f, 0f);
		this._repositionNow = true;
		yield break;
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x0000DF25 File Offset: 0x0000C125
	private void OnCollect()
	{
		Profile.Instance.GrantAllCachedRewards();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x0000DF3B File Offset: 0x0000C13B
	private void OnBackClicked()
	{
		this.OnCollect();
	}

	// Token: 0x04001482 RID: 5250
	public GameObject _scrollListItem;

	// Token: 0x04001483 RID: 5251
	private List<ScrollListItemOnline> _scrollItemList = new List<ScrollListItemOnline>();

	// Token: 0x04001484 RID: 5252
	private ScrollListPanel _scrollBar;

	// Token: 0x04001485 RID: 5253
	private bool _repositionNow;

	// Token: 0x04001486 RID: 5254
	private int _totalRewardedCurrency;

	// Token: 0x04001487 RID: 5255
	private int _totalRewardedRespect;
}
