using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C1 RID: 193
	public class FOVTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005D6 RID: 1494 RVA: 0x00028708 File Offset: 0x00026908
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (DirectorInformation.LerpToNextCamera && Application.isPlaying)
			{
				this._parent.PlayTime = 0f;
				this.timeToLerp = DirectorInformation.LerpTime;
				if (this.timer < this.timeToLerp)
				{
					this.timer += Time.deltaTime;
					float num = EZAnimation.sinusInOut(this.timer, 0f, 1f, this.timeToLerp);
					float num2 = Mathf.Lerp(DirectorInformation.LastFOV, from.FloatValue, num);
					this._target.camera.fov = num2;
					DirectorInformation.LastFOV = num2;
					if (this.timer > this.timeToLerp)
					{
						this._target.camera.fov = from.FloatValue;
					}
				}
				return;
			}
			if (this._target != null && this._target.camera != null && !DirectorInformation.LerpToNextCamera)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num3 = Mathf.Lerp(floatValue, floatValue2, blend);
				if (num3 == 0f)
				{
					num3 = 45f;
				}
				this._target.camera.fov = num3;
				DirectorInformation.LastFOV = num3;
			}
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x00028890 File Offset: 0x00026A90
		public override void SaveState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				this._state = this._target.camera.fov;
			}
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x000288F0 File Offset: 0x00026AF0
		public override void RestoreState()
		{
			if (this._target != null)
			{
				if (this._target.camera == null)
				{
					this._target = this._target.GetComponentInChildren<Camera>().gameObject;
				}
				if (this._state == 0f)
				{
					this._state = 45f;
				}
				this._target.camera.fov = this._state;
			}
		}

		// Token: 0x040003EB RID: 1003
		private float _state;

		// Token: 0x040003EC RID: 1004
		private Camera targetCamera;

		// Token: 0x040003ED RID: 1005
		private float timer;

		// Token: 0x040003EE RID: 1006
		private float timeToLerp = 0.75f;

		// Token: 0x040003EF RID: 1007
		private bool lerpFOV;
	}
}
