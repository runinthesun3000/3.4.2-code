using System;
using System.Collections;

namespace EB
{
	// Token: 0x0200007F RID: 127
	internal class ByteArray
	{
		// Token: 0x06000457 RID: 1111 RVA: 0x00007E28 File Offset: 0x00006028
		public ByteArray()
		{
			this._bytes = new ArrayList(40960);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00007E40 File Offset: 0x00006040
		public void writeByte(byte value)
		{
			this._bytes.Add(value);
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00021198 File Offset: 0x0001F398
		public byte[] GetAllBytes()
		{
			byte[] array = new byte[this._bytes.Count];
			for (int i = 0; i < this._bytes.Count; i++)
			{
				array[i] = (byte)this._bytes[i];
			}
			return array;
		}

		// Token: 0x040002C6 RID: 710
		private ArrayList _bytes;
	}
}
