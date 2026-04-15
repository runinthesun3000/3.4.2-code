using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000BE RID: 190
	public abstract class BlendableTrackInstance : TrackInstance
	{
		// Token: 0x060005C7 RID: 1479 RVA: 0x00027F08 File Offset: 0x00026108
		public static float Blend(BlendMode mode, float t)
		{
			switch (mode)
			{
			case BlendMode.Cut:
				t = 0f;
				break;
			case BlendMode.EaseIn:
				t = EZAnimation.sinusOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOut:
				t = EZAnimation.sinusIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicIn:
				t = EZAnimation.cubicIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOut:
				t = EZAnimation.cubicOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseOutIn:
				t = EZAnimation.sinusInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.EaseInOut:
				t = EZAnimation.sinusOutIn(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicInOut:
				t = EZAnimation.cubicInOut(t, 0f, 1f, 1f);
				break;
			case BlendMode.CubicOutIn:
				t = EZAnimation.cubicOutIn(t, 0f, 1f, 1f);
				break;
			}
			return t;
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002803C File Offset: 0x0002623C
		public override void Update(float frameTime)
		{
			int num = (int)frameTime;
			KeyFrame keyFrame = this.LowerEqual(num);
			KeyFrame keyFrame2 = this.Greater(num);
			if (keyFrame != null && keyFrame2 != null)
			{
				float num2 = Mathf.Clamp01((frameTime - (float)keyFrame.frame) / (float)(keyFrame2.frame - keyFrame.frame));
				num2 = BlendableTrackInstance.Blend(keyFrame.mode, num2);
				this.Apply(num2, keyFrame, keyFrame2);
			}
			else if (keyFrame != null)
			{
				this.Apply(0f, keyFrame, keyFrame);
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x000280B4 File Offset: 0x000262B4
		public KeyFrame LowerEqual(int frameNumber)
		{
			KeyFrame keyFrame = null;
			foreach (KeyFrame keyFrame2 in this._track.frames)
			{
				if (keyFrame2.frame > frameNumber)
				{
					break;
				}
				keyFrame = keyFrame2;
			}
			return keyFrame;
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00028128 File Offset: 0x00026328
		public KeyFrame Greater(int frameNumber)
		{
			foreach (KeyFrame keyFrame in this._track.frames)
			{
				if (keyFrame.frame > frameNumber)
				{
					return keyFrame;
				}
			}
			return null;
		}

		// Token: 0x060005CB RID: 1483
		public abstract void Apply(float blend, KeyFrame from, KeyFrame to);
	}
}
