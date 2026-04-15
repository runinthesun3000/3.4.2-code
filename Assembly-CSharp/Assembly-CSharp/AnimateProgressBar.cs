using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class AnimateProgressBar : MonoBehaviour
{
	// Token: 0x060018E7 RID: 6375 RVA: 0x000A8624 File Offset: 0x000A6824
	public static AnimateProgressBar.ProgressBarAnimation Do(UISlicedSprite sprite, float startValue, float endValue, float duration, float delay, bool animate = true, AudioEmitter emitter = null)
	{
		if (AnimateProgressBar._animateProgressBarGameObj == null)
		{
			AnimateProgressBar._animateProgressBarGameObj = new GameObject("ProgressBarAnimation");
			AnimateProgressBar._animateProgressBarGameObj.AddComponent<AnimateProgressBar>();
		}
		AnimateProgressBar.ProgressBarAnimation progressBarAnimation = new AnimateProgressBar.ProgressBarAnimation();
		progressBarAnimation.sprite = sprite;
		progressBarAnimation.startValue = startValue;
		progressBarAnimation.currentValue = startValue;
		progressBarAnimation.endValue = endValue;
		progressBarAnimation.startTime = Time.time + delay;
		progressBarAnimation.stepAmount = (endValue - startValue) / duration;
		AnimateProgressBar._animationList.Add(progressBarAnimation);
		if (!animate)
		{
			AnimateProgressBar.Finish(progressBarAnimation);
		}
		if (emitter != null)
		{
			emitter.m_AudioEvent.m_Loop = true;
			emitter.Play();
			progressBarAnimation.emitter = emitter;
		}
		return progressBarAnimation;
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x000A86DC File Offset: 0x000A68DC
	public static void Finish(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.currentValue = theAnim.endValue;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
		if (theAnim.emitter != null)
		{
			theAnim.emitter.Stop();
		}
		AnimateProgressBar._animationList.Remove(theAnim);
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x00010A2C File Offset: 0x0000EC2C
	public static void FinishAll()
	{
		while (AnimateProgressBar._animationList.Count != 0)
		{
			AnimateProgressBar.Finish(AnimateProgressBar._animationList[0]);
		}
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x000A8758 File Offset: 0x000A6958
	private void Update()
	{
		foreach (AnimateProgressBar.ProgressBarAnimation progressBarAnimation in AnimateProgressBar._animationList)
		{
			if (progressBarAnimation != null)
			{
				if (Time.time >= progressBarAnimation.startTime)
				{
					if (progressBarAnimation.currentValue > progressBarAnimation.endValue)
					{
						if (progressBarAnimation.emitter != null)
						{
							progressBarAnimation.emitter.Stop();
						}
						progressBarAnimation.currentValue = progressBarAnimation.endValue;
						this.UpdateProgressBar(progressBarAnimation);
						AnimateProgressBar._animationList.Remove(progressBarAnimation);
						break;
					}
					this.UpdateProgressBar(progressBarAnimation);
					progressBarAnimation.currentValue += progressBarAnimation.stepAmount * Time.deltaTime;
					if (progressBarAnimation.emitter != null)
					{
						float num = progressBarAnimation.currentValue / (progressBarAnimation.endValue - progressBarAnimation.startValue);
						float num2 = 1f;
						float num3 = 0.1f;
						float num4 = num * num3 + num2;
						progressBarAnimation.emitter.SetPitchScalar(num4);
					}
				}
			}
		}
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x000A8880 File Offset: 0x000A6A80
	private void UpdateProgressBar(AnimateProgressBar.ProgressBarAnimation theAnim)
	{
		Vector3 localScale = theAnim.sprite.transform.localScale;
		theAnim.sprite.transform.localScale = new Vector3(theAnim.currentValue, localScale.y, localScale.z);
	}

	// Token: 0x04001B28 RID: 6952
	private static List<AnimateProgressBar.ProgressBarAnimation> _animationList = new List<AnimateProgressBar.ProgressBarAnimation>();

	// Token: 0x04001B29 RID: 6953
	private static GameObject _animateProgressBarGameObj = null;

	// Token: 0x04001B2A RID: 6954
	private AudioEvent _sound;

	// Token: 0x020003A9 RID: 937
	public class ProgressBarAnimation
	{
		// Token: 0x04001B2B RID: 6955
		public UISlicedSprite sprite;

		// Token: 0x04001B2C RID: 6956
		public float startValue;

		// Token: 0x04001B2D RID: 6957
		public float currentValue;

		// Token: 0x04001B2E RID: 6958
		public float endValue;

		// Token: 0x04001B2F RID: 6959
		public float startTime;

		// Token: 0x04001B30 RID: 6960
		public float currentTime;

		// Token: 0x04001B31 RID: 6961
		public float stepAmount;

		// Token: 0x04001B32 RID: 6962
		public AudioEmitter emitter;
	}
}
