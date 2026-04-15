using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C4 RID: 196
	public class TimeScaleTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005E2 RID: 1506 RVA: 0x00028B2C File Offset: 0x00026D2C
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (DirectorInformation.LerpToNextCamera)
			{
				Time.timeScale = Mathf.Lerp(DirectorInformation.LastTimeScale, from.FloatValue, DirectorInformation.LerpProgress);
				DirectorInformation.LastTimeScale = Time.timeScale;
				return;
			}
			Time.timeScale = Mathf.Lerp(from.FloatValue, to.FloatValue, blend);
			DirectorInformation.LastTimeScale = Time.timeScale;
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x000089F6 File Offset: 0x00006BF6
		public override void SaveState()
		{
			this._state = Time.timeScale;
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00008A03 File Offset: 0x00006C03
		public override void RestoreState()
		{
			Time.timeScale = this._state;
		}

		// Token: 0x040003F2 RID: 1010
		private float _state;
	}
}
