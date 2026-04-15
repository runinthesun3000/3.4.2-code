using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200036E RID: 878
public class TestTrackResultsUI : ResultsUI
{
	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x0600173B RID: 5947 RVA: 0x0000FE42 File Offset: 0x0000E042
	// (set) Token: 0x0600173C RID: 5948 RVA: 0x0000FE4A File Offset: 0x0000E04A
	public global::EB.Action<TestTrackResultsUI.TEST_TRACK_RESULT_ACTION> Callback
	{
		get
		{
			return this._callback;
		}
		set
		{
			this._callback = value;
		}
	}

	// Token: 0x0600173D RID: 5949 RVA: 0x0009D350 File Offset: 0x0009B550
	private void Awake()
	{
		this._emitter = base.GetComponent<AudioEmitter>();
		this._generalEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._generalEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._rankLabel = Util.GetObjectExactMatch(base.gameObject, "LabelRankVal").GetComponent<UILabel>();
		this._epLabel = Util.GetObjectExactMatch(base.gameObject, "LabelEPVal").GetComponent<UILabel>();
		this._epTotalLabel = Util.GetObjectExactMatch(base.gameObject, "LabelTotalEPVal").GetComponent<UILabel>();
		this._gachaGlowLarge = Util.GetObjectExactMatch(base.gameObject, "GachaGlowLarge");
		this._gachaGlow = Util.GetObjectExactMatch(base.gameObject, "GachaGlow");
		this._gachaBoxTexture = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<UITexture>();
		this._classFlag = Util.GetObjectExactMatch(base.gameObject, "FLAG");
		this._classTitle = Util.GetObjectExactMatch(base.gameObject, "FLAG_title");
		NGUITools.SetActive(this._gachaGlowLarge, false);
		NGUITools.SetActive(this._gachaGlow, false);
		this._completeRacesLabel = Util.GetObjectExactMatch(base.gameObject, "CompletedRacesLabel").GetComponent<UILabel>();
		this._streakProgress = Util.GetObjectExactMatch(base.gameObject, "StreakProgress").GetComponent<StreakProgress>();
		this._streakProgress.InitAudio(this._emitter, this._generalEmitter, this._textFlash);
		this._streakProgress.Init(6, TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId) - 1, null, false, false, false);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Share_btn");
		NGUITools.SetActive(objectExactMatch, true);
		this._originalPositions["MiddleBox"] = Util.GetObjectExactMatch(base.gameObject, "MiddleBox").transform.localPosition;
		this._originalPositions["TopInfo"] = Util.GetObjectExactMatch(base.gameObject, "TopInfo").transform.localPosition;
		this._originalPositions["BottomBox"] = Util.GetObjectExactMatch(base.gameObject, "BottomBox").transform.localPosition;
		this._originalPositions["Share_btn"] = Util.GetObjectExactMatch(base.gameObject, "Share_btn").transform.localPosition;
		this._originalPositions["Next_btn"] = Util.GetObjectExactMatch(base.gameObject, "Next_btn").transform.localPosition;
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		this._newPositions.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		foreach (GameObject gameObject in this._newPositions)
		{
			gameObject.transform.localPosition = gameObject.transform.localPosition + Vector3.left * 3000f;
		}
		MapManager.Class @class = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		string gachaBoxTexture = this.GetGachaBoxTexture(@class);
		TexturePoolManager.Instance.LoadTexture("ui_misc/" + gachaBoxTexture, this, new global::EB.Action<Texture2D>(this.OnGachaBoxLoaded));
		Color color = Tuning.Instance.TierColors[Mathf.Clamp(@class - MapManager.Class.ONE, 0, 10)];
		this._classFlag.GetComponent<UISprite>().color = color;
		UILabel component = this._classTitle.GetComponent<UILabel>();
		int num = (int)@class;
		component.text = num.ToString();
		Util.GetObjectExactMatch(base.gameObject, "FreeSpinLabel").GetComponent<UILabel>().color = color;
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			objectExactMatch.collider.enabled = false;
			UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId))
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Share_btn"), false);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Next_btn"), false);
		}
	}

	// Token: 0x0600173E RID: 5950 RVA: 0x0009D7FC File Offset: 0x0009B9FC
	private void Start()
	{
		this.calculateRewards();
		this._menuIsSkippable = true;
		int num = Mathf.Max(0, TournamentManager.Instance.GetTestEventTotalEP() - this._newEventPointsReward);
		this._epLabel.text = "0";
		this._epTotalLabel.text = Localizer.FormatNumber((float)num, true);
		this._completeRacesLabel.text = (TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId) - 1).ToString();
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTestTrackResultsUIOpened", typeof(SequenceEvent_GameEvent));
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x0600173F RID: 5951 RVA: 0x0000FE53 File Offset: 0x0000E053
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x06001740 RID: 5952 RVA: 0x0009D8A0 File Offset: 0x0009BAA0
	private void FinishAllAnimations()
	{
		if (!this._animationStarted)
		{
			return;
		}
		if (this._animFinished)
		{
			return;
		}
		base.CalculateNewXpAndLevel();
		this._streakProgress.ForceFinishAnimations();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		Profile.Instance.GrantCachedRewards("result");
		this._animFinished = true;
	}

	// Token: 0x06001741 RID: 5953 RVA: 0x0000FE71 File Offset: 0x0000E071
	private void OnGachaBoxLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._gachaBoxTexture.mainTexture = texture;
			this._gachaBoxTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06001742 RID: 5954 RVA: 0x0009D904 File Offset: 0x0009BB04
	private void calculateRewards()
	{
		int carProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		MapManager.Class @class = RaceDB.GetClass(Profile.Instance.CurrentRaceId);
		this._newEventPointsReward = TournamentManager.Instance.GetEPForTestTrack(@class, carProgress - 1);
	}

	// Token: 0x06001743 RID: 5955 RVA: 0x0009D94C File Offset: 0x0009BB4C
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		float delay = 0.5f;
		int currentProgress = TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
		base.StartCoroutine("AnimateIn");
		yield return new WaitForSeconds(this._animateInDelay);
		this._streakProgress.AnimateCurrentArrow(this._animationDuration, delay);
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay);
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._completeRacesLabel, (float)(currentProgress - 1), (float)currentProgress, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._completeRacesLabel);
		});
		this._streakProgress.AnimateCurrentCircle(this._streakProgress.WinColor);
		if (currentProgress >= 6)
		{
			GameObject drawCircle = Util.GetObjectExactMatch(base.gameObject, "DrawInFront");
			NGUITools.SetActive(drawCircle, true);
			base.StartCoroutine("AnimateGachaShine");
		}
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay);
		this.AnimateCurrentEP();
		delay += this._animationDuration;
		yield return new WaitForSeconds(delay / 2f);
		this.AnimateTotalEP();
		if (!this._bonusAnimationStarted)
		{
			base.StartCoroutine("StartBonusStampAnimation");
		}
		yield return new WaitForSeconds(delay);
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && !this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
		yield break;
	}

	// Token: 0x06001744 RID: 5956 RVA: 0x0009D968 File Offset: 0x0009BB68
	private void AnimateCurrentEP()
	{
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._epLabel, 0f, (float)this._newEventPointsReward, "+", null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._epLabel);
		});
	}

	// Token: 0x06001745 RID: 5957 RVA: 0x0009D9BC File Offset: 0x0009BBBC
	private void AnimateTotalEP()
	{
		int testEventTotalEP = TournamentManager.Instance.GetTestEventTotalEP();
		int num = testEventTotalEP - this._newEventPointsReward;
		AnimateText.TextAnimation textAnimation = AnimateText.Do(this._epTotalLabel, (float)num, (float)testEventTotalEP, null, null, AnimateText.Formatting.Int, this._animationDuration, 0f, null, null);
		textAnimation.OnAnimationFinishedDelegate = SafeAction.Wrap<UILabel>(this, delegate(UILabel label)
		{
			base.GlowText(this._epTotalLabel);
		});
	}

	// Token: 0x06001746 RID: 5958 RVA: 0x0009DA18 File Offset: 0x0009BC18
	private IEnumerator AnimateGachaShine()
	{
		Vector3 fullScale = this._gachaGlowLarge.transform.localScale;
		float xScale = this._gachaGlowLarge.transform.localScale.x;
		float yScale = this._gachaGlowLarge.transform.localScale.y;
		float timer = 0f;
		float _pulseTime = 1f;
		float newXScale = 0f;
		float newYScale = 0f;
		NGUITools.SetActive(this._gachaGlow, true);
		NGUITools.SetActive(this._gachaGlowLarge, true);
		this._gachaGlowLarge.transform.localScale = Vector3.forward;
		for (;;)
		{
			timer += global::UnityEngine.Time.fixedDeltaTime;
			float visTimer = timer % _pulseTime;
			timer %= _pulseTime * 2f;
			if (!(this._gachaGlowLarge != null))
			{
				break;
			}
			if (timer > 1f)
			{
				newXScale = xScale - xScale * visTimer;
				newYScale = yScale - yScale * visTimer;
				this._gachaGlowLarge.transform.localScale = new Vector3(newXScale, newYScale, 1f);
				if (newXScale <= 10f || newYScale <= 10f)
				{
					break;
				}
			}
			else
			{
				newXScale = xScale * visTimer;
				newYScale = yScale * visTimer;
				this._gachaGlowLarge.transform.localScale = new Vector3(newXScale, newYScale, 1f);
			}
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x06001747 RID: 5959 RVA: 0x0009DA34 File Offset: 0x0009BC34
	private IEnumerator StartBonusStampAnimation()
	{
		if (this._bonusAnimationStarted)
		{
			yield return null;
		}
		this._bonusAnimationStarted = true;
		yield break;
	}

	// Token: 0x06001748 RID: 5960 RVA: 0x0009DA50 File Offset: 0x0009BC50
	private IEnumerator AnimateOut()
	{
		if (!this._xpAnimFinished)
		{
			yield return null;
		}
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		List<GameObject> animateObjects = new List<GameObject>();
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnAnimOutComplete);
		yield return new WaitForSeconds(delaySpacer);
		foreach (GameObject obj in animateObjects)
		{
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 newPos = currentPos + Vector3.left * 3000f;
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, newPos, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.4f, curDelay, null, cb);
			curDelay += delaySpacer;
			cb = null;
		}
		yield break;
	}

	// Token: 0x06001749 RID: 5961 RVA: 0x0009DA6C File Offset: 0x0009BC6C
	public IEnumerator AnimateIn()
	{
		this._animateInDelay = 0f;
		float delaySpacer = 0.2f;
		List<GameObject> animateObjects = new List<GameObject>();
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "TopInfo"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "MiddleBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "BottomBox"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Next_btn"));
		animateObjects.Add(Util.GetObjectExactMatch(base.gameObject, "Share_btn"));
		if (TournamentCarUseTracker.Instance.IsCarComplete(Profile.Instance.ActiveCarId) && !this._firstAnimateIn)
		{
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Share_btn"), true);
			NGUITools.SetActive(Util.GetObjectExactMatch(base.gameObject, "Next_btn"), true);
		}
		this._firstAnimateIn = false;
		foreach (GameObject obj in animateObjects)
		{
			Vector3 currentPos = obj.transform.localPosition + Vector3.left * 3000f;
			Vector3 nextPos = this._originalPositions[obj.name];
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, this._animateInDelay, null, null);
			this._animateInDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x0600174A RID: 5962 RVA: 0x0009DA88 File Offset: 0x0009BC88
	private void OnAnimOutComplete(EZAnimation anim)
	{
		if (TournamentCarUseTracker.Instance.IsSetCarProgressInProgress(Profile.Instance.ActiveCarId))
		{
			Coroutines.SetTimeout(SafeAction.Wrap(this, delegate
			{
				this.OnAnimOutComplete(null);
			}), 1000);
		}
		else
		{
			string prizeForCarProgress = TournamentCarUseTracker.Instance.GetPrizeForCarProgress(Profile.Instance.ActiveCarId, false);
			if (!string.IsNullOrEmpty(prizeForCarProgress))
			{
				ScreenManager.Instance.OpenScreen("TestTrackPayoutUI", true);
			}
			else
			{
				this.OnNextClicked();
			}
		}
	}

	// Token: 0x0600174B RID: 5963 RVA: 0x00002A75 File Offset: 0x00000C75
	protected override void OnBackClicked()
	{
	}

	// Token: 0x0600174C RID: 5964 RVA: 0x0009DB10 File Offset: 0x0009BD10
	private string GetGachaBoxTexture(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return "RaceWars_Bonusbox_T1";
		case MapManager.Class.TWO:
			return "RaceWars_Bonusbox_T2";
		case MapManager.Class.THREE:
			return "RaceWars_Bonusbox_T3";
		case MapManager.Class.FOUR:
			return "RaceWars_Bonusbox_T4";
		case MapManager.Class.FIVE:
			return "RaceWars_Bonusbox_T5";
		case MapManager.Class.SIX:
			return "RaceWars_Bonusbox_T6";
		default:
			return "RaceWars_Bonusbox_T1";
		}
	}

	// Token: 0x0600174D RID: 5965 RVA: 0x0000FE96 File Offset: 0x0000E096
	private new void OnNextClicked()
	{
		base.GetReadyForGarageScene();
		if (this.Callback != null)
		{
			this.Callback(TestTrackResultsUI.TEST_TRACK_RESULT_ACTION.NEXT);
		}
	}

	// Token: 0x0600174E RID: 5966 RVA: 0x0000DFD5 File Offset: 0x0000C1D5
	private new void OnShareClicked()
	{
		ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
	}

	// Token: 0x04001923 RID: 6435
	public float _animationDuration = 1f;

	// Token: 0x04001924 RID: 6436
	public float _animateInDelay;

	// Token: 0x04001925 RID: 6437
	private global::EB.Action<TestTrackResultsUI.TEST_TRACK_RESULT_ACTION> _callback;

	// Token: 0x04001926 RID: 6438
	private StreakProgress _streakProgress;

	// Token: 0x04001927 RID: 6439
	private int _newEventPointsReward;

	// Token: 0x04001928 RID: 6440
	private bool _animationStarted;

	// Token: 0x04001929 RID: 6441
	private bool _bonusAnimationStarted;

	// Token: 0x0400192A RID: 6442
	private bool _animateTransitionStarted;

	// Token: 0x0400192B RID: 6443
	private bool _firstAnimateIn = true;

	// Token: 0x0400192C RID: 6444
	private UILabel _rankLabel;

	// Token: 0x0400192D RID: 6445
	private UILabel _epLabel;

	// Token: 0x0400192E RID: 6446
	private UILabel _epTotalLabel;

	// Token: 0x0400192F RID: 6447
	private GameObject _gachaGlow;

	// Token: 0x04001930 RID: 6448
	private GameObject _gachaGlowLarge;

	// Token: 0x04001931 RID: 6449
	private UITexture _gachaBoxTexture;

	// Token: 0x04001932 RID: 6450
	private GameObject _classFlag;

	// Token: 0x04001933 RID: 6451
	private GameObject _classTitle;

	// Token: 0x04001934 RID: 6452
	private UILabel _completeRacesLabel;

	// Token: 0x04001935 RID: 6453
	private Dictionary<string, Vector3> _originalPositions = new Dictionary<string, Vector3>();

	// Token: 0x04001936 RID: 6454
	private List<GameObject> _newPositions = new List<GameObject>();

	// Token: 0x0200036F RID: 879
	public enum TEST_TRACK_RESULT_ACTION
	{
		// Token: 0x04001938 RID: 6456
		NEXT,
		// Token: 0x04001939 RID: 6457
		SHARE
	}
}
