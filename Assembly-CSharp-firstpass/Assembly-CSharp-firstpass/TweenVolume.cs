using System;
using UnityEngine;

// Token: 0x020002A2 RID: 674
[AddComponentMenu("NGUI/Tween/Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x1700024A RID: 586
	// (get) Token: 0x0600113A RID: 4410 RVA: 0x0004EB24 File Offset: 0x0004CD24
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.audio;
				if (this.mSource == null)
				{
					this.mSource = base.GetComponentInChildren<AudioSource>();
					if (this.mSource == null)
					{
						Debug.LogError("TweenVolume needs an AudioSource to work with", this);
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x0600113B RID: 4411 RVA: 0x000102D4 File Offset: 0x0000E4D4
	// (set) Token: 0x0600113C RID: 4412 RVA: 0x000102E1 File Offset: 0x0000E4E1
	public float volume
	{
		get
		{
			return this.audioSource.volume;
		}
		set
		{
			this.audioSource.volume = value;
		}
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x000102EF File Offset: 0x0000E4EF
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.volume = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = this.mSource.volume > 0.01f;
	}

	// Token: 0x0600113E RID: 4414 RVA: 0x0004EB94 File Offset: 0x0004CD94
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration);
		tweenVolume.from = tweenVolume.volume;
		tweenVolume.to = targetVolume;
		if (duration <= 0f)
		{
			tweenVolume.Sample(1f, true);
			tweenVolume.enabled = false;
		}
		return tweenVolume;
	}

	// Token: 0x04000C0C RID: 3084
	public float from;

	// Token: 0x04000C0D RID: 3085
	public float to = 1f;

	// Token: 0x04000C0E RID: 3086
	private AudioSource mSource;
}
