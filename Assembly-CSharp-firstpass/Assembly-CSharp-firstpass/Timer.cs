using System;
using UnityEngine;

// Token: 0x02000046 RID: 70
public class Timer
{
	// Token: 0x06000260 RID: 608 RVA: 0x00006962 File Offset: 0x00004B62
	public Timer(float Length, bool BeginElapsed)
	{
		this.m_Length = Mathf.Max(Length, 0f);
		if (BeginElapsed)
		{
			this.Elapse();
		}
		else
		{
			this.Reset();
		}
	}

	// Token: 0x06000261 RID: 609 RVA: 0x00006992 File Offset: 0x00004B92
	public float GetLength()
	{
		return this.m_Length;
	}

	// Token: 0x06000262 RID: 610 RVA: 0x0000699A File Offset: 0x00004B9A
	public void SetLength(float Length)
	{
		this.m_Length = Mathf.Max(Length, 0f);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x000069AD File Offset: 0x00004BAD
	public float GetRemaining()
	{
		return this.m_Remaining;
	}

	// Token: 0x06000264 RID: 612 RVA: 0x000069B5 File Offset: 0x00004BB5
	public float GetRemainingRatio()
	{
		if (Utilities.AreFloatsEqual(0f, this.m_Length))
		{
			return float.PositiveInfinity;
		}
		return this.GetRemaining() / this.GetLength();
	}

	// Token: 0x06000265 RID: 613 RVA: 0x000069DF File Offset: 0x00004BDF
	public float GetElapsed()
	{
		return this.m_Length - this.m_Remaining;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x000069EE File Offset: 0x00004BEE
	public float GetElapsedRatio()
	{
		if (Utilities.AreFloatsEqual(0f, this.m_Length))
		{
			return float.PositiveInfinity;
		}
		return this.GetElapsed() / this.GetLength();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00006A18 File Offset: 0x00004C18
	public void SetRemaining(float Remaining)
	{
		this.m_Remaining = Mathf.Max(Remaining, 0f);
	}

	// Token: 0x06000268 RID: 616 RVA: 0x00006A2B File Offset: 0x00004C2B
	public bool GetIsElapsed()
	{
		return this.m_Remaining <= 0f;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x00006A3D File Offset: 0x00004C3D
	public bool GetIsRunning()
	{
		return !this.GetIsElapsed();
	}

	// Token: 0x0600026A RID: 618 RVA: 0x00006A48 File Offset: 0x00004C48
	public void Reset()
	{
		this.m_Remaining = this.m_Length;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00006A56 File Offset: 0x00004C56
	public void Elapse()
	{
		this.m_Remaining = 0f;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00006A63 File Offset: 0x00004C63
	public void Update(float Delta)
	{
		if (!this.GetIsElapsed())
		{
			this.m_Remaining = Mathf.Max(this.m_Remaining - Delta, 0f);
		}
	}

	// Token: 0x0600026D RID: 621 RVA: 0x00006A88 File Offset: 0x00004C88
	public void Update()
	{
		this.Update(Time.deltaTime);
	}

	// Token: 0x040001C2 RID: 450
	private float m_Length;

	// Token: 0x040001C3 RID: 451
	private float m_Remaining;
}
