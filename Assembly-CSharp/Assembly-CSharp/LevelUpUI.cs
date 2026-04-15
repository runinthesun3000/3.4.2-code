using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using Gpg;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class LevelUpUI : MonoBehaviour
{
	// Token: 0x060011C4 RID: 4548 RVA: 0x00071140 File Offset: 0x0006F340
	private void Awake()
	{
		this._title = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		this._subtitle = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		this._bg = Util.GetObjectExactMatch(base.gameObject, "bg_front");
		this._whiteBar = Util.GetObjectExactMatch(base.gameObject, "bg_strip");
		this._levelCircleContainer = Util.GetObjectExactMatch(base.gameObject, "LevelCircle");
		this._levelLabel = this._levelCircleContainer.GetComponentInChildren<UILabel>();
		this._levelBGGradient = Util.GetObjectExactMatch(base.gameObject, "Gradient");
		this._levelBG = Util.GetObjectExactMatch(base.gameObject, "levelBG");
		this._levelBGStrips = Util.GetObjects(Util.GetObjectExactMatch(base.gameObject, "levelBGStrips"), "strip");
		Array.Sort<GameObject>(this._levelBGStrips, (GameObject go1, GameObject go2) => go1.name.CompareTo(go2.name));
		this._rewardInfo = Util.GetObjectExactMatch(base.gameObject, "RewardInfo");
		this._rewardValueLabel = Util.GetObjectExactMatch(this._rewardInfo, "LabelRewardVal").GetComponent<UILabel>();
		this._buttonShare = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
		this._buttonClaim = Util.GetObjectExactMatch(base.gameObject, "ButtonClaim");
	}

	// Token: 0x060011C5 RID: 4549 RVA: 0x000712A8 File Offset: 0x0006F4A8
	private void Start()
	{
		UIUtils.ResizeLabelForText(this._title);
		int num = Profile.Instance.Level;
		this.numOfLevels = Profile.Instance.NumOfLevelUpPopups;
		this.numOfLevels--;
		num -= this.numOfLevels;
		this._levelLabel.text = num.ToString();
		if (num >= 1000)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale4Digit, this.fontScale4Digit, 1f);
		}
		else if (num >= 100)
		{
			this._levelLabel.gameObject.transform.localScale = new Vector3(this.fontScale3Digit, this.fontScale3Digit, 1f);
		}
		Tuning.LevelInfo[] levels = Tuning.Instance.Levels;
		int num2 = num - 1;
		if (num2 >= 0 && num2 < levels.Length)
		{
			this._rewardValue = levels[num2].Reward;
			this._rewardValueLabel.text = this._rewardValue.ToString();
		}
		Hub.Instance.LeaderboardManager.ReportScore(1, string.Empty, LeaderboardManager.UpdateType.Set, num, new string[0]);
		if (global::Gpg.Game.IsConnected)
		{
			global::Gpg.Game.SubmitScore(Leaderboards.xp, (long)Profile.Instance.XP);
		}
		Hashtable hashtable = new Hashtable();
		hashtable["car"] = Profile.Instance.Recipe.Name.Replace("car_attribute_", string.Empty);
		hashtable["reward"] = this._rewardValue;
		Telemetry.UserLevel = num;
		Telemetry.Event("levelup", 1, hashtable);
		Telemetry.Flush();
		this.SetupAnimations();
		this.GrantReward();
	}

	// Token: 0x060011C6 RID: 4550 RVA: 0x0007145C File Offset: 0x0006F65C
	private void GrantReward()
	{
		string text = "lvl" + this._levelLabel.text;
		if (!UnlocksManager.Instance.IsUnlocked(text))
		{
			UnlocksManager.Instance.Unlock(text);
			Hub.Instance.WalletManager.Credit(this._rewardValue, "reward_level_" + this._levelLabel.text);
			Hashtable hashtable = new Hashtable();
			hashtable["value"] = this._rewardValue;
			hashtable["source"] = "levelup";
			Telemetry.Event("grant_hard", this._rewardValue, hashtable);
		}
	}

	// Token: 0x060011C7 RID: 4551 RVA: 0x00071504 File Offset: 0x0006F704
	private void SetupAnimations()
	{
		this._originalTransformVectors.Add(this._bg, new LevelUpUI.AnimTargetState
		{
			scale = this._bg.transform.localScale
		});
		this._bg.transform.localScale = new Vector3(this._bg.transform.localScale.x, 0f, this._bg.transform.localScale.z);
		this._originalTransformVectors.Add(this._title.gameObject, new LevelUpUI.AnimTargetState
		{
			alpha = this._title.alpha
		});
		this._title.alpha = 0f;
		this._originalTransformVectors.Add(this._levelCircleContainer, new LevelUpUI.AnimTargetState
		{
			rotation = this._levelCircleContainer.transform.localRotation
		});
		this._levelCircleContainer.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);
		this._originalTransformVectors.Add(this._levelBG, new LevelUpUI.AnimTargetState
		{
			scale = this._levelBG.transform.localScale
		});
		this._levelBG.transform.localScale = new Vector3(0f, this._levelBG.transform.localScale.y, this._levelBG.transform.localScale.z);
		this._originalTransformVectors.Add(this._levelBGStrips[0], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[0].transform.localPosition
		});
		this._levelBGStrips[0].transform.localPosition = Vector3.zero;
		this._levelBGStrips[0].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[1], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[1].transform.localPosition
		});
		this._levelBGStrips[1].transform.localPosition = Vector3.zero;
		this._levelBGStrips[1].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[2], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[2].transform.localPosition
		});
		this._levelBGStrips[2].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[0]].position;
		this._levelBGStrips[2].SetActive(false);
		this._originalTransformVectors.Add(this._levelBGStrips[3], new LevelUpUI.AnimTargetState
		{
			position = this._levelBGStrips[3].transform.localPosition
		});
		this._levelBGStrips[3].transform.localPosition = this._originalTransformVectors[this._levelBGStrips[1]].position;
		this._levelBGStrips[3].SetActive(false);
		this._originalTransformVectors.Add(this._whiteBar, new LevelUpUI.AnimTargetState
		{
			position = this._whiteBar.transform.localPosition
		});
		this._whiteBar.transform.localPosition = this._whiteBar.transform.localPosition + new Vector3(-3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._levelBGGradient, new LevelUpUI.AnimTargetState
		{
			alpha = this._levelBGGradient.GetComponent<UISlicedSprite>().alpha
		});
		this._levelBGGradient.GetComponent<UISlicedSprite>().alpha = 0f;
		this._subtitle.gameObject.SetActive(false);
		this.CaptureOriginalAndSetAlpha(this._rewardInfo, 0f);
		this._originalTransformVectors.Add(this._buttonShare, new LevelUpUI.AnimTargetState
		{
			position = this._buttonShare.transform.localPosition
		});
		this._buttonShare.transform.localPosition = this._buttonShare.transform.localPosition + new Vector3(3000f, 0f, 0f);
		this._originalTransformVectors.Add(this._buttonClaim, new LevelUpUI.AnimTargetState
		{
			position = this._buttonClaim.transform.localPosition
		});
		this._buttonClaim.transform.localPosition = this._buttonClaim.transform.localPosition + new Vector3(3000f, 0f, 0f);
		base.StartCoroutine(this.AnimateIn());
	}

	// Token: 0x060011C8 RID: 4552 RVA: 0x000719F4 File Offset: 0x0006FBF4
	private IEnumerator AnimateIn()
	{
		yield return new WaitForFixedUpdate();
		float curDelay = this.BGAnimDelay;
		this._screenAnims.Add(AnimateScale.Do(this._bg, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._bg].scale, new EZAnimation.Interpolator(EZAnimation.linear), this.BGAnimDuration, curDelay, null, null));
		curDelay += this.BGAnimDuration;
		foreach (TweenAlpha a in this.DoAlphaAnimation(this._title.gameObject, this.TitleAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a);
		}
		this._screenAnims.Add(AnimateRotation.Do(this._levelCircleContainer, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelCircleContainer].rotation.eulerAngles, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelCircleAnimDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[0].SetActive(true);
			this._levelBGStrips[1].SetActive(true);
		})));
		curDelay += Mathf.Max(this.BGAnimDuration, this.LevelCircleAnimDuration + this.LevelCircleAnimDelay);
		this._screenAnims.Add(AnimateScale.Do(this._levelBG, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBG].scale, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGAnimDuration, curDelay, null, null));
		curDelay += this.LevelBGAnimDuration;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[0], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[0]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[1], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[1]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration, curDelay, null, SafeAction.Wrap<EZAnimation>(this, delegate(EZAnimation anim)
		{
			this._levelBGStrips[2].SetActive(true);
			this._levelBGStrips[3].SetActive(true);
		})));
		float staggeredDelay = curDelay + this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime;
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[2], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[2]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._levelBGStrips[3], EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._levelBGStrips[3]].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.LevelBGStripAnimationDuration / 2.5f, staggeredDelay, null, null));
		this._screenAnims.Add(AnimatePosition.Do(this._whiteBar, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._whiteBar].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.WhiteBarAnimDuration, curDelay, null, null));
		curDelay += Mathf.Max(this.LevelBGStripAnimationDuration + this.LevelBGStripStaggerTime, this.WhiteBarAnimDuration);
		foreach (TweenAlpha a2 in this.DoAlphaAnimation(this._levelBGGradient, this.LevelBGGradientAnimation, curDelay))
		{
			this._alphaTweens.Add(a2);
		}
		base.StartCoroutine("DoSubtitleTypewriteEffect", curDelay);
		foreach (TweenAlpha a3 in this.DoAlphaAnimation(this._rewardInfo, this.MessageTextAnimDuration, curDelay))
		{
			this._alphaTweens.Add(a3);
		}
		this._screenAnims.Add(AnimatePosition.Do(this._buttonClaim, EZAnimation.ANIM_MODE.To, this._originalTransformVectors[this._buttonClaim].position, new EZAnimation.Interpolator(EZAnimation.sinusOut), this.ButtonAnimDuration, curDelay, null, null));
		yield return new WaitForFixedUpdate();
		this._animsRegistered = true;
		yield return null;
		yield break;
	}

	// Token: 0x060011C9 RID: 4553 RVA: 0x0000D347 File Offset: 0x0000B547
	private void OnOpenScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnOpenLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060011CA RID: 4554 RVA: 0x0000D359 File Offset: 0x0000B559
	private void OnCloseScreen()
	{
		ScreenManager.Instance.BroadcastMessage("OnCloseLevelUpUI", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x060011CB RID: 4555 RVA: 0x0000D36B File Offset: 0x0000B56B
	private void Update()
	{
		if (this._animsRegistered && (Input.GetMouseButtonDown(0) || Input.touchCount > 0))
		{
			this.FinishAnimations();
		}
	}

	// Token: 0x060011CC RID: 4556 RVA: 0x00071A10 File Offset: 0x0006FC10
	private void FinishAnimations()
	{
		base.StopCoroutine("DoSubtitleTypewriteEffect");
		TypewriterEffect component = this._subtitle.gameObject.GetComponent<TypewriterEffect>();
		if (null != component)
		{
			component.Complete();
		}
		else
		{
			this._subtitle.gameObject.SetActive(true);
		}
		foreach (EZAnimation ezanimation in this._screenAnims)
		{
			ezanimation.End();
		}
		foreach (TweenAlpha tweenAlpha in this._alphaTweens)
		{
			tweenAlpha.enabled = false;
			tweenAlpha.alpha = this._originalTransformVectors[tweenAlpha.gameObject].alpha;
		}
	}

	// Token: 0x060011CD RID: 4557 RVA: 0x00071B18 File Offset: 0x0006FD18
	private IEnumerator DoSubtitleTypewriteEffect(float delay)
	{
		yield return new WaitForSeconds(delay);
		GameObject go = this._subtitle.gameObject;
		go.SetActive(true);
		TypewriterEffect te = go.AddComponent<TypewriterEffect>();
		te.charsPerSecond = this.SubtitleTextTypingSpeed;
		te.enabled = true;
		yield break;
	}

	// Token: 0x060011CE RID: 4558 RVA: 0x00071B44 File Offset: 0x0006FD44
	private void CaptureOriginalAndSetAlpha(GameObject obj, float newAlpha)
	{
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			this._originalTransformVectors.Add(uiwidget.gameObject, new LevelUpUI.AnimTargetState
			{
				alpha = uiwidget.alpha
			});
			uiwidget.alpha = newAlpha;
		}
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x00071BA0 File Offset: 0x0006FDA0
	private List<TweenAlpha> DoAlphaAnimation(GameObject obj, float duration, float delay)
	{
		List<TweenAlpha> list = new List<TweenAlpha>();
		foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(obj))
		{
			TweenAlpha tweenAlpha = uiwidget.gameObject.AddComponent<TweenAlpha>();
			tweenAlpha.duration = duration;
			tweenAlpha.delay = delay;
			tweenAlpha.from = 0f;
			tweenAlpha.to = this._originalTransformVectors[uiwidget.gameObject].alpha;
			tweenAlpha.enabled = true;
			tweenAlpha.onFinished = delegate(UITweener tween)
			{
				global::UnityEngine.Object.Destroy(tween);
				this._alphaTweens.Remove(tween as TweenAlpha);
			};
			list.Add(tweenAlpha);
		}
		return list;
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00071C40 File Offset: 0x0006FE40
	private void Claim(GameObject caller)
	{
		global::EB.Debug.Log("LevelUpUI: Claim " + this._rewardValue, new object[0]);
		if (this._doShare)
		{
			return;
		}
		if (!this._claimed)
		{
			this._claimed = true;
			Profile.Instance.StartCoroutine(Profile.Instance.TimesLeveledUp());
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x00071CA0 File Offset: 0x0006FEA0
	private void Share(GameObject caller)
	{
		if (this._claimed)
		{
			return;
		}
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		this._doShare = true;
		if (Hub.Instance.FacebookManager.HasAccessToken)
		{
			base.StartCoroutine(this.DoShare());
		}
		else
		{
			Hub.Instance.LoginManager.LoginFacebook();
			Hub.Instance.FacebookManager.Authorize(false, new global::EB.Action<string>(this.OnFacebookAuthorize));
		}
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x00071D28 File Offset: 0x0006FF28
	private void OnFacebookAuthorize(string err)
	{
		if (!string.IsNullOrEmpty(err))
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_FACEBOOK", null);
			this._doShare = false;
			return;
		}
		Hub.Instance.FacebookManager.State = SubSystemState.Connecting;
		Hub.Instance.FacebookManager.Connect();
		base.StartCoroutine(this.DoShare());
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0000D394 File Offset: 0x0000B594
	private void ComingSoon(GameObject caller)
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x0000D3A2 File Offset: 0x0000B5A2
	private void OnLoggedIn()
	{
		if (this._doShare && Hub.Instance.FacebookManager.HasAccessToken)
		{
			base.StartCoroutine(this.DoShare());
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x00071D90 File Offset: 0x0006FF90
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		this._doShare = false;
		string title = Localizer.Format("ID_UI_LEVELUP_SHARE_TITLE", new object[0]);
		string subtitle = Localizer.Format("ID_UI_LEVELUP_SHARE_SUB", new object[0]);
		string desc = Localizer.Format("ID_UI_LEVELUP_SHARE_DESC", new object[]
		{
			Hub.Instance.FacebookManager.LocalUser.FirstName,
			this._levelLabel.text
		});
		string imageUrl = "https://s3-us-west-2.amazonaws.com/ffsix/fb_levelup_" + Misc.GetLocaleSuffix() + ".jpg";
		string linkUrl = "https://www.facebook.com/appcenter/ff-six-the-game";
		Hub.Instance.FacebookManager.SDK.StreamPost(title, subtitle, desc, imageUrl, linkUrl);
		ScreenManager.Instance.HideBlockingOperationUI();
		yield break;
	}

	// Token: 0x040012BF RID: 4799
	public float fontScale3Digit = 50f;

	// Token: 0x040012C0 RID: 4800
	public float fontScale4Digit = 35f;

	// Token: 0x040012C1 RID: 4801
	public float BGAnimDuration = 0.3f;

	// Token: 0x040012C2 RID: 4802
	public float BGAnimDelay;

	// Token: 0x040012C3 RID: 4803
	public float TitleAnimDuration = 0.5f;

	// Token: 0x040012C4 RID: 4804
	public float LevelCircleAnimDuration = 0.5f;

	// Token: 0x040012C5 RID: 4805
	public float LevelCircleAnimDelay;

	// Token: 0x040012C6 RID: 4806
	public float LevelBGGradientAnimation = 0.5f;

	// Token: 0x040012C7 RID: 4807
	public float LevelBGAnimDuration = 0.5f;

	// Token: 0x040012C8 RID: 4808
	public float LevelBGStripAnimationDuration = 0.5f;

	// Token: 0x040012C9 RID: 4809
	public float LevelBGStripStaggerTime = 0.2f;

	// Token: 0x040012CA RID: 4810
	public int SubtitleTextTypingSpeed = 40;

	// Token: 0x040012CB RID: 4811
	public float WhiteBarAnimDuration = 0.5f;

	// Token: 0x040012CC RID: 4812
	public float WhiteBarTextAnimDuration = 0.5f;

	// Token: 0x040012CD RID: 4813
	public float MessageTextAnimDuration = 0.5f;

	// Token: 0x040012CE RID: 4814
	public float ButtonAnimDuration = 0.5f;

	// Token: 0x040012CF RID: 4815
	public float ButtonAnimStaggerTime = 0.25f;

	// Token: 0x040012D0 RID: 4816
	private int _rewardValue;

	// Token: 0x040012D1 RID: 4817
	private bool _doShare;

	// Token: 0x040012D2 RID: 4818
	private bool _animsRegistered;

	// Token: 0x040012D3 RID: 4819
	public int numOfLevels;

	// Token: 0x040012D4 RID: 4820
	private UILabel _title;

	// Token: 0x040012D5 RID: 4821
	private UILabel _subtitle;

	// Token: 0x040012D6 RID: 4822
	private GameObject _bg;

	// Token: 0x040012D7 RID: 4823
	private GameObject _whiteBar;

	// Token: 0x040012D8 RID: 4824
	private GameObject _levelCircleContainer;

	// Token: 0x040012D9 RID: 4825
	private UILabel _levelLabel;

	// Token: 0x040012DA RID: 4826
	private GameObject _levelBGGradient;

	// Token: 0x040012DB RID: 4827
	private GameObject _levelBG;

	// Token: 0x040012DC RID: 4828
	private GameObject[] _levelBGStrips;

	// Token: 0x040012DD RID: 4829
	private GameObject _rewardInfo;

	// Token: 0x040012DE RID: 4830
	private UILabel _rewardValueLabel;

	// Token: 0x040012DF RID: 4831
	private GameObject _buttonShare;

	// Token: 0x040012E0 RID: 4832
	private GameObject _buttonClaim;

	// Token: 0x040012E1 RID: 4833
	private Dictionary<GameObject, LevelUpUI.AnimTargetState> _originalTransformVectors = new Dictionary<GameObject, LevelUpUI.AnimTargetState>();

	// Token: 0x040012E2 RID: 4834
	private List<EZAnimation> _screenAnims = new List<EZAnimation>();

	// Token: 0x040012E3 RID: 4835
	private List<TweenAlpha> _alphaTweens = new List<TweenAlpha>();

	// Token: 0x040012E4 RID: 4836
	private bool _claimed;

	// Token: 0x020002C0 RID: 704
	private struct AnimTargetState
	{
		// Token: 0x040012E6 RID: 4838
		public Vector3 position;

		// Token: 0x040012E7 RID: 4839
		public Vector3 scale;

		// Token: 0x040012E8 RID: 4840
		public Quaternion rotation;

		// Token: 0x040012E9 RID: 4841
		public float alpha;
	}
}
