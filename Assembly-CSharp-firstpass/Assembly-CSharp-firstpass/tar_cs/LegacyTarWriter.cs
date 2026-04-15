using System;
using System.IO;
using System.Threading;

namespace tar_cs
{
	// Token: 0x020002DC RID: 732
	public class LegacyTarWriter : IDisposable
	{
		// Token: 0x06001313 RID: 4883 RVA: 0x000116CD File Offset: 0x0000F8CD
		public LegacyTarWriter(Stream writeStream)
		{
			this.outStream = writeStream;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x000116F3 File Offset: 0x0000F8F3
		protected virtual Stream OutStream
		{
			get
			{
				return this.outStream;
			}
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x000116FB File Offset: 0x0000F8FB
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x0005B0F4 File Offset: 0x000592F4
		public void Write(string fileName)
		{
			using (FileStream fileStream = File.OpenRead(fileName))
			{
				this.Write(fileStream, fileStream.Length, fileName, 61, 61, 511, File.GetLastWriteTime(fileStream.Name));
			}
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x0005B14C File Offset: 0x0005934C
		public void Write(FileStream file)
		{
			string text = Path.GetFullPath(file.Name).Replace(Path.GetPathRoot(file.Name), string.Empty);
			text = text.Replace(Path.DirectorySeparatorChar, '/');
			this.Write(file, file.Length, text, 61, 61, 511, File.GetLastWriteTime(file.Name));
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00011703 File Offset: 0x0000F903
		public void Write(Stream data, long dataSizeInBytes, string name)
		{
			this.Write(data, dataSizeInBytes, name, 61, 61, 511, DateTime.Now);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0005B1AC File Offset: 0x000593AC
		public virtual void Write(string name, long dataSizeInBytes, int userId, int groupId, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			IArchiveDataWriter archiveDataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			while (archiveDataWriter.CanWrite)
			{
				writeDelegate(archiveDataWriter);
			}
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x0001171C File Offset: 0x0000F91C
		public virtual void Write(Stream data, long dataSizeInBytes, string name, int userId, int groupId, int mode, DateTime lastModificationTime)
		{
			if (this.isClosed)
			{
				throw new TarException("Can not write to the closed writer");
			}
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			this.WriteContent(dataSizeInBytes, data);
			this.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x0005B1F8 File Offset: 0x000593F8
		protected void WriteContent(long count, Stream data)
		{
			while (count > 0L && count > (long)this.buffer.Length)
			{
				int num = data.Read(this.buffer, 0, this.buffer.Length);
				if (num < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num == 0)
				{
					if (!this.ReadOnZero)
					{
						break;
					}
					Thread.Sleep(100);
				}
				this.OutStream.Write(this.buffer, 0, num);
				count -= (long)num;
			}
			if (count > 0L)
			{
				int num2 = data.Read(this.buffer, 0, (int)count);
				if (num2 < 0)
				{
					throw new IOException("LegacyTarWriter unable to read from provided stream");
				}
				if (num2 == 0)
				{
					while (count > 0L)
					{
						this.OutStream.WriteByte(0);
						count -= 1L;
					}
				}
				else
				{
					this.OutStream.Write(this.buffer, 0, num2);
				}
			}
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x0005B2EC File Offset: 0x000594EC
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			TarHeader tarHeader = new TarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				GroupId = groupId,
				Mode = mode
			};
			this.OutStream.Write(tarHeader.GetHeaderValue(), 0, tarHeader.HeaderSize);
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x00011754 File Offset: 0x0000F954
		public void AlignTo512(long size, bool acceptZero)
		{
			size %= 512L;
			if (size == 0L && !acceptZero)
			{
				return;
			}
			while (size < 512L)
			{
				this.OutStream.WriteByte(0);
				size += 1L;
			}
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00011790 File Offset: 0x0000F990
		public virtual void Close()
		{
			if (this.isClosed)
			{
				return;
			}
			this.AlignTo512(0L, true);
			this.AlignTo512(0L, true);
			this.isClosed = true;
		}

		// Token: 0x04000DAD RID: 3501
		private readonly Stream outStream;

		// Token: 0x04000DAE RID: 3502
		protected byte[] buffer = new byte[1024];

		// Token: 0x04000DAF RID: 3503
		private bool isClosed;

		// Token: 0x04000DB0 RID: 3504
		public bool ReadOnZero = true;
	}
}
