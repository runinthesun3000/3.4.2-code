using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200028B RID: 651
public class DownloadingUI : MonoBehaviour
{
	// Token: 0x170002EC RID: 748
	// (get) Token: 0x0600105C RID: 4188 RVA: 0x0000C644 File Offset: 0x0000A844
	// (set) Token: 0x0600105D RID: 4189 RVA: 0x0000C64C File Offset: 0x0000A84C
	public bool DisableSetAlphaBackOnDisable { get; set; }

	// Token: 0x0600105E RID: 4190 RVA: 0x0000C655 File Offset: 0x0000A855
	private void Awake()
	{
		this.DisableSetAlphaBackOnDisable = false;
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x00068D98 File Offset: 0x00066F98
	private void Start()
	{
		this._loadingLabel = base.gameObject.GetComponentInChildren<UILabel>();
		this._loadingBar = Util.GetObjectExactMatch(base.gameObject, "LoadingAnimated");
		this._kabamLogo = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._bg = Util.GetObjectExactMatch(base.gameObject, "wheel_bg");
		this.startTime = global::UnityEngine.Time.time;
		this.doClose = false;
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x0000C65E File Offset: 0x0000A85E
	private void OnEnable()
	{
		base.StartCoroutine("GlowAnimation");
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x0000C66C File Offset: 0x0000A86C
	private void OnDisable()
	{
		base.StopCoroutine("GlowAnimation");
		if (!this.DisableSetAlphaBackOnDisable)
		{
			this.SetAlphaBack();
		}
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x00068E0C File Offset: 0x0006700C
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

	// Token: 0x06001063 RID: 4195 RVA: 0x00068E84 File Offset: 0x00067084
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

	// Token: 0x06001064 RID: 4196 RVA: 0x00068EA0 File Offset: 0x000670A0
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

	// Token: 0x06001065 RID: 4197 RVA: 0x00068F8C File Offset: 0x0006718C
	private void Update()
	{
		if (this.doClose && global::UnityEngine.Time.time - this.startTime > Tuning.Instance.MinLoadingScreenTime)
		{
			this.doClose = false;
			NGUITools.SetActive(base.gameObject, false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLoadScreenClosed", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x04001147 RID: 4423
	private float startTime;

	// Token: 0x04001148 RID: 4424
	private bool doClose;

	// Token: 0x04001149 RID: 4425
	public TweenColor[] tweenColorItems = new TweenColor[8];

	// Token: 0x0400114A RID: 4426
	private UILabel _loadingLabel;

	// Token: 0x0400114B RID: 4427
	private GameObject _loadingBar;

	// Token: 0x0400114C RID: 4428
	private GameObject _kabamLogo;

	// Token: 0x0400114D RID: 4429
	private GameObject _bg;

	// Token: 0x0400114E RID: 4430
	private Vector3 _loadingBarMiddleLocation = new Vector3(0f, 0f, -1f);

	// Token: 0x0400114F RID: 4431
	public float TimeBetweenAnimation = 0.3f;
}
