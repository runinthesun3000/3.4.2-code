using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000C9 RID: 201
	public class ComponentVariableTrackInstance : ComponentTrackInstance
	{
		// Token: 0x060005F3 RID: 1523 RVA: 0x00008A5A File Offset: 0x00006C5A
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, this._component, blend, from, to);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x000290B8 File Offset: 0x000272B8
		public override void SaveState()
		{
			base.SaveState();
			if (this._component != null)
			{
				this._field = this._component.GetType().GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
			}
		}

		// Token: 0x040003FB RID: 1019
		private FieldInfo _field;

		// Token: 0x040003FC RID: 1020
		private VariableType _type;
	}
}
