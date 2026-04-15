using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class AudioLerper
{
	// Token: 0x060001ED RID: 493 RVA: 0x0001A494 File Offset: 0x00018694
	public void Lerp(float TargetValue, float Duration)
	{
		if (!this.GetIsLerping() && Utilities.AreFloatsEqual(this.m_Value, TargetValue))
		{
			return;
		}
		Duration = Mathf.Max(Duration, 0f);
		this.m_TargetValue = TargetValue;
		if (Utilities.AreFloatsEqual(0f, Duration))
		{
			this.m_Value = TargetValue;
		}
		else
		{
			this.m_Slope = (TargetValue - this.m_Value) / Duration;
		}
	}

	// Token: 0x060001EE RID: 494 RVA: 0x0001A500 File Offset: 0x00018700
	public void Update(float TimeDelta)
	{
		if (this.GetIsLerping())
		{
			this.m_Value += this.m_Slope * TimeDelta;
			if (this.m_Slope > 0f)
			{
				this.m_Value = Mathf.Min(this.m_Value, this.m_TargetValue);
			}
			else
			{
				this.m_Value = Mathf.Max(this.m_Value, this.m_TargetValue);
			}
		}
	}

	// Token: 0x060001EF RID: 495 RVA: 0x000064B4 File Offset: 0x000046B4
	public bool GetIsLerping()
	{
		return !Utilities.AreFloatsEqual(this.m_Value, this.m_TargetValue);
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x000064CF File Offset: 0x000046CF
	public float GetValue()
	{
		return this.m_Value;
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x000064D7 File Offset: 0x000046D7
	public float GetTargetValue()
	{
		return this.m_TargetValue;
	}

	// Token: 0x04000197 RID: 407
	private float m_Value;

	// Token: 0x04000198 RID: 408
	private float m_TargetValue;

	// Token: 0x04000199 RID: 409
	private float m_Slope;
}
