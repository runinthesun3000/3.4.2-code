using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Ionic.Crc;

namespace Ionic.Zlib
{
	// Token: 0x020002FD RID: 765
	internal class ZlibBaseStream : Stream
	{
		// Token: 0x06001422 RID: 5154 RVA: 0x000633C8 File Offset: 0x000615C8
		public ZlibBaseStream(Stream stream, CompressionMode compressionMode, CompressionLevel level, ZlibStreamFlavor flavor, bool leaveOpen)
		{
			this._flushMode = FlushType.None;
			this._stream = stream;
			this._leaveOpen = leaveOpen;
			this._compressionMode = compressionMode;
			this._flavor = flavor;
			this._level = level;
			if (flavor == ZlibStreamFlavor.GZIP)
			{
				this.crc = new CRC32();
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x000121CE File Offset: 0x000103CE
		internal int Crc32
		{
			get
			{
				if (this.crc == null)
				{
					return 0;
				}
				return this.crc.Crc32Result;
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x000121E8 File Offset: 0x000103E8
		protected internal bool _wantCompress
		{
			get
			{
				return this._compressionMode == CompressionMode.Compress;
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x0006343C File Offset: 0x0006163C
		private ZlibCodec z
		{
			get
			{
				if (this._z == null)
				{
					bool flag = this._flavor == ZlibStreamFlavor.ZLIB;
					this._z = new ZlibCodec();
					if (this._compressionMode == CompressionMode.Decompress)
					{
						this._z.InitializeInflate(flag);
					}
					else
					{
						this._z.Strategy = this.Strategy;
						this._z.InitializeDeflate(this._level, flag);
					}
				}
				return this._z;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x000121F3 File Offset: 0x000103F3
		private byte[] workingBuffer
		{
			get
			{
				if (this._workingBuffer == null)
				{
					this._workingBuffer = new byte[this._bufferSize];
				}
				return this._workingBuffer;
			}
		}

		// Token: 0x06001427 RID: 5159 RVA: 0x000634B8 File Offset: 0x000616B8
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, count);
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				this._streamMode = ZlibBaseStream.StreamMode.Writer;
			}
			else if (this._streamMode != ZlibBaseStream.StreamMode.Writer)
			{
				throw new ZlibException("Cannot Write after Reading.");
			}
			if (count == 0)
			{
				return;
			}
			this.z.InputBuffer = buffer;
			this._z.NextIn = offset;
			this._z.AvailableBytesIn = count;
			for (;;)
			{
				this._z.OutputBuffer = this.workingBuffer;
				this._z.NextOut = 0;
				this._z.AvailableBytesOut = this._workingBuffer.Length;
				int num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (num != 0 && num != 1)
				{
					break;
				}
				this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
				bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
				if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
				{
					flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
				}
				if (flag)
				{
					return;
				}
			}
			throw new ZlibException(((!this._wantCompress) ? "in" : "de") + "flating: " + this._z.Message);
		}

		// Token: 0x06001428 RID: 5160 RVA: 0x00063670 File Offset: 0x00061870
		private void finish()
		{
			if (this._z == null)
			{
				return;
			}
			if (this._streamMode == ZlibBaseStream.StreamMode.Writer)
			{
				int num;
				for (;;)
				{
					this._z.OutputBuffer = this.workingBuffer;
					this._z.NextOut = 0;
					this._z.AvailableBytesOut = this._workingBuffer.Length;
					num = ((!this._wantCompress) ? this._z.Inflate(FlushType.Finish) : this._z.Deflate(FlushType.Finish));
					if (num != 1 && num != 0)
					{
						break;
					}
					if (this._workingBuffer.Length - this._z.AvailableBytesOut > 0)
					{
						this._stream.Write(this._workingBuffer, 0, this._workingBuffer.Length - this._z.AvailableBytesOut);
					}
					bool flag = this._z.AvailableBytesIn == 0 && this._z.AvailableBytesOut != 0;
					if (this._flavor == ZlibStreamFlavor.GZIP && !this._wantCompress)
					{
						flag = this._z.AvailableBytesIn == 8 && this._z.AvailableBytesOut != 0;
					}
					if (flag)
					{
						goto Block_12;
					}
				}
				string text = ((!this._wantCompress) ? "in" : "de") + "flating";
				if (this._z.Message == null)
				{
					throw new ZlibException(string.Format("{0}: (rc = {1})", text, num));
				}
				throw new ZlibException(text + ": " + this._z.Message);
				Block_12:
				this.Flush();
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					if (!this._wantCompress)
					{
						throw new ZlibException("Writing with decompression is not supported.");
					}
					int crc32Result = this.crc.Crc32Result;
					this._stream.Write(BitConverter.GetBytes(crc32Result), 0, 4);
					int num2 = (int)(this.crc.TotalBytesRead & (long)((ulong)(-1)));
					this._stream.Write(BitConverter.GetBytes(num2), 0, 4);
				}
			}
			else if (this._streamMode == ZlibBaseStream.StreamMode.Reader && this._flavor == ZlibStreamFlavor.GZIP)
			{
				if (this._wantCompress)
				{
					throw new ZlibException("Reading with compression is not supported.");
				}
				if (this._z.TotalBytesOut == 0L)
				{
					return;
				}
				byte[] array = new byte[8];
				if (this._z.AvailableBytesIn < 8)
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, this._z.AvailableBytesIn);
					int num3 = 8 - this._z.AvailableBytesIn;
					int num4 = this._stream.Read(array, this._z.AvailableBytesIn, num3);
					if (num3 != num4)
					{
						throw new ZlibException(string.Format("Missing or incomplete GZIP trailer. Expected 8 bytes, got {0}.", this._z.AvailableBytesIn + num4));
					}
				}
				else
				{
					Array.Copy(this._z.InputBuffer, this._z.NextIn, array, 0, array.Length);
				}
				int num5 = BitConverter.ToInt32(array, 0);
				int crc32Result2 = this.crc.Crc32Result;
				int num6 = BitConverter.ToInt32(array, 4);
				int num7 = (int)(this._z.TotalBytesOut & (long)((ulong)(-1)));
				if (crc32Result2 != num5)
				{
					throw new ZlibException(string.Format("Bad CRC32 in GZIP trailer. (actual({0:X8})!=expected({1:X8}))", crc32Result2, num5));
				}
				if (num7 != num6)
				{
					throw new ZlibException(string.Format("Bad size in GZIP trailer. (actual({0})!=expected({1}))", num7, num6));
				}
			}
		}

		// Token: 0x06001429 RID: 5161 RVA: 0x00012217 File Offset: 0x00010417
		private void end()
		{
			if (this.z == null)
			{
				return;
			}
			if (this._wantCompress)
			{
				this._z.EndDeflate();
			}
			else
			{
				this._z.EndInflate();
			}
			this._z = null;
		}

		// Token: 0x0600142A RID: 5162 RVA: 0x00063A14 File Offset: 0x00061C14
		public override void Close()
		{
			if (this._stream == null)
			{
				return;
			}
			try
			{
				this.finish();
			}
			finally
			{
				this.end();
				if (!this._leaveOpen)
				{
					this._stream.Close();
				}
				this._stream = null;
			}
		}

		// Token: 0x0600142B RID: 5163 RVA: 0x00012254 File Offset: 0x00010454
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x0600142C RID: 5164 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00012261 File Offset: 0x00010461
		public override void SetLength(long value)
		{
			this._stream.SetLength(value);
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x00063A6C File Offset: 0x00061C6C
		private string ReadZeroTerminatedString()
		{
			List<byte> list = new List<byte>();
			bool flag = false;
			for (;;)
			{
				int num = this._stream.Read(this._buf1, 0, 1);
				if (num != 1)
				{
					break;
				}
				if (this._buf1[0] == 0)
				{
					flag = true;
				}
				else
				{
					list.Add(this._buf1[0]);
				}
				if (flag)
				{
					goto Block_3;
				}
			}
			throw new ZlibException("Unexpected EOF reading GZIP header.");
			Block_3:
			byte[] array = list.ToArray();
			return GZipStream.iso8859dash1.GetString(array, 0, array.Length);
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x00063AE8 File Offset: 0x00061CE8
		private int _ReadAndValidateGzipHeader()
		{
			int num = 0;
			byte[] array = new byte[10];
			int num2 = this._stream.Read(array, 0, array.Length);
			if (num2 == 0)
			{
				return 0;
			}
			if (num2 != 10)
			{
				throw new ZlibException("Not a valid GZIP stream.");
			}
			if (array[0] != 31 || array[1] != 139 || array[2] != 8)
			{
				throw new ZlibException("Bad GZIP header.");
			}
			int num3 = BitConverter.ToInt32(array, 4);
			this._GzipMtime = GZipStream._unixEpoch.AddSeconds((double)num3);
			num += num2;
			if ((array[3] & 4) == 4)
			{
				num2 = this._stream.Read(array, 0, 2);
				num += num2;
				short num4 = (short)((int)array[0] + (int)array[1] * 256);
				byte[] array2 = new byte[(int)num4];
				num2 = this._stream.Read(array2, 0, array2.Length);
				if (num2 != (int)num4)
				{
					throw new ZlibException("Unexpected end-of-file reading GZIP header.");
				}
				num += num2;
			}
			if ((array[3] & 8) == 8)
			{
				this._GzipFileName = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 16) == 16)
			{
				this._GzipComment = this.ReadZeroTerminatedString();
			}
			if ((array[3] & 2) == 2)
			{
				this.Read(this._buf1, 0, 1);
			}
			return num;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x00063C24 File Offset: 0x00061E24
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this._streamMode == ZlibBaseStream.StreamMode.Undefined)
			{
				if (!this._stream.CanRead)
				{
					throw new ZlibException("The stream is not readable.");
				}
				this._streamMode = ZlibBaseStream.StreamMode.Reader;
				this.z.AvailableBytesIn = 0;
				if (this._flavor == ZlibStreamFlavor.GZIP)
				{
					this._gzipHeaderByteCount = this._ReadAndValidateGzipHeader();
					if (this._gzipHeaderByteCount == 0)
					{
						return 0;
					}
				}
			}
			if (this._streamMode != ZlibBaseStream.StreamMode.Reader)
			{
				throw new ZlibException("Cannot Read after Writing.");
			}
			if (count == 0)
			{
				return 0;
			}
			if (this.nomoreinput && this._wantCompress)
			{
				return 0;
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (offset < buffer.GetLowerBound(0))
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.GetLength(0))
			{
				throw new ArgumentOutOfRangeException("count");
			}
			this._z.OutputBuffer = buffer;
			this._z.NextOut = offset;
			this._z.AvailableBytesOut = count;
			this._z.InputBuffer = this.workingBuffer;
			int num;
			for (;;)
			{
				if (this._z.AvailableBytesIn == 0 && !this.nomoreinput)
				{
					this._z.NextIn = 0;
					this._z.AvailableBytesIn = this._stream.Read(this._workingBuffer, 0, this._workingBuffer.Length);
					if (this._z.AvailableBytesIn == 0)
					{
						this.nomoreinput = true;
					}
				}
				num = ((!this._wantCompress) ? this._z.Inflate(this._flushMode) : this._z.Deflate(this._flushMode));
				if (this.nomoreinput && num == -5)
				{
					break;
				}
				if (num != 0 && num != 1)
				{
					goto Block_20;
				}
				if ((this.nomoreinput || num == 1) && this._z.AvailableBytesOut == count)
				{
					goto Block_23;
				}
				if (this._z.AvailableBytesOut <= 0 || this.nomoreinput || num != 0)
				{
					goto IL_0263;
				}
			}
			return 0;
			Block_20:
			throw new ZlibException(string.Format("{0}flating:  rc={1}  msg={2}", (!this._wantCompress) ? "in" : "de", num, this._z.Message));
			Block_23:
			IL_0263:
			if (this._z.AvailableBytesOut > 0)
			{
				if (num != 0 || this._z.AvailableBytesIn == 0)
				{
				}
				if (this.nomoreinput && this._wantCompress)
				{
					num = this._z.Deflate(FlushType.Finish);
					if (num != 0 && num != 1)
					{
						throw new ZlibException(string.Format("Deflating:  rc={0}  msg={1}", num, this._z.Message));
					}
				}
			}
			num = count - this._z.AvailableBytesOut;
			if (this.crc != null)
			{
				this.crc.SlurpBlock(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06001431 RID: 5169 RVA: 0x0001226F File Offset: 0x0001046F
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x0001227C File Offset: 0x0001047C
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001433 RID: 5171 RVA: 0x00012289 File Offset: 0x00010489
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06001434 RID: 5172 RVA: 0x00012296 File Offset: 0x00010496
		public override long Length
		{
			get
			{
				return this._stream.Length;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06001435 RID: 5173 RVA: 0x0000AF02 File Offset: 0x00009102
		// (set) Token: 0x06001436 RID: 5174 RVA: 0x0000AF02 File Offset: 0x00009102
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00063F34 File Offset: 0x00062134
		public static void CompressString(string s, Stream compressor)
		{
			byte[] bytes = Encoding.UTF8.GetBytes(s);
			try
			{
				compressor.Write(bytes, 0, bytes.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00063F7C File Offset: 0x0006217C
		public static void CompressBuffer(byte[] b, Stream compressor)
		{
			try
			{
				compressor.Write(b, 0, b.Length);
			}
			finally
			{
				if (compressor != null)
				{
					((IDisposable)compressor).Dispose();
				}
			}
		}

		// Token: 0x06001439 RID: 5177 RVA: 0x00063FB8 File Offset: 0x000621B8
		public static string UncompressString(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			Encoding utf = Encoding.UTF8;
			string text;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				memoryStream.Seek(0L, SeekOrigin.Begin);
				StreamReader streamReader = new StreamReader(memoryStream, utf);
				text = streamReader.ReadToEnd();
			}
			return text;
		}

		// Token: 0x0600143A RID: 5178 RVA: 0x00064064 File Offset: 0x00062264
		public static byte[] UncompressBuffer(byte[] compressed, Stream decompressor)
		{
			byte[] array = new byte[1024];
			byte[] array2;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				try
				{
					int num;
					while ((num = decompressor.Read(array, 0, array.Length)) != 0)
					{
						memoryStream.Write(array, 0, num);
					}
				}
				finally
				{
					if (decompressor != null)
					{
						((IDisposable)decompressor).Dispose();
					}
				}
				array2 = memoryStream.ToArray();
			}
			return array2;
		}

		// Token: 0x04000EE5 RID: 3813
		protected internal ZlibCodec _z;

		// Token: 0x04000EE6 RID: 3814
		protected internal ZlibBaseStream.StreamMode _streamMode = ZlibBaseStream.StreamMode.Undefined;

		// Token: 0x04000EE7 RID: 3815
		protected internal FlushType _flushMode;

		// Token: 0x04000EE8 RID: 3816
		protected internal ZlibStreamFlavor _flavor;

		// Token: 0x04000EE9 RID: 3817
		protected internal CompressionMode _compressionMode;

		// Token: 0x04000EEA RID: 3818
		protected internal CompressionLevel _level;

		// Token: 0x04000EEB RID: 3819
		protected internal bool _leaveOpen;

		// Token: 0x04000EEC RID: 3820
		protected internal byte[] _workingBuffer;

		// Token: 0x04000EED RID: 3821
		protected internal int _bufferSize = 16384;

		// Token: 0x04000EEE RID: 3822
		protected internal byte[] _buf1 = new byte[1];

		// Token: 0x04000EEF RID: 3823
		protected internal Stream _stream;

		// Token: 0x04000EF0 RID: 3824
		protected internal CompressionStrategy Strategy;

		// Token: 0x04000EF1 RID: 3825
		private CRC32 crc;

		// Token: 0x04000EF2 RID: 3826
		protected internal string _GzipFileName;

		// Token: 0x04000EF3 RID: 3827
		protected internal string _GzipComment;

		// Token: 0x04000EF4 RID: 3828
		protected internal DateTime _GzipMtime;

		// Token: 0x04000EF5 RID: 3829
		protected internal int _gzipHeaderByteCount;

		// Token: 0x04000EF6 RID: 3830
		private bool nomoreinput;

		// Token: 0x020002FE RID: 766
		internal enum StreamMode
		{
			// Token: 0x04000EF8 RID: 3832
			Writer,
			// Token: 0x04000EF9 RID: 3833
			Reader,
			// Token: 0x04000EFA RID: 3834
			Undefined
		}
	}
}
