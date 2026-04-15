using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000BF RID: 191
	public class CameraShakeInstance : BlendableTrackInstance
	{
		// Token: 0x060005CD RID: 1485 RVA: 0x00028198 File Offset: 0x00026398
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._target != null)
			{
				QuatPos quatPosValue = from.QuatPosValue;
				QuatPos quatPosValue2 = to.QuatPosValue;
				QuatPos quatPos = QuatPos.Lerp(quatPosValue, quatPosValue2, blend);
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x000088A9 File Offset: 0x00006AA9
		public override void SaveState()
		{
			if (this._target != null)
			{
				this._state = QuatPos.FromTransform(this._target.transform, this._track.space);
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x000088DD File Offset: 0x00006ADD
		public override void RestoreState()
		{
			if (this._target != null)
			{
				this._state.Apply(this._target.transform, this._track.space);
			}
		}

		// Token: 0x040003E4 RID: 996
		private QuatPos _state;
	}
}
