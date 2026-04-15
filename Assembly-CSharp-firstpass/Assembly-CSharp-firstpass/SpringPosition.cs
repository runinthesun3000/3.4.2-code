using System;
using UnityEngine;

// Token: 0x02000298 RID: 664
[AddComponentMenu("NGUI/Tween/Spring Position")]
public class SpringPosition : IgnoreTimeScale
{
	// Token: 0x06001103 RID: 4355 RVA: 0x00010006 File Offset: 0x0000E206
	private void Start()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06001104 RID: 4356 RVA: 0x0004E200 File Offset: 0x0004C400
	private void Update()
	{
		float num = ((!this.ignoreTimeScale) ? Time.deltaTime : base.UpdateRealTimeDelta());
		if (this.worldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.001f;
			}
			this.mTrans.position = NGUIMath.SpringLerp(this.mTrans.position, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.position).magnitude)
			{
				this.mTrans.position = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
		else
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.001f;
			}
			this.mTrans.localPosition = NGUIMath.SpringLerp(this.mTrans.localPosition, this.target, this.strength, num);
			if (this.mThreshold >= (this.target - this.mTrans.localPosition).magnitude)
			{
				this.mTrans.localPosition = this.target;
				if (this.onFinished != null)
				{
					this.onFinished(this);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.callWhenFinished))
				{
					this.eventReceiver.SendMessage(this.callWhenFinished, this, SendMessageOptions.DontRequireReceiver);
				}
				base.enabled = false;
			}
		}
	}

	// Token: 0x06001105 RID: 4357 RVA: 0x0004E418 File Offset: 0x0004C618
	public static SpringPosition Begin(GameObject go, Vector3 pos, float strength)
	{
		SpringPosition springPosition = go.GetComponent<SpringPosition>();
		if (springPosition == null)
		{
			springPosition = go.AddComponent<SpringPosition>();
		}
		springPosition.target = pos;
		springPosition.strength = strength;
		springPosition.onFinished = null;
		if (!springPosition.enabled)
		{
			springPosition.mThreshold = 0f;
			springPosition.enabled = true;
		}
		return springPosition;
	}

	// Token: 0x04000BE0 RID: 3040
	public Vector3 target = Vector3.zero;

	// Token: 0x04000BE1 RID: 3041
	public float strength = 10f;

	// Token: 0x04000BE2 RID: 3042
	public bool worldSpace;

	// Token: 0x04000BE3 RID: 3043
	public bool ignoreTimeScale;

	// Token: 0x04000BE4 RID: 3044
	public GameObject eventReceiver;

	// Token: 0x04000BE5 RID: 3045
	public string callWhenFinished;

	// Token: 0x04000BE6 RID: 3046
	public SpringPosition.OnFinished onFinished;

	// Token: 0x04000BE7 RID: 3047
	private Transform mTrans;

	// Token: 0x04000BE8 RID: 3048
	private float mThreshold;

	// Token: 0x02000299 RID: 665
	// (Invoke) Token: 0x06001107 RID: 4359
	public delegate void OnFinished(SpringPosition spring);
}
