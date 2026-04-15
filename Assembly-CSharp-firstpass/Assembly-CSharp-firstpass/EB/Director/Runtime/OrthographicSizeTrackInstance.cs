using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C3 RID: 195
	public class OrthographicSizeTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005DE RID: 1502 RVA: 0x00028AD0 File Offset: 0x00026CD0
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null && this._target.camera != null)
			{
				float floatValue = from.FloatValue;
				float floatValue2 = to.FloatValue;
				float num = Mathf.Lerp(floatValue, floatValue2, blend);
				this._target.camera.orthographicSize = num;
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0000898E File Offset: 0x00006B8E
		public override void SaveState()
		{
			if (this._target != null && this._target.camera != null)
			{
				this._state = this._target.camera.orthographicSize;
			}
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x000089CD File Offset: 0x00006BCD
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._target.camera.orthographicSize = this._state;
			}
		}

		// Token: 0x040003F1 RID: 1009
		private float _state;
	}
}
