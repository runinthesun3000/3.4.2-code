using System;
using UnityEngine;

// Token: 0x02000047 RID: 71
public static class Utilities
{
	// Token: 0x0600026E RID: 622 RVA: 0x00006A95 File Offset: 0x00004C95
	public static float VolumeScalarToDecibels(float VolumeScalar)
	{
		return 20f * Mathf.Log10(Mathf.Clamp(VolumeScalar, 0.0001f, 1f));
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00006AB2 File Offset: 0x00004CB2
	public static float VolumeDecibelsToScalar(float VolumeDecibels)
	{
		return Mathf.Pow(10f, Mathf.Clamp(VolumeDecibels, -80f, 0f) / 20f);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00006AD4 File Offset: 0x00004CD4
	public static float PitchScalarToSemitones(float PitchScalar)
	{
		return 12f * (Mathf.Log10(Mathf.Clamp(PitchScalar, 0.0625f, 16f)) / 0.30103f);
	}

	// Token: 0x06000271 RID: 625 RVA: 0x00006AF7 File Offset: 0x00004CF7
	public static float PitchSemitonesToScalar(float PitchSemitones)
	{
		return Mathf.Pow(2f, Mathf.Clamp(PitchSemitones, -48f, 48f) / 12f);
	}

	// Token: 0x06000272 RID: 626 RVA: 0x00006B19 File Offset: 0x00004D19
	public static bool AreFloatsEqual(float A, float B)
	{
		return Mathf.Abs(A - B) <= float.Epsilon;
	}
}
