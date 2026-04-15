using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000368 RID: 872
public class TestTrackPayoutUI : MonoBehaviour
{
	// Token: 0x0600170D RID: 5901 RVA: 0x0009C7B8 File Offset: 0x0009A9B8
	private void Awake()
	{
		if (this.GachaBoxTextureName == null)
		{
			this.GachaBoxTextureName = "Gacha_Box_0";
		}
		this._topInfo = Util.GetObjectExactMatch(base.gameObject, "TopInfo");
		this._middleBox = Util.GetObjectExactMatch(base.gameObject, "MiddleBox");
		this._nextButton = Util.GetObjectExactMatch(base.gameObject, "Next_btn");
		this._wonLabel = Util.GetObjectExactMatch(this._middleBox, "WonLabel").GetComponent<UILabel>();
		this._wonGlow = Util.GetObjectExactMatch(base.gameObject, "WonGlow");
		this._wonLabel.text = string.Empty;
		this._gachaIcon = Util.FindComponent<GachaIcon>(base.gameObject);
		this._topBarUi = Util.FindComponent<TopBarUI>(ScreenManager.Instance.gameObject);
		this._gachaBoxTexture = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<UITexture>();
		this._gachaBoxAnim = Util.GetObjectExactMatch(base.gameObject, "GachaBox").GetComponent<Animation>();
		this._gachaBoxAnim.Stop();
		NGUITools.SetActive(this._wonGlow, false);
		TexturePoolManager.Instance.LoadTexture("ui_gacha/" + this.GachaBoxTextureName, this, delegate(Texture2D t)
		{
			this._gachaBoxTexture.mainTexture = t;
		});
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
		ScreenManager.Instance.EnableQueue = false;
		string prizeForCarProgress = TournamentCarUseTracker.Instance.GetPrizeForCarProgress(Profile.Instance.ActiveCarId, true);
		if (!string.IsNullOrEmpty(prizeForCarProgress))
		{
			FastGachaManager.Instance.DoGachaPick("trials", prizeForCarProgress, 0, "token", SafeAction.Wrap<FastGachaManager.GachaResult>(this, new global::EB.Action<FastGachaManager.GachaResult>(this.GachaResultCallback)));
		}
		else
		{
			this.OnAnimOutComplete(null);
		}
		this._topInfo.SetActive(false);
		this._middleBox.SetActive(false);
		this._nextButton.SetActive(false);
		this._topBarUi.checkSoftCurrency = false;
		this._topBarUi.checkCarTokenCurrency = false;
	}

