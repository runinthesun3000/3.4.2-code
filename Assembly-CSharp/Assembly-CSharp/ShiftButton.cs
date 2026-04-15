using System;
using System.Collections;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200019B RID: 411
public class ShiftButton : MonoBehaviour
{
	// Token: 0x06000955 RID: 2389 RVA: 0x00008972 File Offset: 0x00006B72
	private void OnDrag(Vector2 delta)
	{
		if (!this.isAnimating && this._canShift)
		{
			this._totalDelta += delta.y;
		}
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0000899E File Offset: 0x00006B9E
	private void OnPress(bool pressed)
	{
		if (!pressed)
		{
			this._canShift = true;
		}
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0004709C File Offset: 0x0004529C
	private void Update()
	{
		if (this.ViewTarget != null)
		{
			if (this._totalDelta != 0f && !this.isAnimating)
			{
				float num = Mathf.Clamp(this._totalDelta, -1f * Mathf.Abs(this.maxDeflection), Mathf.Abs(this.maxDeflection));
				this.ViewTarget.transform.localPosition = new Vector3(0f, 1.5f * num, 0f);
			}
			if (this._totalDelta > this.shiftThreshold || FastGamepad.Instance.ShiftUpPressed())
			{
				EB.Sequence.Component.Activate(base.gameObject, "OnShiftUpTouched", typeof(SequenceEvent_GameEvent));
				this.ControllerTarget.SendMessage("OnShiftUpTouched");
				base.StartCoroutine(this.animate());
				this._totalDelta = 0f;
				this._canShift = false;
			}
			else if (this._totalDelta < -1f * this.shiftThreshold || FastGamepad.Instance.ShiftDownPressed())
			{
				this.ControllerTarget.SendMessage("OnShiftDownTouched");
				base.StartCoroutine(this.animate());
				this._totalDelta = 0f;
				this._canShift = false;
			}
		}
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x000471E8 File Offset: 0x000453E8
	private IEnumerator animate()
	{
		this.isAnimating = true;
		AnimatePosition.Do(this.ViewTarget, EZAnimation.ANIM_MODE.FromTo, this.ViewTarget.transform.localPosition, Vector3.zero, new EZAnimation.Interpolator(EZAnimation.linear), this.releaseDuration, this.releaseDelay, null, null);
		yield return new WaitForSeconds(this.releaseDuration);
		this.isAnimating = false;
		yield break;
	}

	// Token: 0x04000A1E RID: 2590
	public GameObject ControllerTarget;

	// Token: 0x04000A1F RID: 2591
	public GameObject ViewTarget;

	// Token: 0x04000A20 RID: 2592
	public GameObject ShiftIcon;

	// Token: 0x04000A21 RID: 2593
	public float shiftThreshold = 25f;

	// Token: 0x04000A22 RID: 2594
	public float releaseDuration = 0.25f;

	// Token: 0x04000A23 RID: 2595
	public float releaseDelay;

	// Token: 0x04000A24 RID: 2596
	public float maxDeflection = 25f;

	// Token: 0x04000A25 RID: 2597
	private bool _isPressed;

	// Token: 0x04000A26 RID: 2598
	private float _totalDelta;

	// Token: 0x04000A27 RID: 2599
	private bool _canShift = true;

	// Token: 0x04000A28 RID: 2600
	private bool isAnimating;
}
