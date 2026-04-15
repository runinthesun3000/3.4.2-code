using System;

namespace EB.Sparx
{
	// Token: 0x020001FD RID: 509
	public class Id
	{
		// Token: 0x06000D3C RID: 3388 RVA: 0x0000D535 File Offset: 0x0000B735
		public Id()
		{
			this._value = 0L;
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0003E428 File Offset: 0x0003C628
		public Id(object value)
		{
			string text = ((value == null) ? string.Empty : value.ToString());
			if (!long.TryParse(text, out this._value))
			{
				this._value = 0L;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x0000D567 File Offset: 0x0000B767
		public long Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0000D56F File Offset: 0x0000B76F
		public bool Valid
		{
			get
			{
				return this._value != 0L;
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x0003E46C File Offset: 0x0003C66C
		public override bool Equals(object obj)
		{
			if (obj != null)
			{
				Id id = new Id(obj);
				return id._value == this._value;
			}
			return false;
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0000D57E File Offset: 0x0000B77E
		public override int GetHashCode()
		{
			return Hash.StringHash(this.ToString());
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x0000D58B File Offset: 0x0000B78B
		public override string ToString()
		{
			return this._value.ToString();
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x0003E498 File Offset: 0x0003C698
		public static bool operator ==(Id a, Id b)
		{
			Id id = a ?? Id.Null;
			Id id2 = b ?? Id.Null;
			return id._value == id2._value;
		}

		// Token: 0x06000D45 RID: 3397 RVA: 0x0000D598 File Offset: 0x0000B798
		public static bool operator !=(Id a, Id b)
		{
			return !(a == b);
		}

		// Token: 0x040008C6 RID: 2246
		public static Id Null = new Id(0);

		// Token: 0x040008C7 RID: 2247
		public static Id Offline = new Id(-1);

		// Token: 0x040008C8 RID: 2248
		private long _value;
	}
}
