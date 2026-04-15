using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000321 RID: 801
public class RaceWarsGachaRewardUI : MonoBehaviour
{
	// Token: 0x060014DF RID: 5343 RVA: 0x0008A83C File Offset: 0x00088A3C
	private void Awake()
	{
		if (this.GachaBoxTextureName == null)
		{
			this.GachaBoxTextureName = "Gacha_Box_0";
		}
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
		GameObject objectExactMatch = Util.GetObjectExactMatch(this._middleBox, "RewardIcon");
		TexturePoolManager.Instance.LoadTexture("ui_gacha/" + this.GachaBoxTextureName, this, delegate(Texture2D t)
		{
			this._gachaBoxTexture.mainTexture = t;
		});
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_TRANSACTION_IN_PROGRESS");
		ScreenManager.Instance.EnableQueue = false;
		FastGachaManager.Instance.DoGachaPick("racewars", this.GetCurrentPayoutBox(), 0, "token", SafeAction.Wrap<FastGachaManager.GachaResult>(this, new global::EB.Action<FastGachaManager.GachaResult>(this.GachaResultCallback)));
		this._middleBox.SetActive(false);
		this._nextButton.SetActive(false);
		this._topBarUi.checkSoftCurrency = false;
		this._topBarUi.checkCarTokenCurrency = false;
	}

	// Token: 0x060014E0 RID: 5344 RVA: 0x0008A9F4 File Offset: 0x00088BF4
	private void GachaResultCallback(FastGachaManager.GachaResult result)
	{
		if (result == null)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_UNKNOWN", null);
			global::EB.Debug.LogError("Error did not get a result", new object[0]);
			base.StartCoroutine("AnimateOut");
			return;
		}
		this._reward = result;
		ScreenManager.Instance.EnableQueue = true;
		ScreenManager.Instance.HideBlockingOperationUI();
		this._middleBox.SetActive(true);
		this._nextButton.SetActive(true);
		global::UnityEngine.Debug.Log("My result is: " + result.rewardName + "; And my path is: " + result.GetGachaIconPath());
		base.StartCoroutine("DoAnimations");
	}

	// Token: 0x060014E1 RID: 5345 RVA: 0x0000EC55 File Offset: 0x0000CE55
	private void Update()
	{
		if ((Input.GetMouseButtonDown(0) || Input.touchCount > 0) && this._reward != null)
		{
			this.FinishAllAnimations();
		}
	}

	// Token: 0x060014E2 RID: 5346 RVA: 0x0000EC7E File Offset: 0x0000CE7E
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

	// Token: 0x060014E3 RID: 5347 RVA: 0x0008AAA0 File Offset: 0x00088CA0
	private IEnumerator DoAnimations()
	{
		this._animationStarted = true;
		base.StartCoroutine("AnimateIn");
		yield return null;
		yield break;
	}

	// Token: 0x060014E4 RID: 5348 RVA: 0x0008AABC File Offset: 0x00088CBC
	private IEnumerator AnimateOut()
	{
		this._animateTransitionStarted = true;
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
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

	// Token: 0x060014E5 RID: 5349 RVA: 0x0008AAD8 File Offset: 0x00088CD8
	private IEnumerator AnimateIn()
	{
		float curDelay = 0f;
		float delaySpacer = 0.2f;
		foreach (GameObject obj in new List<GameObject> { this._middleBox, this._nextButton })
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

	// Token: 0x060014E6 RID: 5350 RVA: 0x0008AAF4 File Offset: 0x00088CF4
	private IEnumerator AnimateNextBtnIn()
	{
		Vector3 startPos = this._nextButton.transform.localPosition;
		Vector3 nextPos = startPos - Vector3.right * 4000f;
		AnimatePosition.Do(this._nextButton, EZAnimation.ANIM_MODE.FromTo, startPos, nextPos, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, 0f, null, null);
		yield break;
	}

	// Token: 0x060014E7 RID: 5351 RVA: 0x0008AB10 File Offset: 0x00088D10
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

	// Token: 0x060014E8 RID: 5352 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnAnimInComplete(EZAnimation a)
	{
	}

	// Token: 0x060014E9 RID: 5353 RVA: 0x0008AB2C File Offset: 0x00088D2C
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

	// Token: 0x060014EA RID: 5354 RVA: 0x0000EC9F File Offset: 0x0000CE9F
	private void OnAnimOutComplete(EZAnimation anim)
	{
		global::UnityEngine.Debug.Log("AnimoutComplete");
		ScreenManager.Instance.CloseScreen("RaceWarsGachaRewardUI");
	}

	// Token: 0x060014EB RID: 5355 RVA: 0x0000ECBA File Offset: 0x0000CEBA
	private void OnNextClicked()
	{
		this._topBarUi.checkSoftCurrency = true;
		this._topBarUi.checkCarTokenCurrency = true;
		if (!this._animateTransitionStarted)
		{
			base.StartCoroutine("AnimateOut");
		}
	}

	// Token: 0x060014EC RID: 5356 RVA: 0x0008ABDC File Offset: 0x00088DDC
	private string GetCurrentPayoutBox()
	{
		int num = RaceWarsManager.Instance.PlayerInfo.currentStreak;
		switch (num)
		{
		case 18:
			return "racewars_streak18";
		default:
			if (num == 6)
			{
				return "racewars_streak06";
			}
			if (num != 12)
			{
				return "racewars_streak6";
			}
			return "racewars_streak12";
		case 21:
			return "racewars_streak21";
		}
	}

	// Token: 0x060014ED RID: 5357 RVA: 0x0008AC4C File Offset: 0x00088E4C
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<string> list = GachaSpinner.GenerateAllIconPaths("racewars");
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
		this._gachaIcon.DisplayIcons("racewars", list2, GachaIcon.Type.Spinner);
		this._gachaIcon.fadeOutLast = false;
		this._gachaIcon.playTickSounds = true;
		this._gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x04001633 RID: 5683
	public string GachaBoxTextureName;

	// Token: 0x04001634 RID: 5684
	private bool _animationStarted;

	// Token: 0x04001635 RID: 5685
	private bool _animFinished;

	// Token: 0x04001636 RID: 5686
	private bool _animateTransitionStarted;

	// Token: 0x04001637 RID: 5687
	private GameObject _middleBox;

	// Token: 0x04001638 RID: 5688
	private GameObject _nextButton;

	// Token: 0x04001639 RID: 5689
	private UILabel _wonLabel;

	// Token: 0x0400163A RID: 5690
	private GameObject _wonGlow;

	// Token: 0x0400163B RID: 5691
	private GachaIcon _gachaIcon;

	// Token: 0x0400163C RID: 5692
	private UITexture _gachaBoxTexture;

	// Token: 0x0400163D RID: 5693
	private FastGachaManager.GachaResult _reward;

	// Token: 0x0400163E RID: 5694
	private Animation _gachaBoxAnim;

	// Token: 0x0400163F RID: 5695
	private float flareAnimDelay = 0.8f;

	// Token: 0x04001640 RID: 5696
	public float resultsPopUpDelay = 0.5f;

	// Token: 0x04001641 RID: 5697
	private TopBarUI _topBarUi;
}
