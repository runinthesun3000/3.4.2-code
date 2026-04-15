using System;
using System.Reflection;
using EB.Director.Serialization;

namespace EB.Director.Runtime
{
	// Token: 0x020000CA RID: 202
	public class StaticVariableTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005F6 RID: 1526 RVA: 0x00008A76 File Offset: 0x00006C76
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			Utils.ApplyVariable(this._type, this._field, null, blend, from, to);
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x00029110 File Offset: 0x00027310
		public override void SaveState()
		{
			base.SaveState();
			Type type = Utils.GetType(this._group.targetName);
			if (type != null)
			{
				this._field = type.GetField(this._track.target);
				this._type = Utils.GetVariableType(this._field);
				if (this._field != null)
				{
					this._default = this._field.GetValue(null);
				}
			}
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x00008A8D File Offset: 0x00006C8D
		public override void RestoreState()
		{
			if (this._default != null)
			{
				this._field.SetValue(null, this._default);
			}
			base.RestoreState();
		}

		// Token: 0x040003FD RID: 1021
		private FieldInfo _field;

		// Token: 0x040003FE RID: 1022
		private VariableType _type;

		// Token: 0x040003FF RID: 1023
		private object _default;
	}
}
