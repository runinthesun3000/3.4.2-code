using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003BE RID: 958
public class NOSButton : MonoBehaviour
{
	// Token: 0x06001953 RID: 6483 RVA: 0x000AA2C8 File Offset: 0x000A84C8
	private void Awake()
	{
		NGUITools.SetActive(this.NOSSprite.gameObject, false);
		NGUITools.SetActive(this.DoubleNOSSprite.gameObject, false);
		NGUITools.SetActive(this.SuperNOSSprite.gameObject, false);
		if (this.NOSFillBar != null)
		{
			NGUITools.SetActive(this.NOSFillBar, false);
		}
		if (this.SuperNOSFillBar != null)
		{
			NGUITools.SetActive(this.SuperNOSFillBar, false);
		}
		if (this.SuperFlames != null)
		{
			foreach (GameObject gameObject in this.SuperFlames)
			{
				gameObject.renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0f));
			}
		}
		if (this.SuperNOSFillBar != null && this.NOSFillBar != null)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				this._currentFillBar = this.SuperNOSFillBar;
			}
			else
			{
				this._currentFillBar = this.NOSFillBar;
			}
			NGUITools.SetActive(this._currentFillBar, true);
		}
		this.ShowProperNOSIcon();
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x000AA42C File Offset: 0x000A862C
	private void ShowProperNOSIcon()
	{
		if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS() && !this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.SuperNOSSprite.gameObject, true);
		}
		else if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() && !RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
		{
			NGUITools.SetActive(this.DoubleNOSSprite.gameObject, true);
		}
		else if (!this.IsDoubleNOS)
		{
			NGUITools.SetActive(this.NOSSprite.gameObject, true);
		}
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x000AA4D8 File Offset: 0x000A86D8
	public void ToggleNOSButton(bool enabled)
	{
		if (enabled)
		{
			if (RaceManager.Instance.LocalPlayerCarEngine.CarNOS.HasNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				if (this.IsDoubleNOS && (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseDoubleNOS() || RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS()))
				{
					return;
				}
				NGUITools.SetActive(base.gameObject, true);
			}
		}
		else
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x00010F61 File Offset: 0x0000F161
	public void ShowSuperFlames()
	{
		if (this.SuperFlames != null)
		{
			base.StartCoroutine("RunFlameAnimation");
		}
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x000AA578 File Offset: 0x000A8778
	public void SetFillBarAmount(float amount)
	{
		if (this._currentFillBar != null)
		{
			UIFilledSprite component = this._currentFillBar.GetComponent<UIFilledSprite>();
			if (!RaceManager.Instance.LocalPlayerCarEngine.CarNOS.CanUseSuperNOS())
			{
				component.fillAmount = 0.88f * (1f - amount);
			}
			else
			{
				component.fillAmount = 0.9f * (1f - amount);
			}
		}
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x000AA5E8 File Offset: 0x000A87E8
	private IEnumerator RunFlameAnimation()
	{
		foreach (GameObject go in this.SuperFlames)
		{
			FadeRenderer.Do(go, new Color(1f, 1f, 1f, 0f), new Color(1f, 1f, 1f, 0.5f), 0.5f, 0.1f);
		}
		float flameSeconds = RaceManager.Instance.LocalPlayerCarEngine.CarNOS.GetTotalDuration();
		yield return new WaitForSeconds(flameSeconds);
		foreach (GameObject go2 in this.SuperFlames)
		{
			FadeRenderer.Do(go2, new Color(1f, 1f, 1f, 0.5f), new Color(1f, 1f, 1f, 0f), 0.5f, 0.1f);
		}
		yield break;
	}

	// Token: 0x04001BBF RID: 7103
	public UISprite NOSSprite;

	// Token: 0x04001BC0 RID: 7104
	public UISprite DoubleNOSSprite;

	// Token: 0x04001BC1 RID: 7105
	public UISprite SuperNOSSprite;

	// Token: 0x04001BC2 RID: 7106
	public List<GameObject> SuperFlames = new List<GameObject>();

	// Token: 0x04001BC3 RID: 7107
	public GameObject NOSFillBar;

	// Token: 0x04001BC4 RID: 7108
	public GameObject SuperNOSFillBar;

	// Token: 0x04001BC5 RID: 7109
	public bool IsDoubleNOS;

	// Token: 0x04001BC6 RID: 7110
	private GameObject _currentFillBar;
}
