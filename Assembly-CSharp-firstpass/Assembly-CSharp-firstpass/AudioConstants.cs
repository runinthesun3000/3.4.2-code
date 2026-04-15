using System;
using UnityEngine;

// Token: 0x0200002E RID: 46
public static class AudioConstants
{
	// Token: 0x0400013A RID: 314
	public const float s_VolumeScalarMin = 0.0001f;

	// Token: 0x0400013B RID: 315
	public const float s_VolumeScalarMax = 1f;

	// Token: 0x0400013C RID: 316
	public const float s_VolumeScalarDefault = 1f;

	// Token: 0x0400013D RID: 317
	public const float s_VolumeDecibelsMin = -80f;

	// Token: 0x0400013E RID: 318
	public const float s_VolumeDecibelsMax = 0f;

	// Token: 0x0400013F RID: 319
	public const float s_VolumeDecibelsDefault = 0f;

	// Token: 0x04000140 RID: 320
	public const float s_PitchScalarMin = 0.0625f;

	// Token: 0x04000141 RID: 321
	public const float s_PitchScalarMax = 16f;

	// Token: 0x04000142 RID: 322
	public const float s_PitchScalarDefault = 1f;

	// Token: 0x04000143 RID: 323
	public const float s_PitchSemitonesMin = -48f;

	// Token: 0x04000144 RID: 324
	public const float s_PitchSemitonesMax = 48f;

	// Token: 0x04000145 RID: 325
	public const float s_PitchSemitonesDefault = 0f;

	// Token: 0x04000146 RID: 326
	public const int s_PriorityMin = 0;

	// Token: 0x04000147 RID: 327
	public const int s_PriorityMax = 255;

	// Token: 0x04000148 RID: 328
	public const int s_PriorityDefault = 128;

	// Token: 0x04000149 RID: 329
	public const float s_DopplerLevelMin = 0f;

	// Token: 0x0400014A RID: 330
	public const float s_DopplerLevelMax = 2f;

	// Token: 0x0400014B RID: 331
	public const float s_DopplerLevelDefault = 0f;

	// Token: 0x0400014C RID: 332
	public const float s_MinDistanceMin = 0f;

	// Token: 0x0400014D RID: 333
	public const float s_MinDistanceMax = 1000f;

	// Token: 0x0400014E RID: 334
	public const float s_MinDistanceDefault = 1f;

	// Token: 0x0400014F RID: 335
	public const float s_MaxDistanceMin = 0f;

	// Token: 0x04000150 RID: 336
	public const float s_MaxDistanceMax = 1000f;

	// Token: 0x04000151 RID: 337
	public const float s_MaxDistanceDefault = 10f;

	// Token: 0x04000152 RID: 338
	public const AudioRolloffMode s_RolloffModeDefault = AudioRolloffMode.Logarithmic;

	// Token: 0x04000153 RID: 339
	public const float s_FadeTimeMin = 0f;

	// Token: 0x04000154 RID: 340
	public const float s_FadeTimeMax = 30f;
}
