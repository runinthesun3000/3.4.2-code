using System;

namespace EB
{
	// Token: 0x02000097 RID: 151
	public struct SafeBool
	{
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x000081F4 File Offset: 0x000063F4
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00008218 File Offset: 0x00006418
		public bool Value
		{
			get
			{
				return this._v != null && BitConverter.ToBoolean(this._v.Get(), 0);
			}
			set
			{
				this._v = new SafeValue(BitConverter.GetBytes(value));
			}
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0000822B File Offset: 0x0000642B
		public object Serialize()
		{
			return this.Value;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00024898 File Offset: 0x00022A98
		private void Deserialize(object src)
		{
			bool flag = false;
			if (bool.TryParse(src.ToString(), out flag))
			{
				this.Value = flag;
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x000248C0 File Offset: 0x00022AC0
		public override bool Equals(object obj)
		{
			if (obj is bool)
			{
				return this.Value == (bool)obj;
			}
			if (obj is SafeBool)
			{
				return this.Value == ((SafeBool)obj).Value;
			}
			return obj.Equals(this.Value);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00008238 File Offset: 0x00006438
		public override int GetHashCode()
		{
			return (!this.Value) ? 0 : 1;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0002491C File Offset: 0x00022B1C
		public override string ToString()
		{
			return this.Value.ToString();
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00024938 File Offset: 0x00022B38
		public static implicit operator SafeBool(bool value)
		{
			return new SafeBool
			{
				Value = value
			};
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0000824C File Offset: 0x0000644C
		public static implicit operator bool(SafeBool rhs)
		{
			return rhs.Value;
		}

		// Token: 0x04000358 RID: 856
		private SafeValue _v;
	}
}
