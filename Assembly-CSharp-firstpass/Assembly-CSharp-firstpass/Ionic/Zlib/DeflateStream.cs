using System;
using System.IO;

namespace Ionic.Zlib
{
	// Token: 0x020002E9 RID: 745
	public class DeflateStream : Stream
	{
		// Token: 0x060013B1 RID: 5041 RVA: 0x00011CEE File Offset: 0x0000FEEE
		public DeflateStream(Stream stream, CompressionMode mode)
			: this(stream, mode, CompressionLevel.Default, false)
		{
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x00011CFA File Offset: 0x0000FEFA
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level)
			: this(stream, mode, level, false)
		{
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x00011D06 File Offset: 0x0000FF06
		public DeflateStream(Stream stream, CompressionMode mode, bool leaveOpen)
			: this(stream, mode, CompressionLevel.Default, leaveOpen)
		{
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x00011D12 File Offset: 0x0000FF12
		public DeflateStream(Stream stream, CompressionMode mode, CompressionLevel level, bool leaveOpen)
		{
			this._innerStream = stream;
			this._baseStream = new ZlibBaseStream(stream, mode, level, ZlibStreamFlavor.DEFLATE, leaveOpen);
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060013B5 RID: 5045 RVA: 0x00011D36 File Offset: 0x0000FF36
		// (set) Token: 0x060013B6 RID: 5046 RVA: 0x00011D43 File Offset: 0x0000FF43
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
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream._flushMode = value;
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060013B7 RID: 5047 RVA: 0x00011D67 File Offset: 0x0000FF67
		// (set) Token: 0x060013B8 RID: 5048 RVA: 0x0005EB48 File Offset: 0x0005CD48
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
					throw new ObjectDisposedException("DeflateStream");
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

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x00011D74 File Offset: 0x0000FF74
		// (set) Token: 0x060013BA RID: 5050 RVA: 0x00011D81 File Offset: 0x0000FF81
		public CompressionStrategy Strategy
		{
			get
			{
				return this._baseStream.Strategy;
			}
			set
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				this._baseStream.Strategy = value;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x00011DA5 File Offset: 0x0000FFA5
		public virtual long TotalIn
		{
			get
			{
				return this._baseStream._z.TotalBytesIn;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x00011DB7 File Offset: 0x0000FFB7
		public virtual long TotalOut
		{
			get
			{
				return this._baseStream._z.TotalBytesOut;
			}
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0005EBC0 File Offset: 0x0005CDC0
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x00011DC9 File Offset: 0x0000FFC9
		public override bool CanRead
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanRead;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x00008FA5 File Offset: 0x000071A5
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x00011DF1 File Offset: 0x0000FFF1
		public override bool CanWrite
		{
			get
			{
				if (this._disposed)
				{
					throw new ObjectDisposedException("DeflateStream");
				}
				return this._baseStream._stream.CanWrite;
			}
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x00011E19 File Offset: 0x00010019
		public override void Flush()
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Flush();
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Length
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x0005EC18 File Offset: 0x0005CE18
		// (set) Token: 0x060013C4 RID: 5060 RVA: 0x0000AF02 File Offset: 0x00009102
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
				throw new NotImplementedException();
			}
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x00011E3C File Offset: 0x0001003C
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			return this._baseStream.Read(buffer, offset, count);
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0000AF02 File Offset: 0x00009102
		public override void SetLength(long value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x00011E62 File Offset: 0x00010062
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._disposed)
			{
				throw new ObjectDisposedException("DeflateStream");
			}
			this._baseStream.Write(buffer, offset, count);
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0005EC6C File Offset: 0x0005CE6C
		public static byte[] CompressString(string s)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressString(s, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0005ECC0 File Offset: 0x0005CEC0
		public static byte[] CompressBuffer(byte[] b)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Compress, CompressionLevel.BestCompression);
				ZlibBaseStream.CompressBuffer(b, stream);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0005ED14 File Offset: 0x0005CF14
		public static string UncompressString(byte[] compressed)
		{
			string text;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				text = ZlibBaseStream.UncompressString(compressed, stream);
			}
			return text;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0005ED60 File Offset: 0x0005CF60
		public static byte[] UncompressBuffer(byte[] compressed)
		{
			byte[] array;
			using (MemoryStream memoryStream = new MemoryStream(compressed))
			{
				Stream stream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				array = ZlibBaseStream.UncompressBuffer(compressed, stream);
			}
			return array;
		}

		// Token: 0x04000E27 RID: 3623
		internal ZlibBaseStream _baseStream;

		// Token: 0x04000E28 RID: 3624
		internal Stream _innerStream;

		// Token: 0x04000E29 RID: 3625
		private bool _disposed;
	}
}
