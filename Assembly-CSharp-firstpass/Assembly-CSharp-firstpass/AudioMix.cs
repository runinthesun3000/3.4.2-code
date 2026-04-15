using System;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class AudioMix : MonoBehaviour
{
	// Token: 0x1700002A RID: 42
	// (get) Token: 0x060001F3 RID: 499 RVA: 0x000064F9 File Offset: 0x000046F9
	// (set) Token: 0x060001F4 RID: 500 RVA: 0x00006501 File Offset: 0x00004701
	public bool ActivateAtStart
	{
		get
		{
			return this.m_ActivateAtStart;
		}
		set
		{
			this.m_ActivateAtStart = value;
		}
	}

	// Token: 0x1700002B RID: 43
	// (get) Token: 0x060001F5 RID: 501 RVA: 0x0000650A File Offset: 0x0000470A
	// (set) Token: 0x060001F6 RID: 502 RVA: 0x00006512 File Offset: 0x00004712
	public AudioCategory[] AudioCategories
	{
		get
		{
			return this.m_AudioCategories;
		}
		set
		{
			this.m_AudioCategories = value;
		}
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000651B File Offset: 0x0000471B
	// (set) Token: 0x060001F8 RID: 504 RVA: 0x00006523 File Offset: 0x00004723
	public float VolumeDB
	{
		get
		{
			return this.m_VolumeDB;
		}
		set
		{
			this.m_VolumeDB = value;
		}
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000652C File Offset: 0x0000472C
	// (set) Token: 0x060001FA RID: 506 RVA: 0x00006534 File Offset: 0x00004734
	public int Priority
	{
		get
		{
			return this.m_Priority;
		}
		set
		{
			this.m_Priority = value;
		}
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x060001FB RID: 507 RVA: 0x0000653D File Offset: 0x0000473D
	// (set) Token: 0x060001FC RID: 508 RVA: 0x00006545 File Offset: 0x00004745
	public float FadeInTime
	{
		get
		{
			return this.m_FadeInTime;
		}
		set
		{
			this.m_FadeInTime = value;
		}
	}

	// Token: 0x1700002F RID: 47
	// (get) Token: 0x060001FD RID: 509 RVA: 0x0000654E File Offset: 0x0000474E
	// (set) Token: 0x060001FE RID: 510 RVA: 0x00006556 File Offset: 0x00004756
	public float FadeOutTime
	{
		get
		{
			return this.m_FadeOutTime;
		}
		set
		{
			this.m_FadeOutTime = value;
		}
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0001A570 File Offset: 0x00018770
	public void Awake()
	{
		AudioMixer.SetUpAudioMixerGameObject();
		this.m_Priority = Mathf.Clamp(this.m_Priority, 0, 255);
		this.m_FadeInTime = Mathf.Max(new float[] { this.m_FadeInTime, 0f, this.m_FadeInTime });
		this.m_FadeOutTime = Mathf.Max(new float[] { this.m_FadeOutTime, 0f, this.m_FadeOutTime });
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0001A5E0 File Offset: 0x000187E0
	public void Start()
	{
		if (this.m_ActivateAtStart)
		{
			AudioMix audioMix = this;
			Messenger<AudioMix>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "ActivateAudioMix", ref audioMix);
		}
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0001A60C File Offset: 0x0001880C
	public void OnDestroy()
	{
		if (AudioMixer.Exists())
		{
			AudioMix audioMix = this;
			bool flag = true;
			Messenger<AudioMix, bool>.Broadcast(AudioMixer.GetAudioMixerGameObject(), "DeactivateAudioMix", ref audioMix, ref flag);
		}
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000655F File Offset: 0x0000475F
	public void Activate()
	{
		this.m_ReferenceCount++;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000656F File Offset: 0x0000476F
	public void Deactivate(bool Force)
	{
		if (Force)
		{
			this.m_ReferenceCount = 1;
		}
		if (this.m_ReferenceCount > 0)
		{
			this.m_ReferenceCount--;
		}
	}

	// Token: 0x06000204 RID: 516 RVA: 0x00006598 File Offset: 0x00004798
	public bool GetIsActive()
	{
		return this.m_ReferenceCount > 0;
	}

	// Token: 0x0400019A RID: 410
	public bool m_ActivateAtStart = true;

	// Token: 0x0400019B RID: 411
	public AudioCategory[] m_AudioCategories;

	// Token: 0x0400019C RID: 412
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x0400019D RID: 413
	[HideInInspector]
	public int m_Priority = 128;

	// Token: 0x0400019E RID: 414
	public float m_FadeInTime;

	// Token: 0x0400019F RID: 415
	public float m_FadeOutTime;

	// Token: 0x040001A0 RID: 416
	private int m_ReferenceCount;
}
