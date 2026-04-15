using System;
using EB;
using UnityEngine;

// Token: 0x020003AF RID: 943
public class LerpAlphaAnimation : MonoBehaviour
{
	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06001907 RID: 6407 RVA: 0x00010B2F File Offset: 0x0000ED2F
	// (remove) Token: 0x06001908 RID: 6408 RVA: 0x00010B48 File Offset: 0x0000ED48
	public event global::EB.Action animationComplete;

	// Token: 0x14000010 RID: 16
	// (add) Token: 0x06001909 RID: 6409 RVA: 0x00010B61 File Offset: 0x0000ED61
	// (remove) Token: 0x0600190A RID: 6410 RVA: 0x00010B7A File Offset: 0x0000ED7A
	public event global::EB.Action animationStart;

	// Token: 0x0600190B RID: 6411 RVA: 0x00010B93 File Offset: 0x0000ED93
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAlphaAnimation.State.WaitingToMove;
	}

	// Token: 0x0600190C RID: 6412 RVA: 0x00010BA7 File Offset: 0x0000EDA7
	public void StopAnimation()
	{
		this.state = LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x0600190D RID: 6413 RVA: 0x00010BB0 File Offset: 0x0000EDB0
	public bool IsAnimating()
	{
		return this.state != LerpAlphaAnimation.State.Stopped;
	}

	// Token: 0x0600190E RID: 6414 RVA: 0x00010BBE File Offset: 0x0000EDBE
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x0600190F RID: 6415 RVA: 0x00010BCD File Offset: 0x0000EDCD
	private void Awake()
	{
		this.widget = Util.FindComponent<UIWidget>(base.gameObject);
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x000A95D4 File Offset: 0x000A77D4
	public void Update()
	{
		switch (this.state)
		{
		case LerpAlphaAnimation.State.Stopped:
			return;
		case LerpAlphaAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAlphaAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAlphaAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAlphaAnimation.State.Stopped;
				this.progress = 0f;
				float num = this.endPoint;
				this.widget.alpha = num;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				float num = Mathf.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				this.widget.alpha = num;
			}
			break;
		}
	}

	// Token: 0x04001B5E RID: 7006
	public float timeToBeginAnimation;

	// Token: 0x04001B5F RID: 7007
	public float animationDuration;

	// Token: 0x04001B60 RID: 7008
	public float startPoint;

	// Token: 0x04001B61 RID: 7009
	public float endPoint;

	// Token: 0x04001B62 RID: 7010
	private float progress;

	// Token: 0x04001B63 RID: 7011
	private LerpAlphaAnimation.State state;

	// Token: 0x04001B64 RID: 7012
	private UIWidget widget;

	// Token: 0x020003B0 RID: 944
	public enum State
	{
		// Token: 0x04001B68 RID: 7016
		Stopped,
		// Token: 0x04001B69 RID: 7017
		WaitingToMove,
		// Token: 0x04001B6A RID: 7018
		Moving
	}
}
