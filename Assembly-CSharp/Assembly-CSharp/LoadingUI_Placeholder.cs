using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002C6 RID: 710
public class LoadingUI_Placeholder : MonoBehaviour
{
	// Token: 0x060011FC RID: 4604 RVA: 0x00072B48 File Offset: 0x00070D48
	private void Start()
	{
		base.transform.localScale = Vector3.one;
		this._startOrigPos = this._startTip.transform.localPosition;
		this._shiftOrigPos = this._shiftTip.transform.localPosition;
		this._driftOrigPos = this._driftTip.transform.localPosition;
		this._startTip.transform.localPosition = this._startOrigPos + new Vector3(-600f, 0f, 0f);
		this._shiftTip.transform.localPosition = this._shiftOrigPos + new Vector3(-600f, 0f, 0f);
		this._driftTip.transform.localPosition = this._driftOrigPos + new Vector3(-600f, 0f, 0f);
		if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.DRAG)
		{
			NGUITools.SetActive(this._driftTip, false);
		}
		this.ShowTips();
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x0000D4DD File Offset: 0x0000B6DD
	private void Update()
	{
		if (RaceManager.Instance.LocalPlayerController.TotalRaceTime > 0f && !this._destroying)
		{
			this._destroying = true;
			this.HideTips();
		}
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x00072C60 File Offset: 0x00070E60
	private void ShowTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.To, this._startOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.To, this._shiftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 0.5f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.To, this._driftOrigPos, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0f, 1f, null, null);
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x00072CF0 File Offset: 0x00070EF0
	private void HideTips()
	{
		AnimatePosition.Do(this._startTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._shiftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		AnimatePosition.Do(this._driftTip, EZAnimation.ANIM_MODE.By, new Vector3(-600f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
		base.StartCoroutine("WaitToDestroy");
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x00072DB4 File Offset: 0x00070FB4
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(0.5f);
		ScreenManager.Instance.ClearPersistentScreens();
		yield break;
	}

	// Token: 0x04001318 RID: 4888
	public GameObject _startTip;

	// Token: 0x04001319 RID: 4889
	public GameObject _shiftTip;

	// Token: 0x0400131A RID: 4890
	public GameObject _driftTip;

	// Token: 0x0400131B RID: 4891
	private bool _destroying;

	// Token: 0x0400131C RID: 4892
	private Vector3 _startOrigPos;

	// Token: 0x0400131D RID: 4893
	private Vector3 _shiftOrigPos;

	// Token: 0x0400131E RID: 4894
	private Vector3 _driftOrigPos;
}
