using System;

namespace EB
{
	// Token: 0x02000099 RID: 153
	public struct SafeFloat
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x000082EE File Offset: 0x000064EE
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00008316 File Offset: 0x00006516
		public float Value
		{
			get
			{
				return (this._v == null) ? 0f : BitConverter.ToSingle(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00008329 File Offset: 0x00006529
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x00024A34 File Offset: 0x00022C34
		private void Deserialize(object src)
		{
			float num = 0f;
			if (float.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00024A60 File Offset: 0x00022C60
		public override bool Equals(object obj)
		{
			if (obj is float)
			{
				return this.Value == (float)obj;
			}
			if (obj is SafeFloat)
			{
				return this.Value == ((SafeFloat)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00024ABC File Offset: 0x00022CBC
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00024AD8 File Offset: 0x00022CD8
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x00024AF4 File Offset: 0x00022CF4
		public static implicit operator SafeFloat(float value)
		{
			return new SafeFloat
			{
				Value = value
			};
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00008336 File Offset: 0x00006536
		public static implicit operator float(SafeFloat rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000833F File Offset: 0x0000653F
		public static SafeFloat operator +(SafeFloat a, SafeFloat b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00008355 File Offset: 0x00006555
		public static SafeFloat operator -(SafeFloat a, SafeFloat b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000836B File Offset: 0x0000656B
		public static SafeFloat operator --(SafeFloat a)
		{
			return a.Value - 1f;
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000837F File Offset: 0x0000657F
		public static SafeFloat operator ++(SafeFloat a)
		{
			return a.Value + 1f;
		}

		// Token: 0x0400035A RID: 858
		private SafeValue _v;
	}
}
