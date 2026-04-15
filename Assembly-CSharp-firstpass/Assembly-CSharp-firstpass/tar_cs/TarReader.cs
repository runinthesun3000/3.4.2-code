using System;
using System.Collections.Generic;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002DF RID: 735
	public class TarReader
	{
		// Token: 0x0600133E RID: 4926 RVA: 0x000118EC File Offset: 0x0000FAEC
		public TarReader(Stream tarredData)
		{
			this.inStream = tarredData;
			this.header = new UsTarHeader();
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x00011916 File Offset: 0x0000FB16
		public ITarHeader FileInfo
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0005B7EC File Offset: 0x000599EC
		public void ReadToEnd(string destDirectory)
		{
			while (this.MoveNext(false))
			{
				string text = destDirectory + Path.DirectorySeparatorChar + this.FileInfo.FileName;
				string fileName = Path.GetFileName(text);
				string text2 = text.Remove(text.Length - fileName.Length);
				Directory.CreateDirectory(text2);
				using (FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write))
				{
					this.Read(fileStream);
				}
			}
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0005B87C File Offset: 0x00059A7C
		public void Read(Stream dataDestanation)
		{
			byte[] array;
			int num;
			while ((num = this.Read(out array)) != -1)
			{
				dataDestanation.Write(array, 0, num);
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0005B8A8 File Offset: 0x00059AA8
		protected int Read(out byte[] buffer)
		{
			if (this.remainingBytesInFile == 0L)
			{
				buffer = null;
				return -1;
			}
			int i = -1;
			long num = this.remainingBytesInFile - 512L;
			if (num > 0L)
			{
				num = 512L;
			}
			else
			{
				i = 512 - (int)this.remainingBytesInFile;
				num = this.remainingBytesInFile;
			}
			int num2 = this.inStream.Read(this.dataBuffer, 0, (int)num);
			this.remainingBytesInFile -= (long)num2;
			if (this.inStream.CanSeek && i > 0)
			{
				this.inStream.Seek((long)i, SeekOrigin.Current);
			}
			else
			{
				while (i > 0)
				{
					this.inStream.ReadByte();
					i--;
				}
			}
			buffer = this.dataBuffer;
			return num2;
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0005B974 File Offset: 0x00059B74
		private static bool IsEmpty(IEnumerable<byte> buffer)
		{
			foreach (byte b in buffer)
			{
				if (b != 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0005B9D0 File Offset: 0x00059BD0
		public bool MoveNext(bool skipData)
		{
			if (this.remainingBytesInFile > 0L)
			{
				if (!skipData)
				{
					throw new TarException("You are trying to change file while not all the data from the previous one was read. If you do want to skip files use skipData parameter set to true.");
				}
				if (this.inStream.CanSeek)
				{
					long num = this.remainingBytesInFile % 512L;
					this.inStream.Seek(this.remainingBytesInFile + (512L - ((num != 0L) ? num : 512L)), SeekOrigin.Current);
				}
				else
				{
					byte[] array;
					while (this.Read(out array) != -1)
					{
					}
				}
			}
			byte[] bytes = this.header.GetBytes();
			int num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
			if (num2 < 512)
			{
				throw new TarException("Can not read header");
			}
			if (TarReader.IsEmpty(bytes))
			{
				num2 = this.inStream.Read(bytes, 0, this.header.HeaderSize);
				if (num2 == 512 && TarReader.IsEmpty(bytes))
				{
					return false;
				}
				throw new TarException("Broken archive");
			}
			else
			{
				if (this.header.UpdateHeaderFromBytes())
				{
					throw new TarException("Checksum check failed");
				}
				this.remainingBytesInFile = this.header.SizeInBytes;
				return true;
			}
		}

		// Token: 0x04000DBA RID: 3514
		private readonly byte[] dataBuffer = new byte[512];

		// Token: 0x04000DBB RID: 3515
		private readonly UsTarHeader header;

		// Token: 0x04000DBC RID: 3516
		private readonly Stream inStream;

		// Token: 0x04000DBD RID: 3517
		private long remainingBytesInFile;
	}
}
