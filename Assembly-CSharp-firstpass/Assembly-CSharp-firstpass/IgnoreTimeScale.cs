using System;
using UnityEngine;

// Token: 0x0200027C RID: 636
[AddComponentMenu("NGUI/Internal/Ignore TimeScale Behaviour")]
public class IgnoreTimeScale : MonoBehaviour
{
	// Token: 0x1700021F RID: 543
	// (get) Token: 0x0600100C RID: 4108 RVA: 0x0000F4CC File Offset: 0x0000D6CC
	public float realTimeDelta
	{
		get
		{
			return this.mTimeDelta;
		}
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x0000F4D4 File Offset: 0x0000D6D4
	protected virtual void OnEnable()
	{
		this.mTimeStarted = true;
		this.mTimeDelta = 0f;
		this.mTimeStart = Time.realtimeSinceStartup;
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0004A738 File Offset: 0x00048938
	protected float UpdateRealTimeDelta()
	{
		if (this.mTimeStarted)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup - this.mTimeStart;
			this.mActual += Mathf.Max(0f, num);
			this.mTimeDelta = 0.001f * Mathf.Round(this.mActual * 1000f);
			this.mActual -= this.mTimeDelta;
			if (this.mTimeDelta > 1f)
			{
				this.mTimeDelta = 1f;
			}
			this.mTimeStart = realtimeSinceStartup;
		}
		else
		{
			this.mTimeStarted = true;
			this.mTimeStart = Time.realtimeSinceStartup;
			this.mTimeDelta = 0f;
		}
		return this.mTimeDelta;
	}

	// Token: 0x04000B65 RID: 2917
	private float mTimeStart;

	// Token: 0x04000B66 RID: 2918
	private float mTimeDelta;

	// Token: 0x04000B67 RID: 2919
	private float mActual;

	// Token: 0x04000B68 RID: 2920
	private bool mTimeStarted;
}
