using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021D RID: 541
[ExecuteInEditMode]
public class HolidayLightAnimator : MonoBehaviour
{
	// Token: 0x06000D68 RID: 3432 RVA: 0x00058398 File Offset: 0x00056598
	private void Start()
	{
		if (this.channels == null)
		{
			this.channels = new List<HolidayLightAnimator.Channel>(4);
			for (int i = 0; i < 4; i++)
			{
				this.channels.Add(new HolidayLightAnimator.Channel());
			}
			this.crossfadeTime = 0.5f;
		}
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0000AD1E File Offset: 0x00008F1E
	public void Init()
	{
		this.currentAnimationIndex = new int[4];
		this.currentAnimationDuration = new float[4];
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x000583EC File Offset: 0x000565EC
	private Color UpdateChannel(int c, float dT)
	{
		HolidayLightAnimator.Channel channel = this.channels[c];
		if (channel == null || channel.animations == null || channel.animations.Count == 0)
		{
			return Color.white;
		}
		if (this.currentAnimationIndex[c] >= channel.animations.Count)
		{
			this.currentAnimationIndex[c] = 0;
		}
		HolidayLightAnimator.Animation animation = channel.animations[this.currentAnimationIndex[c]];
		this.currentAnimationDuration[c] += dT;
		if (this.currentAnimationDuration[c] > animation.duration + this.crossfadeTime)
		{
			this.currentAnimationIndex[c] = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			animation = channel.animations[this.currentAnimationIndex[c]];
			this.currentAnimationDuration[c] = 0f;
			return animation.color;
		}
		if (this.currentAnimationDuration[c] > animation.duration && channel.animations.Count > 1)
		{
			int num = (this.currentAnimationIndex[c] + 1) % channel.animations.Count;
			HolidayLightAnimator.Animation animation2 = channel.animations[num];
			return Color.Lerp(animation.color, animation2.color, (this.currentAnimationDuration[c] - animation.duration) / this.crossfadeTime);
		}
		return animation.color;
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x0005854C File Offset: 0x0005674C
	public void DoUpdate()
	{
		if (this.channels == null || this.channels.Count < 4)
		{
			return;
		}
		float smoothDeltaTime = Time.smoothDeltaTime;
		Color color = this.UpdateChannel(0, smoothDeltaTime);
		Color color2 = this.UpdateChannel(1, smoothDeltaTime);
		Color color3 = this.UpdateChannel(2, smoothDeltaTime);
		Color color4 = this.UpdateChannel(3, smoothDeltaTime);
		Color color5 = new Color(color.r, color2.r, color3.r, color4.r);
		Color color6 = new Color(color.g, color2.g, color3.g, color4.g);
		Color color7 = new Color(color.b, color2.b, color3.b, color4.b);
		Color color8 = new Color(color.a, color2.a, color3.a, color4.a);
		Shader.SetGlobalVector("holidayLightColorR", color5);
		Shader.SetGlobalVector("holidayLightColorG", color6);
		Shader.SetGlobalVector("holidayLightColorB", color7);
		Shader.SetGlobalVector("holidayLightColorA", color8);
	}

	// Token: 0x04000D52 RID: 3410
	public List<HolidayLightAnimator.Channel> channels;

	// Token: 0x04000D53 RID: 3411
	public float crossfadeTime;

	// Token: 0x04000D54 RID: 3412
	private int[] currentAnimationIndex;

	// Token: 0x04000D55 RID: 3413
	private float[] currentAnimationDuration;

	// Token: 0x0200021E RID: 542
	[Serializable]
	public class Animation
	{
		// Token: 0x04000D56 RID: 3414
		public Color color = Color.white;

		// Token: 0x04000D57 RID: 3415
		public float duration = 3f;
	}

	// Token: 0x0200021F RID: 543
	[Serializable]
	public class Channel
	{
		// Token: 0x06000D6D RID: 3437 RVA: 0x0000AD56 File Offset: 0x00008F56
		public Channel()
		{
			this.animations = new List<HolidayLightAnimator.Animation>();
		}

		// Token: 0x04000D58 RID: 3416
		public List<HolidayLightAnimator.Animation> animations;
	}
}
