using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class LoadingUI : MonoBehaviour
{
	// Token: 0x060011ED RID: 4589 RVA: 0x0007269C File Offset: 0x0007089C
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label_Loading");
		this._loadingLabel = objectExactMatch.GetComponent<UILabel>();
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Label_Tip");
		this._tipLabel = objectExactMatch2.GetComponent<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this._tipBG = Util.GetObjectExactMatch(base.gameObject, "tip_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
		NGUITools.SetActive(base.gameObject, false);
	}

	// Token: 0x060011EE RID: 4590 RVA: 0x0007275C File Offset: 0x0007095C
	public void Show(bool show)
	{
		if (show)
		{
			this._loadingLabel.text = "ID_UI_LOADING";
			this._loadingLabel.MarkAsChanged();
			this.ToggleLoadingScreenGameObjs();
			this.startTime = global::UnityEngine.Time.time;
			NGUITools.SetActive(base.gameObject, show);
			this.doClose = false;
			string randomLocalizedTip = LoadingTipDB.GetRandomLocalizedTip();
			bool flag = !string.IsNullOrEmpty(randomLocalizedTip) && Setup.Instance.FirstLoadingScreenDisplayed;
			this._tipLabel.text = ((!flag) ? string.Empty : randomLocalizedTip);
			this._tipBG.SetActive(flag);
			Setup.Instance.FirstLoadingScreenDisplayed = true;
		}
		else
		{
			this.doClose = true;
		}
	}

	// Token: 0x060011EF RID: 4591 RVA: 0x0000C65E File Offset: 0x0000A85E
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x060011F0 RID: 4592 RVA: 0x0000D4B9 File Offset: 0x0000B6B9
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		this.SetAlphaBack();
	}

	// Token: 0x060011F1 RID: 4593 RVA: 0x0007280C File Offset: 0x00070A0C
	private void SetAlphaBack()
	{
		foreach (TweenColor tweenColor in this.tweenColorItems)
		{
			tweenColor.enabled = false;
			if (tweenColor.gameObject != null)
			{
				UISprite uisprite = Util.FindComponent<UISprite>(tweenColor.gameObject);
				if (uisprite != null)
				{
					Color color = uisprite.color;
					color.a = 0f;
					uisprite.color = color;
				}
			}
		}
	}

	// Token: 0x060011F2 RID: 4594 RVA: 0x00072884 File Offset: 0x00070A84
	private IEnumerator GlowAnimation()
	{
		for (;;)
		{
			foreach (TweenColor tween in this.tweenColorItems)
			{
				if (!tween.enabled)
				{
					tween.enabled = true;
				}
				tween.Play(true);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
			foreach (TweenColor tween2 in this.tweenColorItems)
			{
				tween2.Play(false);
				yield return new WaitForSeconds(this.TimeBetweenAnimation);
			}
		}
		yield break;
	}

	// Token: 0x060011F3 RID: 4595 RVA: 0x000728A0 File Offset: 0x00070AA0
	private void ToggleLoadingScreenGameObjs()
	{
		if (!Setup.Instance.FirstLoadingScreenDisplayed)
		{
			this._loadingBar.GetComponent<UIAnchor>().enabled = true;
			this._loadingBar.GetComponent<UIAnchor>().relativeOffset = new Vector2(-75f, 75f);
			this._loadingBar.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
			NGUITools.SetActive(this._loadingLabel.gameObject, false);
			NGUITools.SetActive(this._kabamLogo, true);
		}
		else
		{
			this._loadingBar.transform.localScale = Vector3.one;
			this._loadingBar.GetComponent<UIAnchor>().enabled = false;
			this._loadingBar.transform.localPosition = this._loadingBarMiddleLocation;
			NGUITools.SetActive(this._loadingLabel.gameObject, true);
			NGUITools.SetActive(this._kabamLogo, false);
		}
	}

	// Token: 0x060011F4 RID: 4596 RVA: 0x0007298C File Offset: 0x00070B8C
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x04001304 RID: 4868
	private float startTime;

	// Token: 0x04001305 RID: 4869
	private bool doClose;

	// Token: 0x04001306 RID: 4870
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x04001307 RID: 4871
	private UILabel _loadingLabel;

	// Token: 0x04001308 RID: 4872
	private UILabel _tipLabel;

	// Token: 0x04001309 RID: 4873
	private GameObject _loadingBar;

	// Token: 0x0400130A RID: 4874
	private GameObject _kabamLogo;

	// Token: 0x0400130B RID: 4875
	private GameObject _bg;

	// Token: 0x0400130C RID: 4876
	private GameObject _tipBG;

	// Token: 0x0400130D RID: 4877
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x0400130E RID: 4878
	public float TimeBetweenAnimation = 0.3f;
}
