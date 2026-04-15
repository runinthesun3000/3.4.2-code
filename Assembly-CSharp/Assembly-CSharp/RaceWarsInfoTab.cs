using System;
using EB;
using UnityEngine;

// Token: 0x02000327 RID: 807
public class RaceWarsInfoTab : MonoBehaviour
{
	// Token: 0x0600150E RID: 5390 RVA: 0x0008B430 File Offset: 0x00089630
	private void Awake()
	{
		this._banner = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BannerTexture"));
		this._nextPointMStone = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Points"));
		this._nextRewardTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "NextReward_Texture"));
		this._nextRewardSprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "NextReward_Sprite"));
		this._rewardAmount = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Amount"));
		this._rankValue = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_RankValue"));
		if (Profile.Instance.Language == Language.French || Profile.Instance.Language == Language.Italian || Profile.Instance.Language == Language.Spanish || Profile.Instance.Language == Language.Portuguese || Profile.Instance.Language == Language.Russian)
		{
			UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Title"));
			uilabel.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_NextPrizeIn"));
			uilabel2.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel3 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_NextPrize"));
			uilabel3.transform.localScale = this._smallerLabelScaleForLoc;
			UILabel uilabel4 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Rank"));
			uilabel4.transform.localScale = this._smallerLabelScaleForLoc;
		}
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x0008B5CC File Offset: 0x000897CC
	private void Start()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._bannerTextureName = "ui_misc/racewars_info_banner";
		if (!string.IsNullOrEmpty(this._bannerTextureName))
		{
			TexturePoolManager.Instance.LoadTexture(this._bannerTextureName, this, new global::EB.Action<Texture2D>(this.OnBannerImageLoaded));
		}
		int num = this._playerInfo.nextPtsMStone - this._playerInfo.eventPoints;
		if (num > 0)
		{
			this._nextPointMStone.text = num.ToString();
		}
		else
		{
			this._nextPointMStone.text = "--";
		}
		if (this._playerInfo.nextPtsRewards != null && this._playerInfo.nextPtsRewards.Count > 0)
		{
			this.SetReward(this._playerInfo.nextPtsRewards[0]);
		}
		else
		{
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._rewardAmount.gameObject, false);
		}
		if (this._playerInfo.rank <= 0)
		{
			this._rankValue.text = "--";
		}
		else
		{
			this._rankValue.text = this._playerInfo.rank.ToString();
		}
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x0000ED70 File Offset: 0x0000CF70
	private void Update()
	{
		this.UpdateTimeRemaining();
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x0008B72C File Offset: 0x0008992C
	private void UpdateTimeRemaining()
	{
		if (!RaceWarsManager.Instance.RaceWarsOn)
		{
			return;
		}
		int num = RaceWarsManager.Instance.RaceWarsEventEndTime - global::EB.Time.Now;
		int num2 = num / 86400;
		if (num <= 0)
		{
			num = 0;
			num2 = 0;
		}
		string text = Localizer.FormatTime(num % 86400, true);
		UIUtils.SetLabelContents(base.gameObject, "Label_Time", Localizer.Format("ID_UI_RACEWARS_INFO_TIME_LEFT", new object[] { num2, text }));
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x0008B7A8 File Offset: 0x000899A8
	private void SetReward(RaceWarsManager.MileStoneReward reward)
	{
		if (reward == null)
		{
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._rewardAmount.gameObject, false);
			return;
		}
		NGUITools.SetActive(this._rewardAmount.gameObject, true);
		this._rewardAmount.text = reward.quantity.ToString();
		if (reward.type == 2 || reward.type == 3 || reward.type == 9)
		{
			NGUITools.SetActive(this._nextRewardTexture.gameObject, true);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, false);
			TexturePoolManager.Instance.LoadTexture(reward.GetRewardIconName(), this, new global::EB.Action<Texture2D>(this.OnRewardTextureLoaded));
			this._nextRewardTexture.transform.localScale = reward.GetImgScale();
		}
		else if (reward.type == 8 || reward.type == 7)
		{
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, true);
			this._nextRewardSprite.atlas = this._inGameAtlas;
			this._nextRewardSprite.spriteName = reward.GetRewardIconName();
			this._nextRewardSprite.transform.localScale = reward.GetImgScale();
		}
		else
		{
			this._nextRewardSprite.atlas = this._screenAtlas;
			NGUITools.SetActive(this._nextRewardTexture.gameObject, false);
			NGUITools.SetActive(this._nextRewardSprite.gameObject, true);
			this._nextRewardSprite.spriteName = reward.GetRewardIconName();
			this._nextRewardSprite.transform.localScale = reward.GetImgScale();
		}
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x0000ED78 File Offset: 0x0000CF78
	private void OnBannerImageLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._banner.mainTexture = texture;
		}
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x0000ED92 File Offset: 0x0000CF92
	private void OnRewardTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._nextRewardTexture.mainTexture = texture;
		}
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x0000EDAC File Offset: 0x0000CFAC
	private void OnRWnfoClicked()
	{
		ScreenManager.OpenWebView(ScreenManager.PageType.RaceWarsLeaderboard, false);
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x0000EDB5 File Offset: 0x0000CFB5
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._bannerTextureName);
		TexturePoolManager.Instance.ReleaseTexture(this._rewardTextureName);
	}

	// Token: 0x04001666 RID: 5734
	private const int secondsInDay = 86400;

	// Token: 0x04001667 RID: 5735
	private UILabel _nextPointMStone;

	// Token: 0x04001668 RID: 5736
	private UILabel _rewardAmount;

	// Token: 0x04001669 RID: 5737
	private UILabel _rankValue;

	// Token: 0x0400166A RID: 5738
	private UITexture _nextRewardTexture;

	// Token: 0x0400166B RID: 5739
	private UISprite _nextRewardSprite;

	// Token: 0x0400166C RID: 5740
	private UITexture _banner;

	// Token: 0x0400166D RID: 5741
	private string _bannerTextureName;

	// Token: 0x0400166E RID: 5742
	private string _rewardTextureName;

	// Token: 0x0400166F RID: 5743
	private Vector3 _smallerLabelScaleForLoc = new Vector3(18f, 18f, 1f);

	// Token: 0x04001670 RID: 5744
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001671 RID: 5745
	public UIAtlas _screenAtlas;

	// Token: 0x04001672 RID: 5746
	public UIAtlas _inGameAtlas;
}
