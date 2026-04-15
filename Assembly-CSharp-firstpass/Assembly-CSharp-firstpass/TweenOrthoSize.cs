using System;
using UnityEngine;

// Token: 0x0200029D RID: 669
[AddComponentMenu("NGUI/Tween/Orthographic Size")]
[RequireComponent(typeof(Camera))]
public class TweenOrthoSize : UITweener
{
	// Token: 0x17000242 RID: 578
	// (get) Token: 0x0600111E RID: 4382 RVA: 0x0001011B File Offset: 0x0000E31B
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

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x0600111F RID: 4383 RVA: 0x00010140 File Offset: 0x0000E340
	// (set) Token: 0x06001120 RID: 4384 RVA: 0x0001014D File Offset: 0x0000E34D
	public float orthoSize
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x06001121 RID: 4385 RVA: 0x0001015B File Offset: 0x0000E35B
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.cachedCamera.orthographicSize = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06001122 RID: 4386 RVA: 0x0004E758 File Offset: 0x0004C958
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration);
		tweenOrthoSize.from = tweenOrthoSize.orthoSize;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x04000BF7 RID: 3063
	public float from;

	// Token: 0x04000BF8 RID: 3064
	public float to;

	// Token: 0x04000BF9 RID: 3065
	private Camera mCam;
}
