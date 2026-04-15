using System;
using EB;
using UnityEngine;

// Token: 0x020003B5 RID: 949
public class LerpScaleAnimation : MonoBehaviour
{
	// Token: 0x14000015 RID: 21
	// (add) Token: 0x0600192A RID: 6442 RVA: 0x00010D36 File Offset: 0x0000EF36
	// (remove) Token: 0x0600192B RID: 6443 RVA: 0x00010D4F File Offset: 0x0000EF4F
	public event global::EB.Action animationComplete;

	// Token: 0x14000016 RID: 22
	// (add) Token: 0x0600192C RID: 6444 RVA: 0x00010D68 File Offset: 0x0000EF68
	// (remove) Token: 0x0600192D RID: 6445 RVA: 0x00010D81 File Offset: 0x0000EF81
	public event global::EB.Action animationStart;

	// Token: 0x0600192E RID: 6446 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Awake()
	{
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x00010D9A File Offset: 0x0000EF9A
	public void BeginAnimation()
	{
		this.progress = 0f;
		this.state = LerpScaleAnimation.State.WaitingToMove;
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000A9954 File Offset: 0x000A7B54
	public void Update()
	{
		switch (this.state)
		{
		case LerpScaleAnimation.State.Stopped:
			return;
		case LerpScaleAnimation.State.WaitingToMove:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.timeToBeginAnimation || this.disabledForPerformance)
			{
				if (this.animationStart != null)
				{
					this.animationStart();
				}
				this.state = LerpScaleAnimation.State.Moving;
				this.progress = 0f;
			}
			break;
		case LerpScaleAnimation.State.Moving:
			this.progress += global::UnityEngine.Time.deltaTime;
			if (this.progress >= this.animationDuration || this.disabledForPerformance)
			{
				this.state = LerpScaleAnimation.State.Stopped;
				this.progress = 0f;
				Vector3 vector = this.endPoint;
				base.transform.localScale = vector;
				if (this.animationComplete != null)
				{
					this.animationComplete();
				}
			}
			else
			{
				Vector3 vector = Vector3.Lerp(this.startPoint, this.endPoint, this.progress / this.animationDuration);
				base.transform.localScale = vector;
			}
			break;
		}
	}

	// Token: 0x04001B83 RID: 7043
	public bool turnOffForLowQualityDevices;

	// Token: 0x04001B84 RID: 7044
	public float timeToBeginAnimation;

	// Token: 0x04001B85 RID: 7045
	public float animationDuration;

	// Token: 0x04001B86 RID: 7046
	public Vector3 startPoint;

	// Token: 0x04001B87 RID: 7047
	public Vector3 endPoint;

	// Token: 0x04001B88 RID: 7048
	private float progress;

	// Token: 0x04001B89 RID: 7049
	private LerpScaleAnimation.State state;

	// Token: 0x04001B8A RID: 7050
	private bool disabledForPerformance;

	// Token: 0x020003B6 RID: 950
	public enum State
	{
		// Token: 0x04001B8E RID: 7054
		Stopped,
		// Token: 0x04001B8F RID: 7055
		WaitingToMove,
		// Token: 0x04001B90 RID: 7056
		Moving
	}
}
