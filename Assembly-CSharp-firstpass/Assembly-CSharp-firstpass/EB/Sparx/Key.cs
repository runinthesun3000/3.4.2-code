using System;

namespace EB.Sparx
{
	// Token: 0x020001FE RID: 510
	public class Key
	{
		// Token: 0x06000D46 RID: 3398 RVA: 0x0000D5A4 File Offset: 0x0000B7A4
		public Key(string secret)
		{
			this.Value = Crypto.CreateKey(secret);
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0000D5B8 File Offset: 0x0000B7B8
		// (set) Token: 0x06000D48 RID: 3400 RVA: 0x0000D5C0 File Offset: 0x0000B7C0
		public byte[] Value { get; private set; }
	}
}
