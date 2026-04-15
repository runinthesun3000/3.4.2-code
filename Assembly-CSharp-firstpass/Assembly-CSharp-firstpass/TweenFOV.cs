using System;
using UnityEngine;

// Token: 0x0200029C RID: 668
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Field of View")]
public class TweenFOV : UITweener
{
	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06001118 RID: 4376 RVA: 0x000100B7 File Offset: 0x0000E2B7
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.camera;
			}
			return this.mCam;
		}
	}

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x06001119 RID: 4377 RVA: 0x000100DC File Offset: 0x0000E2DC
	// (set) Token: 0x0600111A RID: 4378 RVA: 0x000100E9 File Offset: 0x0000E2E9
	public float fov
	{
		get
		{
			return this.cachedCamera.fov;
		}
		set
		{
			this.cachedCamera.fov = value;
		}
	}

	// Token: 0x0600111B RID: 4379 RVA: 0x000100F7 File Offset: 0x0000E2F7
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.fov = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0004E710 File Offset: 0x0004C910
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration);
		tweenFOV.from = tweenFOV.fov;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x04000BF4 RID: 3060
	public float from;

	// Token: 0x04000BF5 RID: 3061
	public float to;

	// Token: 0x04000BF6 RID: 3062
	private Camera mCam;
}
