using System;
using EB;
using UnityEngine;

// Token: 0x02000033 RID: 51
public class AudioEvent : MonoBehaviour
{
	// Token: 0x060001CA RID: 458 RVA: 0x000062F6 File Offset: 0x000044F6
	public bool GetHasAudioClips()
	{
		return this.m_AudioClips != null && 0 != this.m_AudioClips.Length;
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00019C88 File Offset: 0x00017E88
	public bool PrimeAudioSource(AudioSource AudioSource)
	{
		if (!this.GetHasAudioClips())
		{
			global::EB.Debug.LogError(base.name + ": No AudioClips to play!", new object[0]);
			return false;
		}
		if (null == this.m_AudioCategory)
		{
			global::EB.Debug.LogError(base.name + ": No AudioCategory assigned!", new object[0]);
			return false;
		}
		AudioSource.clip = null;
		if (this.m_ChanceToNotPlay == 0 || global::UnityEngine.Random.Range(1, 100) > this.m_ChanceToNotPlay)
		{
			int num;
			switch (this.GetSelectMode())
			{
			case AudioEvent.SelectMode.Sequential:
				num = (this.m_LastPlayedAudioClipIndex + 1) % this.m_AudioClips.Length;
				AudioSource.clip = this.m_AudioClips[num];
				break;
			case AudioEvent.SelectMode.Random:
				num = global::UnityEngine.Random.Range(0, this.m_AudioClips.Length);
				AudioSource.clip = this.m_AudioClips[num];
				break;
			case AudioEvent.SelectMode.RandomNoRepeat:
			{
				num = this.m_LastPlayedAudioClipIndex;
				int num2 = 0;
				do
				{
					num = global::UnityEngine.Random.Range(0, this.m_AudioClips.Length);
					num2++;
				}
				while (num == this.m_LastPlayedAudioClipIndex && num2 < 32);
				AudioSource.clip = this.m_AudioClips[num];
				break;
			}
			default:
				global::EB.Debug.LogError(string.Concat(new object[] { base.name, ": Invalid SelectMode ", this.m_SelectMode, " !" }), new object[0]);
				return false;
			}
			this.m_LastPlayedAudioClipIndex = num;
			AudioSource.volume = this.SelectVolumeScalar();
			AudioSource.pitch = this.SelectPitchScalar();
			AudioSource.loop = this.m_Loop;
			AudioSource.priority = this.m_Priority;
			AudioSource.dopplerLevel = this.m_DopplerLevel;
			AudioSource.rolloffMode = this.m_RolloffMode;
			AudioSource.minDistance = this.m_MinDistance;
			AudioSource.maxDistance = Mathf.Max(this.m_MaxDistance, this.m_MinDistance * 1.01f);
		}
		return true;
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00006314 File Offset: 0x00004514
	public float GetAudioCategoryVolumeScalar()
	{
		if (null == this.m_AudioCategory)
		{
			return 1f;
		}
		return this.m_AudioCategory.GetVolumeScalar();
	}

	// Token: 0x060001CD RID: 461 RVA: 0x00019E74 File Offset: 0x00018074
	private AudioEvent.SelectMode GetSelectMode()
	{
		AudioEvent.SelectMode selectMode = AudioEvent.SelectMode.Sequential;
		if (this.m_AudioClips.Length > 1)
		{
			selectMode = this.m_SelectMode;
		}
		return selectMode;
	}

	// Token: 0x060001CE RID: 462 RVA: 0x00019E9C File Offset: 0x0001809C
	private float SelectVolumeScalar()
	{
		float num = global::UnityEngine.Random.Range(-Mathf.Abs(this.m_VolumeDBRandomDelta), Mathf.Abs(this.m_VolumeDBRandomDelta));
		return Utilities.VolumeDecibelsToScalar(Mathf.Clamp(this.m_VolumeDB + num, -80f, 0f));
	}

	// Token: 0x060001CF RID: 463 RVA: 0x00019EE4 File Offset: 0x000180E4
	private float SelectPitchScalar()
	{
		float num = global::UnityEngine.Random.Range(-Mathf.Abs(this.m_PitchSTRandomDelta), Mathf.Abs(this.m_PitchSTRandomDelta));
		return Utilities.PitchSemitonesToScalar(Mathf.Clamp(this.m_PitchST + num, -48f, 48f));
	}

	// Token: 0x04000171 RID: 369
	public AudioClip[] m_AudioClips;

	// Token: 0x04000172 RID: 370
	public AudioEvent.SelectMode m_SelectMode = AudioEvent.SelectMode.RandomNoRepeat;

	// Token: 0x04000173 RID: 371
	public AudioCategory m_AudioCategory;

	// Token: 0x04000174 RID: 372
	[HideInInspector]
	public int m_ChanceToNotPlay;

	// Token: 0x04000175 RID: 373
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x04000176 RID: 374
	[HideInInspector]
	public float m_VolumeDBRandomDelta;

	// Token: 0x04000177 RID: 375
	[HideInInspector]
	public float m_FadeInTime;

	// Token: 0x04000178 RID: 376
	[HideInInspector]
	public float m_FadeOutTime;

	// Token: 0x04000179 RID: 377
	[HideInInspector]
	public float m_PitchST;

	// Token: 0x0400017A RID: 378
	[HideInInspector]
	public float m_PitchSTRandomDelta;

	// Token: 0x0400017B RID: 379
	public bool m_Loop;

	// Token: 0x0400017C RID: 380
	[HideInInspector]
	public int m_Priority = 128;

	// Token: 0x0400017D RID: 381
	[HideInInspector]
	public float m_DopplerLevel;

	// Token: 0x0400017E RID: 382
	[HideInInspector]
	public float m_MinDistance = 1f;

	// Token: 0x0400017F RID: 383
	[HideInInspector]
	public float m_MaxDistance = 10f;

	// Token: 0x04000180 RID: 384
	public AudioRolloffMode m_RolloffMode;

	// Token: 0x04000181 RID: 385
	private int m_LastPlayedAudioClipIndex = -1;

	// Token: 0x02000034 RID: 52
	public enum SelectMode
	{
		// Token: 0x04000183 RID: 387
		Sequential,
		// Token: 0x04000184 RID: 388
		Random,
		// Token: 0x04000185 RID: 389
		RandomNoRepeat
	}
}
