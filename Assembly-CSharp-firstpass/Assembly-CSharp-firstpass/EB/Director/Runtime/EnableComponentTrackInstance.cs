using System;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000C8 RID: 200
	public class EnableComponentTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060005F1 RID: 1521 RVA: 0x00029074 File Offset: 0x00027274
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._component != null)
			{
				bool boolValue = from.BoolValue;
				if (this._component.enabled != boolValue)
				{
					this._component.enabled = boolValue;
				}
			}
		}
	}
}
