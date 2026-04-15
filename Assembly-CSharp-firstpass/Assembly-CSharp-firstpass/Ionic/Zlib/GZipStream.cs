using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002EA RID: 746
	public class GZipStream : Stream
	{
		// Token: 0x060013CD RID: 5069 RVA: 0x00011E88 File Offset: 0x00010088
		public GZipStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00011E94 File Offset: 0x00010094
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00011EA0 File Offset: 0x000100A0
		public GZipStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00011EAC File Offset: 0x000100AC
		public GZipStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.GZIP, leaveOpen);
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00011EEF File Offset: 0x000100EF
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x00011EF7 File Offset: 0x000100F7
		public string Comment
		{
			get
			{
				return this._Comment;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._Comment = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x00011F16 File Offset: 0x00010116
		// (set) Token: 0x060013D5 RID: 5077 RVA: 0x0005EDAC File Offset: 0x0005CFAC
		public string FileName
		{
			get
			{
				return this._FileName;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._FileName = value;
				if (this._FileName == null)
				{
					return;
				}
				if (this._FileName.IndexOf("/") != -1)
				{
					this._FileName = this._FileName.Replace("/", "\\");
				}
				if (this._FileName.EndsWith("\\"))
				{
					throw new Exception("Illegal filename");
				}
				if (this._FileName.IndexOf("\\") != -1)
				{
					this._FileName = Path.GetFileName(this._FileName);
				}
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00011F1E File Offset: 0x0001011E
		public int Crc32
		{
			get
			{
				return this._Crc32;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x00011F26 File Offset: 0x00010126
		// (set) Token: 0x060013D8 RID: 5080 RVA: 0x00011F33 File Offset: 0x00010133
		public virtual FlushType FlushMode
		{
			get
			{
				return this._baseStream._flushMode;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x00011F57 File Offset: 0x00010157
		// (set) Token: 0x060013DA RID: 5082 RVA: 0x0005EE5C File Offset: 0x0005D05C
		public int BufferSize
		{
			get
			{
				return this._baseStream._bufferSize;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				if (this._baseStream._workingBuffer != null)
				{
					throw new ZlibException("The working buffer is already set.");
				}
				if (value < 1024)
				{
					throw new ZlibException(string.Format("Don't be silly. {0} bytes?? Use a bigger buffer, at least {1}.", value, 1024));
				}
				this._baseStream._bufferSize = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00011F64 File Offset: 0x00010164
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x00011F76 File Offset: 0x00010176
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0005EED4 File Offset: 0x0005D0D4
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
						this._Crc32 = this._baseStream.Crc32;
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060013DE RID: 5086 RVA: 0x00011F88 File Offset: 0x00010188
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00008FA5 File Offset: 0x000071A5
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060013E0 RID: 5088 RVA: 0x00011FB0 File Offset: 0x000101B0
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("GZipStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060013E1 RID: 5089 RVA: 0x00011FD8 File Offset: 0x000101D8
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x0005EF40 File Offset: 0x0005D140
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut + (long)this._headerByteCount;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn + (long)this._baseStream._gzipHeaderByteCount;
				}
				return 0L;
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0005EFA8 File Offset: 0x0005D1A8
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			int num = this._baseStream.Read(buffer, offset, count);
			if (!this._firstReadDone)
			{
				this._firstReadDone = true;
				this.FileName = this._baseStream._GzipFileName;
				this.Comment = this._baseStream._GzipComment;
			}
			return num;
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0000AF02 File Offset: 0x00009102
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0005F010 File Offset: 0x0005D210
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("GZipStream");
			}
			if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._baseStream._wantCompress)
				{
					throw new InvalidOperationException();
				}
				this._headerByteCount = this.EmitHeader();
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0005F07C File Offset: 0x0005D27C
		private int EmitHeader()
		{
			byte[] array = ((this.Comment != null) ? GZipStream.iso8859dash1.GetBytes(this.Comment) : null);
			byte[] array2 = ((this.FileName != null) ? GZipStream.iso8859dash1.GetBytes(this.FileName) : null);
			int num = ((this.Comment != null) ? (array.Length + 1) : 0);
			int num2 = ((this.FileName != null) ? (array2.Length + 1) : 0);
			int num3 = 10 + num + num2;
			byte[] array3 = new byte[num3];
			int num4 = 0;
			array3[num4++] = 31;
			array3[num4++] = 139;
			array3[num4++] = 8;
			byte b = 0;
			if (this.Comment != null)
			{
				b ^= 16;
			}
			if (this.FileName != null)
			{
				b ^= 8;
			}
			array3[num4++] = b;
			if (this.LastModified == null)
			{
				this.LastModified = new DateTime?(DateTime.Now);
			}
			int num5 = (int)(this.LastModified.Value - GZipStream._unixEpoch).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(num5), 0, array3, num4, 4);
			num4 += 4;
			array3[num4++] = 0;
			array3[num4++] = byte.MaxValue;
			if (num2 != 0)
			{
				Array.Copy(array2, 0, array3, num4, num2 - 1);
				num4 += num2 - 1;
				array3[num4++] = 0;
			}
			if (num != 0)
			{
				Array.Copy(array, 0, array3, num4, num - 1);
				num4 += num - 1;
				array3[num4++] = 0;
			}
			this._baseStream._stream.Write(array3, 0, array3.Length);
			return array3.Length;
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x0005F248 File Offset: 0x0005D448
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0005F29C File Offset: 0x0005D49C
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0005F2F0 File Offset: 0x0005D4F0
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0005F33C File Offset: 0x0005D53C
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new GZipStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000E2A RID: 3626
		public DateTime? LastModified;

		// Token: 0x04000E2B RID: 3627
		private int _headerByteCount;

		// Token: 0x04000E2C RID: 3628
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000E2D RID: 3629
		private bool _disposed;

		// Token: 0x04000E2E RID: 3630
		private bool _firstReadDone;

		// Token: 0x04000E2F RID: 3631
		private string _FileName;

		// Token: 0x04000E30 RID: 3632
		private string _Comment;

		// Token: 0x04000E31 RID: 3633
		private int _Crc32;

		// Token: 0x04000E32 RID: 3634
		internal static readonly DateTime _unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

		// Token: 0x04000E33 RID: 3635
		internal static readonly Encoding iso8859dash1 = Encoding.GetEncoding("iso-8859-1");
	}
}
