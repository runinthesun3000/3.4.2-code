using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000122 RID: 290
	public class Variable : Node
	{
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0000A386 File Offset: 0x00008586
		public bool IsNull
		{
			get
			{
				return base.Id == 0;
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00009341 File Offset: 0x00007541
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual object Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002FC90 File Offset: 0x0002DE90
		public T GetValue<T>()
		{
			object value = this.Value;
			if (value != null && value is T)
			{
				return (T)((object)value);
			}
			return default(T);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0000A391 File Offset: 0x00008591
		public override void GlobalValueChanged()
		{
			this.ValueChanged();
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0000A399 File Offset: 0x00008599
		public void ValueChanged()
		{
			base.Parent.VariableChanged(this);
		}

		// Token: 0x04000574 RID: 1396
		public const string ValueLinkName = "Value";

		// Token: 0x04000575 RID: 1397
		public static Variable Null = new Variable();
	}
}
