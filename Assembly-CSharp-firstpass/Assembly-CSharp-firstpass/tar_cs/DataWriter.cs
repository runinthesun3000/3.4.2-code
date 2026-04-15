using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002D9 RID: 729
	internal class DataWriter : IArchiveDataWriter
	{
		// Token: 0x060012FD RID: 4861 RVA: 0x0001169C File Offset: 0x0000F89C
		public DataWriter(Stream data, long dataSizeInBytes)
		{
			this.size = dataSizeInBytes;
			this.remainingBytes = this.size;
			this.stream = data;
		}

		// Token: 0x060012FE RID: 4862 RVA: 0x0005B094 File Offset: 0x00059294
		public int Write(byte[] buffer, int count)
		{
			if (this.remainingBytes == 0L)
			{
				this.canWrite = false;
				return -1;
			}
			int num;
			if (this.remainingBytes - (long)count < 0L)
			{
				num = (int)this.remainingBytes;
			}
			else
			{
				num = count;
			}
			this.stream.Write(buffer, 0, num);
			this.remainingBytes -= (long)num;
			return num;
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x000116C5 File Offset: 0x0000F8C5
		public bool CanWrite
		{
			get
			{
				return this.canWrite;
			}
		}

		// Token: 0x04000DA9 RID: 3497
		private readonly long size;

		// Token: 0x04000DAA RID: 3498
		private long remainingBytes;

		// Token: 0x04000DAB RID: 3499
		private bool canWrite = true;

		// Token: 0x04000DAC RID: 3500
		private readonly Stream stream;
	}
}
