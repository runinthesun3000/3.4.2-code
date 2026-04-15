using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002BE RID: 702
public class LegalUI : MonoBehaviour
{
	// Token: 0x060011BC RID: 4540 RVA: 0x00070D8C File Offset: 0x0006EF8C
	private void Awake()
	{
		this._logoNbc = Util.GetObjectExactMatch(base.gameObject, "Texture_NBC");
		this._logoNbc.SetActive(false);
		this._logoKabam = Util.GetObjectExactMatch(base.gameObject, "Texture_Kabam");
		this._logoKabam.SetActive(false);
	}

	// Token: 0x060011BD RID: 4541 RVA: 0x00070DE0 File Offset: 0x0006EFE0
	private void Start()
	{
		if (Misc.IsRetina() && Misc.IsTablet())
		{
			UIRoot uiroot = NGUITools.FindInParents<UIRoot>(base.gameObject);
			float num = (float)uiroot.manualHeight / (float)Screen.height;
			this._logoNbc.transform.localScale = this._logoNbc.transform.localScale * num;
		}
	}

	// Token: 0x060011BE RID: 4542 RVA: 0x00070E44 File Offset: 0x0006F044
	private void Update()
	{
		if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began) || FastGamepad.ActivateButtonPressed())
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060011BF RID: 4543 RVA: 0x00070EA0 File Offset: 0x0006F0A0
	private void FadeInLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(true);
				this._logoKabam.GetComponent<TweenColor>().Play(true);
			}
		}
		else
		{
			this._logoNbc.SetActive(true);
			this._logoNbc.GetComponent<TweenColor>().Play(true);
		}
	}

	// Token: 0x060011C0 RID: 4544 RVA: 0x00070F08 File Offset: 0x0006F108
	private void FadeOutLogo(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.GetComponent<TweenColor>().Play(false);
			}
		}
		else
		{
			this._logoNbc.GetComponent<TweenColor>().Play(false);
		}
	}

	// Token: 0x060011C1 RID: 4545 RVA: 0x00070F58 File Offset: 0x0006F158
	private void FadeOutLogoImmediate(int index)
	{
		if (index != 0)
		{
			if (index == 1)
			{
				this._logoKabam.SetActive(false);
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
			}
		}
		else
		{
			this._logoNbc.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060011C2 RID: 4546 RVA: 0x00070FD0 File Offset: 0x0006F1D0
	private void OnFadeComplete(UITweener tweener)
	{
		if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 1f))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeInComplete", typeof(SequenceEvent_GameEvent));
		}
		else if (Mathf.Approximately(tweener.GetComponent<UITexture>().color.a, 0f))
		{
			tweener.gameObject.SetActive(false);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLogoFadeOutComplete", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x040012BC RID: 4796
	private int _currentLogoIndex = -1;

	// Token: 0x040012BD RID: 4797
	private GameObject _logoNbc;

	// Token: 0x040012BE RID: 4798
	private GameObject _logoKabam;
}
