using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C2 RID: 194
	public class FarTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005DA RID: 1498 RVA: 0x0002896C File Offset: 0x00026B6C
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
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.far = num;
			}
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x00028A10 File Offset: 0x00026C10
		public override void SaveState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._state = this._target.camera.far;
			}
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x00028A70 File Offset: 0x00026C70
		public override void RestoreState()
		{
			if (this._target.camera == null)
			{
				this._target = this._target.GetComponentInChildren<Camera>().gameObject;
			}
			if (this._target != null)
			{
				this._target.camera.far = this._state;
			}
		}

		// Token: 0x040003F0 RID: 1008
		private float _state;
	}
}