	// Token: 0x0600170E RID: 5902 RVA: 0x0009C9A8 File Offset: 0x0009ABA8
	private void GachaResultCallback(FastGachaManager.GachaResult result)
	{
		this._reward = result;
		ScreenManager.Instance.EnableQueue = true;
		ScreenManager.Instance.HideBlockingOperationUI();
		this._topInfo.SetActive(true);
		this._middleBox.SetActive(true);
		this._nextButton.SetActive(true);
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x0600170F RID: 5903 RVA: 0x0000FD08 File Offset: 0x0000DF08
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && this._reward != null)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x06001710 RID: 5904 RVA: 0x0000FD31 File Offset: 0x0000DF31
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
		this._animFinished = true;
	}

	// Token: 0x06001711 RID: 5905 RVA: 0x0009CA04 File Offset: 0x0009AC04
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		base.StartCoroutine("AnimateIn");
		yield return null;
		yield break;
	}

	// Token: 0x06001712 RID: 5906 RVA: 0x0009CA20 File Offset: 0x0009AC20
	private IEnumerator AnimateOut()
	{
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._topInfo, this._middleBox, this._nextButton })
		{
			global::EB.Action<EZAnimation> cb;
			if (obj == this._nextButton)
			{
				cb = new global::EB.Action<EZAnimation>(this.OnAnimOutComplete);
			}
			else
			{
				cb = null;
			}
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 newPos = currentPos + Vector3.right * 4000f;
			AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, currentPos, newPos, new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.4f, curDelay, null, cb);
			curDelay += delaySpacer;
		}
		yield break;
	}

	// Token: 0x06001713 RID: 5907 RVA: 0x0009CA3C File Offset: 0x0009AC3C
	private IEnumerator AnimateIn()
	{
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._topInfo, this._middleBox, this._nextButton })
		{
			Vector3 currentPos = obj.transform.localPosition;
			Vector3 startPos = currentPos + Vector3.right * 4000f;
			obj.transform.localPosition = startPos;
			if (!(obj == this._nextButton))
			{
				global::EB.Action<EZAnimation> cb = ((!(obj == this._middleBox)) ? null : SafeAction.Wrap<EZAnimation>(this, new global::EB.Action<EZAnimation>(this.OnAnimInComplete)));
				AnimatePosition.Do(obj, EZAnimation.ANIM_MODE.FromTo, startPos, currentPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, curDelay, null, cb);
				curDelay += delaySpacer;
			}
		}
		yield return new WaitForSeconds(curDelay);
		this._gachaBoxAnim.Play();
		yield return new WaitForSeconds(this._gachaBoxAnim.clip.length * this.flareAnimDelay);
		base.StartCoroutine("AnimateFlare");
		while (this._gachaBoxAnim.isPlaying)
		{
			yield return null;
		}
		NGUITools.SetActive(this._gachaBoxTexture.gameObject, false);
		this.SpinToResult(Tuning.Instance.GachaSpinAnimFastTickIcons, SafeAction.Wrap(this, new global::EB.Action(this.OnGachaSpinComplete)));
		yield break;
	}

	// Token: 0x06001714 RID: 5908 RVA: 0x0009CA58 File Offset: 0x0009AC58
	private IEnumerator AnimateNextBtnIn()
	{
		Vector3 startPos = this._nextButton.transform.localPosition;
		Vector3 nextPos = startPos - Vector3.right * 4000f;
		AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, startPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, null);
		yield break;
	}

	// Token: 0x06001715 RID: 5909 RVA: 0x0009CA74 File Offset: 0x0009AC74
	private IEnumerator AnimateFlare()
	{
		GameObject flare = Util.GetObjectExactMatch(base.gameObject, "Flare");
		Vector3 flareOriginalScale = flare.transform.localScale;
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play();
		while (flareAnim.isPlaying)
		{
			yield return null;
		}
		flare.transform.localScale = flareOriginalScale;
		yield break;
	}

	// Token: 0x06001716 RID: 5910 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnAnimInComplete(EZAnimation a)
	{
	}

	// Token: 0x06001717 RID: 5911 RVA: 0x0009CA90 File Offset: 0x0009AC90
	private void OnGachaSpinComplete()
	{
		string text = this._reward.rewardName;
		if (this._reward.rewardType.Contains("ecl_"))
		{
			text = "ID_UI_RACEWARS_PROMO_LICENSE";
		}
		string text2;
		if (this._reward.rewardCount > 1)
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_MULTIPLE", new object[]
			{
				this._reward.rewardCount,
				text
			});
		}
		else
		{
			text2 = Localizer.Format("ID_UI_GACHA_RESULTS_DESC_SINGLE", new object[] { text });
		}
		this._wonLabel.text = text2;
		NGUITools.SetActive(this._wonGlow, true);
		base.StartCoroutine("AnimateNextBtnIn");
	}

	// Token: 0x06001718 RID: 5912 RVA: 0x0000FD52 File Offset: 0x0000DF52
	private void OnAnimOutComplete(EZAnimation anim)
	{
		ScreenManager.Instance.CloseScreen();
		base.StartCoroutine(ScreenManager.Instance.GetScreen("TestTrackResultsUI").GetComponent<TestTrackResultsUI>().AnimateIn());
	}

	// Token: 0x06001719 RID: 5913 RVA: 0x0000FD7E File Offset: 0x0000DF7E
	private void OnNextClicked()
	{
		this._topBarUi.checkSoftCurrency = true;
		this._topBarUi.checkCarTokenCurrency = true;
		if (!this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x0600171A RID: 5914 RVA: 0x0009CB40 File Offset: 0x0009AD40
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<string> list = GachaSpinner.GenerateAllIconPaths("trials");
		List<GachaIcon.Icon> list2 = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float num = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		List<string> list3 = GachaSpinner.RandomizeIcons(list, gachaSpinAnimFastTickIcons + gachaSpinAnimSlowingTickIcons);
		string gachaIconPath = this._reward.GetGachaIconPath();
		for (int i = spinCount; i < gachaSpinAnimFastTickIcons; i++)
		{
			string text = list3[0];
			list3.RemoveAt(0);
			string carName = GachaSpinner.GetCarName(text, false);
			list2.Add(new GachaIcon.Icon(text, num, num * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
		}
		for (int j = 0; j < gachaSpinAnimSlowingTickIcons; j++)
		{
			string text2;
			do
			{
				text2 = list3[0];
				list3.RemoveAt(0);
			}
			while (j == gachaSpinAnimSlowingTickIcons - 1 && text2 == gachaIconPath);
			string carName2 = GachaSpinner.GetCarName(text2, false);
			list2.Add(new GachaIcon.Icon(text2, num, num * gachaSpinFadeTimeRatio, carName2, !string.IsNullOrEmpty(carName2), false));
			num *= gachaSpinAnimSlowdownRatio;
		}
		string carName3 = GachaSpinner.GetCarName(gachaIconPath, false);
		list2.Add(new GachaIcon.Icon(gachaIconPath, num, num * gachaSpinFadeTimeRatio, carName3, !string.IsNullOrEmpty(carName3), false));
		this._gachaIcon.DisplayIcons("trials", list2, GachaIcon.Type.Spinner);
		this._gachaIcon.fadeOutLast = false;
		this._gachaIcon.playTickSounds = true;
		this._gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x040018EF RID: 6383
	public string GachaBoxTextureName;

	// Token: 0x040018F0 RID: 6384
	private bool _animationStarted;

	// Token: 0x040018F1 RID: 6385
	private bool _animFinished;

	// Token: 0x040018F2 RID: 6386
	private bool _animateTransitionStarted;

	// Token: 0x040018F3 RID: 6387
	private GameObject _topInfo;

	// Token: 0x040018F4 RID: 6388
	private GameObject _middleBox;

	// Token: 0x040018F5 RID: 6389
	private GameObject _nextButton;

	// Token: 0x040018F6 RID: 6390
	private UILabel _wonLabel;

	// Token: 0x040018F7 RID: 6391
	private GameObject _wonGlow;

	// Token: 0x040018F8 RID: 6392
	private GachaIcon _gachaIcon;

	// Token: 0x040018F9 RID: 6393
	private UITexture _gachaBoxTexture;

	// Token: 0x040018FA RID: 6394
	private FastGachaManager.GachaResult _reward;

	// Token: 0x040018FB RID: 6395
	private Animation _gachaBoxAnim;

	// Token: 0x040018FC RID: 6396
	private float flareAnimDelay = 0.8f;

	// Token: 0x040018FD RID: 6397
	public float resultsPopUpDelay = 0.5f;

	// Token: 0x040018FE RID: 6398
	private TopBarUI _topBarUi;
}
