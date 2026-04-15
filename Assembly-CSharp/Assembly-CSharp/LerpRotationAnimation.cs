using System;
using EB;
using UnityEngine;

// Token: 0x020003B3 RID: 947
public class LerpRotationAnimation : MonoBehaviour
{
	// Token: 0x14000013 RID: 19
	// (add) Token: 0x0600191C RID: 6428 RVA: 0x00010C7E File Offset: 0x0000EE7E
	// (remove) Token: 0x0600191D RID: 6429 RVA: 0x00010C97 File Offset: 0x0000EE97
	public event global::EB.Action animationComplete;

	// Token: 0x14000014 RID: 20
	// (add) Token: 0x0600191E RID: 6430 RVA: 0x00010CB0 File Offset: 0x0000EEB0
	// (remove) Token: 0x0600191F RID: 6431 RVA: 0x00010CC9 File Offset: 0x0000EEC9
	public event global::EB.Action animationStart;

	// Token: 0x170003E8 RID: 1000
	// (get) Token: 0x06001921 RID: 6433 RVA: 0x00010CE2 File Offset: 0x0000EEE2
	// (set) Token: 0x06001920 RID: 6432 RVA: 0x000A97F4 File Offset: 0x000A79F4
	public Vector3 startPoint
	{
		get
		{
			return this.startPointQuat.eulerAngles;
		}
		set
		{
			this.startPointQuat = default(Quaternion);
			this.startPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x06001923 RID: 6435 RVA: 0x00010CEF File Offset: 0x0000EEEF
	// (set) Token: 0x06001922 RID: 6434 RVA: 0x000A981C File Offset: 0x000A7A1C
	public Vector3 endPoint
	{
		get
		{
			return this.endPointQuat.eulerAngles;
		}
		set
		{
			this.endPointQuat = default(Quaternion);
			this.endPointQuat.eulerAngles = value;
		}
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x00010CFC File Offset: 0x0000EEFC
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpRotationAnimation.State.WaitingToMove;
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x00010D10 File Offset: 0x0000EF10
	public void StopAnimation()
	{
		this.state = LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x00010D19 File Offset: 0x0000EF19
	public bool IsAnimating()
	{
		return this.state != LerpRotationAnimation.State.Stopped;
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x00010D27 File Offset: 0x0000EF27
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x000A9844 File Offset: 0x000A7A44
	public void Update()
	{
		switch (this.state)
		{
		case LerpRotationAnimation.State.Stopped:
			return;
		case LerpRotationAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpRotationAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpRotationAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpRotationAnimation.State.Stopped;
				this.progress = 0f;
				Quaternion quaternion = this.endPointQuat;
				base.transform.localRotation = quaternion;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Quaternion quaternion = Quaternion.Lerp(this.startPointQuat, this.endPointQuat, this.progress / this.animationDuration);
				base.transform.localRotation = quaternion;
			}
			break;
		}
	}

	// Token: 0x04001B77 RID: 7031
	public float timeToBeginAnimation;

	// Token: 0x04001B78 RID: 7032
	public float animationDuration;

	// Token: 0x04001B79 RID: 7033
	private Quaternion startPointQuat;

	// Token: 0x04001B7A RID: 7034
	private Quaternion endPointQuat;

	// Token: 0x04001B7B RID: 7035
	private float progress;

	// Token: 0x04001B7C RID: 7036
	private LerpRotationAnimation.State state;

	// Token: 0x020003B4 RID: 948
	public enum State
	{
		// Token: 0x04001B80 RID: 7040
		Stopped,
		// Token: 0x04001B81 RID: 7041
		WaitingToMove,
		// Token: 0x04001B82 RID: 7042
		Moving
	}
}
