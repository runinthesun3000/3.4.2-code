using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000234 RID: 564
[AddComponentMenu("NGUI/Examples/Play Idle Animations")]
public class PlayIdleAnimations : MonoBehaviour
{
	// Token: 0x06000E8E RID: 3726 RVA: 0x00042CE8 File Offset: 0x00040EE8
	private void Start()
	{
		this.mAnim = base.GetComponentInChildren<Animation>();
		if (this.mAnim == null)
		{
			Debug.LogWarning(NGUITools.GetHierarchy(base.gameObject) + " has no Animation component");
			global::UnityEngine.Object.Destroy(this);
		}
		else
		{
			foreach (object obj in this.mAnim)
			{
				AnimationState animationState = (AnimationState)obj;
				if (animationState.clip.name == "idle")
				{
					animationState.layer = 0;
					this.mIdle = animationState.clip;
					this.mAnim.Play(this.mIdle.name);
				}
				else if (animationState.clip.name.StartsWith("idle"))
				{
					animationState.layer = 1;
					this.mBreaks.Add(animationState.clip);
				}
			}
			if (this.mBreaks.Count == 0)
			{
				global::UnityEngine.Object.Destroy(this);
			}
		}
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x00042E18 File Offset: 0x00041018
	private void Update()
	{
		if (this.mNextBreak < Time.time)
		{
			if (this.mBreaks.Count == 1)
			{
				AnimationClip animationClip = this.mBreaks[0];
				this.mNextBreak = Time.time + animationClip.length + global::UnityEngine.Random.Range(5f, 15f);
				this.mAnim.CrossFade(animationClip.name);
			}
			else
			{
				int num = global::UnityEngine.Random.Range(0, this.mBreaks.Count - 1);
				if (this.mLastIndex == num)
				{
					num++;
					if (num >= this.mBreaks.Count)
					{
						num = 0;
					}
				}
				this.mLastIndex = num;
				AnimationClip animationClip2 = this.mBreaks[num];
				this.mNextBreak = Time.time + animationClip2.length + global::UnityEngine.Random.Range(2f, 8f);
				this.mAnim.CrossFade(animationClip2.name);
			}
		}
	}

	// Token: 0x040009D0 RID: 2512
	private Animation mAnim;

	// Token: 0x040009D1 RID: 2513
	private AnimationClip mIdle;

	// Token: 0x040009D2 RID: 2514
	private List<AnimationClip> mBreaks = new List<AnimationClip>();

	// Token: 0x040009D3 RID: 2515
	private float mNextBreak;

	// Token: 0x040009D4 RID: 2516
	private int mLastIndex;
}
