using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x02000301 RID: 769
	public class ZlibStream : Stream
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x0001248E File Offset: 0x0001068E
		public ZlibStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0001249A File Offset: 0x0001069A
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x000124A6 File Offset: 0x000106A6
		public ZlibStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x000124B2 File Offset: 0x000106B2
		public ZlibStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.ZLIB, leaveOpen);
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x000124CF File Offset: 0x000106CF
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x000124DC File Offset: 0x000106DC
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
					throw new ObjectDisposedException("ZlibStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00012500 File Offset: 0x00010700
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x000643EC File Offset: 0x000625EC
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
					throw new ObjectDisposedException("ZlibStream");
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

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x0001250D File Offset: 0x0001070D
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0001251F File Offset: 0x0001071F
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00064464 File Offset: 0x00062664
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (!this._disposed)
				{
					if (disposing && this._baseStream != null)
					{
						this._baseStream.Close();
					}
					this._disposed = true;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00012531 File Offset: 0x00010731
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x00008FA5 File Offset: 0x000071A5
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x00012559 File Offset: 0x00010759
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("ZlibStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x00012581 File Offset: 0x00010781
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x0000565D File Offset: 0x0000385D
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x000644BC File Offset: 0x000626BC
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x0000565D File Offset: 0x0000385D
		public override long Position
		{
			get
			{
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Writer)
				{
					return this._baseStream._z.TotalBytesOut;
				}
				if (this._baseStream._streamMode == ZlibBaseStream.StreamMode.Reader)
				{
					return this._baseStream._z.TotalBytesIn;
				}
				return 0L;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x000125A4 File Offset: 0x000107A4
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0000565D File Offset: 0x0000385D
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0000565D File Offset: 0x0000385D
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x000125CA File Offset: 0x000107CA
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("ZlibStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x00064510 File Offset: 0x00062710
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x00064564 File Offset: 0x00062764
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x000645B8 File Offset: 0x000627B8
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x0600146B RID: 5227 RVA: 0x00064604 File Offset: 0x00062804
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new ZlibStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000F14 RID: 3860
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000F15 RID: 3861
		private bool _disposed;
	}
}
