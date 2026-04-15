using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000355 RID: 853
public class SocialUI : MonoBehaviour
{
	// Token: 0x0600167D RID: 5757 RVA: 0x0009903C File Offset: 0x0009723C
	private void Start()
	{
		this._sliderGameObj = Util.GetObjectExactMatch(base.gameObject, "Content");
		base.gameObject.GetComponent<UIAnchor>().uiCamera = base.transform.root.GetComponentInChildren<Camera>();
		this._sliderGameObj.transform.localPosition = new Vector3(-87f, 0f, 0f);
		UIEventListener uieventListener = UIEventListener.Get(this._button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnTabClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this._button.gameObject);
		uieventListener2.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener2.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
		UIEventListener uieventListener3 = UIEventListener.Get(this._button.gameObject);
		uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.OnPress));
		this.cameraRotation = (CameraRotation)global::UnityEngine.Object.FindObjectOfType(typeof(CameraRotation));
		this._button.isEnabled = true;
	}

	// Token: 0x0600167E RID: 5758 RVA: 0x0000F853 File Offset: 0x0000DA53
	private void Update()
	{
		if (this._totalTimeSinceOpened > this._autoCloseTime)
		{
			if (this._sliderOpen)
			{
				this.ToggleSlider();
			}
		}
		else
		{
			this._totalTimeSinceOpened += global::UnityEngine.Time.deltaTime;
		}
	}

	// Token: 0x0600167F RID: 5759 RVA: 0x0009915C File Offset: 0x0009735C
	private void OnDrag(GameObject caller, Vector2 dir)
	{
		this.cameraRotation.DisableInput();
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this.ToggleSlider();
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
		}
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001680 RID: 5760 RVA: 0x000991B0 File Offset: 0x000973B0
	private IEnumerator EnableSwipe()
	{
		yield return new WaitForSeconds(0.3f);
		this._hasMoved = false;
		yield break;
	}

	// Token: 0x06001681 RID: 5761 RVA: 0x0000F88E File Offset: 0x0000DA8E
	private void OnTabClicked(GameObject caller)
	{
		if (!this._hasMoved && this._hasStoppedDragging)
		{
			this._hasMoved = true;
			base.StartCoroutine(this.EnableSwipe());
			this.ToggleSlider();
			this._totalTimeSinceOpened = 0f;
		}
	}

	// Token: 0x06001682 RID: 5762 RVA: 0x0000F8CB File Offset: 0x0000DACB
	private void OnPress(GameObject caller, bool isPressed)
	{
		if (!isPressed)
		{
			this.cameraRotation.EnableInput();
			this._hasStoppedDragging = true;
		}
	}

	// Token: 0x06001683 RID: 5763 RVA: 0x000991CC File Offset: 0x000973CC
	private void ToggleSlider()
	{
		if (this._sliderOpen)
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(-87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.2f, 0f, null, null);
		}
		else
		{
			AnimatePosition.Do(this._sliderGameObj, EZAnimation.ANIM_MODE.By, new Vector3(87f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.1f, 0f, null, null);
		}
		this._hasStoppedDragging = false;
		this._sliderOpen = !this._sliderOpen;
	}

	// Token: 0x06001684 RID: 5764 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
	private void OnFriendsClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001685 RID: 5765 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
	private void OnLeaderboardClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001686 RID: 5766 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
	private void OnMessagesClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001687 RID: 5767 RVA: 0x0000F8E5 File Offset: 0x0000DAE5
	private void OnTournamentClicked()
	{
		this.ShowComingSoon();
		this._totalTimeSinceOpened = 0f;
	}

	// Token: 0x06001688 RID: 5768 RVA: 0x00099274 File Offset: 0x00097474
	private void ShowComingSoon()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
		}
		ScreenManager.Instance.ShowComingSoon(true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
		{
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableInput");
			}
		});
	}

	// Token: 0x04001853 RID: 6227
	public float _autoCloseTime = 5f;

	// Token: 0x04001854 RID: 6228
	private GameObject _sliderGameObj;

	// Token: 0x04001855 RID: 6229
	private bool _sliderOpen;

	// Token: 0x04001856 RID: 6230
	private string _currentSocialTabScreen = string.Empty;

	// Token: 0x04001857 RID: 6231
	private float _totalTimeSinceOpened;

	// Token: 0x04001858 RID: 6232
	public UIButton _button;

	// Token: 0x04001859 RID: 6233
	private bool _hasMoved;

	// Token: 0x0400185A RID: 6234
	private bool _hasStoppedDragging = true;

	// Token: 0x0400185B RID: 6235
	private CameraRotation cameraRotation;
}
