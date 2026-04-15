using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000337 RID: 823
public class RaceWarsRewardsUI : PopupScript
{
	// Token: 0x0600158E RID: 5518 RVA: 0x0008E758 File Offset: 0x0008C958
	private void Awake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		base.transform.localPosition = new Vector3(2000f, base.transform.localPosition.y, -310f);
		this._startPoint = base.transform.localPosition;
		this._endPoint = new Vector3(0f, base.transform.localPosition.y, -310f);
		this._topBox = Util.GetObjectExactMatch(base.gameObject, "TopBox");
		this._nextRewardLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label"));
		this._titleLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Title_Label"));
		this._currentRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignRewards");
		this._nextRewardsHolder = Util.GetObjectExactMatch(base.gameObject, "AlignNextRewards");
		this._collectBtn = Util.GetObjectExactMatch(base.gameObject, "Collect_btn");
		base.OnAwake();
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0008E870 File Offset: 0x0008CA70
	private void Start()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextPtsRewards);
			this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak >= this._finalStreak)
			{
				NGUITools.SetActive(this._topBox, false);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType);
			}
			else
			{
				this.SetRewards(this._nextRewardsHolder, this._playerInfo.nextStkRewards);
				this._currentMStoneIndex = RaceWarsManager.Instance.GetCurrentMileStoneIndex(RaceWarsRewardsUI._rewardType) - 1;
			}
		}
		this.SetRewards(this._currentRewardsHolder, RaceWarsManager.Instance.GetRewardListAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex));
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, this._startPoint, this._endPoint));
		this.SetLabels();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnRaceWarsRewardsUIOpened", typeof(SequenceEvent_GameEvent));
		base.OnStart();
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0000F134 File Offset: 0x0000D334
	private void Update()
	{
		base.OnUpdate();
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0008E9A0 File Offset: 0x0008CBA0
	private IEnumerator OnCollectRewardsClicked()
	{
		this._collectBtn.collider.enabled = false;
		base.StartCoroutine(this.SlideInOutAnimation(base.gameObject, this._animationDuration, base.transform.localPosition, base.transform.localPosition + new Vector3(2000f, 0f, 0f)));
		yield return new WaitForSeconds(this._animationDuration);
		this.OnClose();
		yield break;
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x0008E9BC File Offset: 0x0008CBBC
	private IEnumerator SlideInOutAnimation(GameObject objectToAnimate, float duration, Vector3 startPoint, Vector3 endPoint)
	{
		LerpAnimation slideAnim = Util.FindComponent<LerpAnimation>(objectToAnimate);
		if (slideAnim == null)
		{
			slideAnim = base.gameObject.AddComponent<LerpAnimation>();
		}
		slideAnim.animationDuration = duration;
		slideAnim.startPoint = startPoint;
		slideAnim.endPoint = endPoint;
		slideAnim.BeginAnimation();
		while (slideAnim.IsAnimating())
		{
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x0008EA14 File Offset: 0x0008CC14
	private void SetLabels()
	{
		if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.STREAK)
		{
			if (this._playerInfo.currentStreak == this._finalStreak)
			{
				this._nextRewardLabel.text = "ID_UI_RACEWARS_REWARDS_FINAL_STREAK";
				GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "NextRewardDescription_Label");
				NGUITools.SetActive(objectExactMatch, false);
			}
			else
			{
				this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_WIN_STREAK_MSTONE", new object[] { this._playerInfo.nextStkMStone });
			}
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_STREAK_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
		else if (RaceWarsRewardsUI._rewardType == RaceWarsManager.REWARD_TYPE.POINT)
		{
			this._nextRewardLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_POINT_MSTONE", new object[] { this._playerInfo.nextPtsMStone });
			this._titleLabel.text = Localizer.Format("ID_UI_RACEWARS_REWARDS_REACHED_POINT_MSTONE", new object[] { RaceWarsManager.Instance.GetMileStoneAtIndex(RaceWarsRewardsUI._rewardType, this._currentMStoneIndex) });
		}
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x0008EB50 File Offset: 0x0008CD50
	private void SetRewards(GameObject rewardsHolder, List<RaceWarsManager.MileStoneReward> rewards)
	{
		if (rewards == null)
		{
			for (int i = 0; i < this._maxRewards; i++)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Label"));
				UISprite uisprite = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Icon"));
				UISprite uisprite2 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_BG"));
				UITexture uitexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + i.ToString() + "_Texture"));
				NGUITools.SetActive(uilabel.gameObject, false);
				NGUITools.SetActive(uisprite.gameObject, false);
				NGUITools.SetActive(uitexture.gameObject, false);
				if (uisprite2 != null)
				{
					NGUITools.SetActive(uisprite2.gameObject, false);
				}
			}
			return;
		}
		if (rewardsHolder != null)
		{
			for (int j = 0; j < this._maxRewards; j++)
			{
				UILabel uilabel2 = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Label"));
				UISprite uisprite3 = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Icon"));
				UISlicedSprite uislicedSprite = Util.FindComponent<UISlicedSprite>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_BG"));
				UITexture uitexture2 = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(rewardsHolder, "Reward" + j.ToString() + "_Texture"));
				if (j < rewards.Count)
				{
					NGUITools.SetActive(uilabel2.gameObject, true);
					if (uislicedSprite != null)
					{
						NGUITools.SetActive(uislicedSprite.gameObject, true);
					}
					uilabel2.text = rewards[j].quantity.ToString();
					if (rewards[j].type == 2 || rewards[j].type == 3 || rewards[j].type == 9)
					{
						NGUITools.SetActive(uisprite3.gameObject, false);
						NGUITools.SetActive(uitexture2.gameObject, true);
						RewardTextureHelper rewardTextureHelper = Util.FindComponent<RewardTextureHelper>(uitexture2.gameObject);
						rewardTextureHelper.LoadTexture(rewards[j].GetRewardIconName());
						uitexture2.transform.localScale = rewards[j].GetImgScale();
					}
					else if (rewards[j].type == 8 || rewards[j].type == 7)
					{
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.atlas = this._inGameAtlas;
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
					else
					{
						uisprite3.atlas = this._screenAtlas;
						NGUITools.SetActive(uisprite3.gameObject, true);
						NGUITools.SetActive(uitexture2.gameObject, false);
						uisprite3.spriteName = rewards[j].GetRewardIconName();
						uisprite3.transform.localScale = rewards[j].GetImgScale();
					}
				}
				else
				{
					NGUITools.SetActive(uilabel2.gameObject, false);
					NGUITools.SetActive(uisprite3.gameObject, false);
					NGUITools.SetActive(uitexture2.gameObject, false);
					if (uislicedSprite != null)
					{
						NGUITools.SetActive(uislicedSprite.gameObject, false);
					}
				}
			}
		}
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x0000EC0A File Offset: 0x0000CE0A
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04001701 RID: 5889
	private float _animationDuration = 0.5f;

	// Token: 0x04001702 RID: 5890
	private Vector3 _startPoint;

	// Token: 0x04001703 RID: 5891
	private Vector3 _endPoint;

	// Token: 0x04001704 RID: 5892
	private GameObject _currentRewardsHolder;

	// Token: 0x04001705 RID: 5893
	private GameObject _nextRewardsHolder;

	// Token: 0x04001706 RID: 5894
	private GameObject _collectBtn;

	// Token: 0x04001707 RID: 5895
	private GameObject _topBox;

	// Token: 0x04001708 RID: 5896
	private UILabel _nextRewardLabel;

	// Token: 0x04001709 RID: 5897
	private UILabel _titleLabel;

	// Token: 0x0400170A RID: 5898
	private int _currentMStoneIndex;

	// Token: 0x0400170B RID: 5899
	private int _finalStreak = 21;

	// Token: 0x0400170C RID: 5900
	private int _maxRewards = 3;

	// Token: 0x0400170D RID: 5901
	public static RaceWarsManager.REWARD_TYPE _rewardType;

	// Token: 0x0400170E RID: 5902
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x0400170F RID: 5903
	public UIAtlas _screenAtlas;

	// Token: 0x04001710 RID: 5904
	public UIAtlas _inGameAtlas;
}
