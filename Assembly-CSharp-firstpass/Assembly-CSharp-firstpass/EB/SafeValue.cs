using System;

namespace EB
{
	// Token: 0x02000096 RID: 150
	public class SafeValue
	{
		// Token: 0x060004D5 RID: 1237 RVA: 0x0002480C File Offset: 0x00022A0C
		public SafeValue(byte[] v)
		{
			this._v = v;
			this._r = DateTime.Now.Ticks;
			this._h = Hash.FNV64(this._v, this._r);
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00024850 File Offset: 0x00022A50
		public byte[] Get()
		{
			long num = Hash.FNV64(this._v, this._r);
			if (num != this._h)
			{
				SafeValue.Breach = true;
				return new byte[this._v.Length];
			}
			return this._v;
		}

		// Token: 0x04000354 RID: 852
		private byte[] _v;

		// Token: 0x04000355 RID: 853
		private long _h;

		// Token: 0x04000356 RID: 854
		private long _r;

		// Token: 0x04000357 RID: 855
		public static bool Breach;
	}
}
