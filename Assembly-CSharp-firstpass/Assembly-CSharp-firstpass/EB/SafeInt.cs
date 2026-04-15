using System;

namespace EB
{
	// Token: 0x02000098 RID: 152
	public struct SafeInt
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00008255 File Offset: 0x00006455
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00008279 File Offset: 0x00006479
		public int Value
		{
			get
			{
				return (this._v == null) ? 0 : BitConverter.ToInt32(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x00024958 File Offset: 0x00022B58
		public override bool Equals(object obj)
		{
			if (obj is int)
			{
				return this.Value == (int)obj;
			}
			if (obj is SafeInt)
			{
				return this.Value == ((SafeInt)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000249B4 File Offset: 0x00022BB4
		public override int GetHashCode()
		{
			return this.Value.GetHashCode();
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x000249D0 File Offset: 0x00022BD0
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0000828C File Offset: 0x0000648C
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000249EC File Offset: 0x00022BEC
		private void Deserialize(object src)
		{
			int num = 0;
			if (int.TryParse(src.ToString(), out num))
			{
				this.Value = num;
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00024A14 File Offset: 0x00022C14
		public static implicit operator SafeInt(int value)
		{
			return new SafeInt
			{
				Value = value
			};
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00008299 File Offset: 0x00006499
		public static implicit operator int(SafeInt rhs)
		{
			return rhs.Value;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000082A2 File Offset: 0x000064A2
		public static SafeInt operator +(SafeInt a, SafeInt b)
		{
			return a.Value + b.Value;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000082B8 File Offset: 0x000064B8
		public static SafeInt operator -(SafeInt a, SafeInt b)
		{
			return a.Value - b.Value;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x000082CE File Offset: 0x000064CE
		public static SafeInt operator --(SafeInt a)
		{
			return a.Value - 1;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x000082DE File Offset: 0x000064DE
		public static SafeInt operator ++(SafeInt a)
		{
			return a.Value + 1;
		}

		// Token: 0x04000359 RID: 857
		private SafeValue _v;
	}
}
