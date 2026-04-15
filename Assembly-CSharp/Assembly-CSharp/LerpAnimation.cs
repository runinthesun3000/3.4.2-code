using System;
using EB;
using UnityEngine;

// Token: 0x020003B1 RID: 945
public class LerpAnimation : MonoBehaviour
{
	// Token: 0x14000011 RID: 17
	// (add) Token: 0x06001912 RID: 6418 RVA: 0x00010BE0 File Offset: 0x0000EDE0
	// (remove) Token: 0x06001913 RID: 6419 RVA: 0x00010BF9 File Offset: 0x0000EDF9
	public event global::EB.Action animationComplete;

	// Token: 0x14000012 RID: 18
	// (add) Token: 0x06001914 RID: 6420 RVA: 0x00010C12 File Offset: 0x0000EE12
	// (remove) Token: 0x06001915 RID: 6421 RVA: 0x00010C2B File Offset: 0x0000EE2B
	public event global::EB.Action animationStart;

	// Token: 0x06001916 RID: 6422 RVA: 0x00010C44 File Offset: 0x0000EE44
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpAnimation.State.WaitingToMove;
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x00010C58 File Offset: 0x0000EE58
	public void StopAnimation()
	{
		this.state = LerpAnimation.State.Stopped;
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x00010C61 File Offset: 0x0000EE61
	public bool IsAnimating()
	{
		return this.state != LerpAnimation.State.Stopped;
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x00010C6F File Offset: 0x0000EE6F
	public float GetAnimationProgress()
	{
		return this.progress / this.animationDuration;
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000A96E4 File Offset: 0x000A78E4
	public void Update()
	{
		switch (this.state)
		{
		case LerpAnimation.State.Stopped:
			return;
		case LerpAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration)
			{
				this.state = LerpAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localPosition = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localPosition = vector;
			}
			break;
		}
	}

	// Token: 0x04001B6B RID: 7019
	public float timeToBeginAnimation;

	// Token: 0x04001B6C RID: 7020
	public float animationDuration;

	// Token: 0x04001B6D RID: 7021
	public Vector3 startPoint;

	// Token: 0x04001B6E RID: 7022
	public Vector3 endPoint;

	// Token: 0x04001B6F RID: 7023
	private float progress;

	// Token: 0x04001B70 RID: 7024
	private LerpAnimation.State state;

	// Token: 0x020003B2 RID: 946
	public enum State
	{
		// Token: 0x04001B74 RID: 7028
		Stopped,
		// Token: 0x04001B75 RID: 7029
		WaitingToMove,
		// Token: 0x04001B76 RID: 7030
		Moving
	}
}
