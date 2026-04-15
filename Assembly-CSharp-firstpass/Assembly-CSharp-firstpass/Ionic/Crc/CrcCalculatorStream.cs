using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x020002E3 RID: 739
	public class CrcCalculatorStream : Stream, IDisposable
	{
		// Token: 0x06001369 RID: 4969 RVA: 0x00011AAA File Offset: 0x0000FCAA
		public CrcCalculatorStream(Stream stream)
			: this(true, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00011ABA File Offset: 0x0000FCBA
		public CrcCalculatorStream(Stream stream, bool leaveOpen)
			: this(leaveOpen, CrcCalculatorStream.UnsetLengthLimit, stream, null)
		{
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00011ACA File Offset: 0x0000FCCA
		public CrcCalculatorStream(Stream stream, long length)
			: this(true, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00011AE9 File Offset: 0x0000FCE9
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen)
			: this(leaveOpen, length, stream, null)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00011B08 File Offset: 0x0000FD08
		public CrcCalculatorStream(Stream stream, long length, bool leaveOpen, CRC32 crc32)
			: this(leaveOpen, length, stream, crc32)
		{
			if (length < 0L)
			{
				throw new ArgumentException("length");
			}
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00011B28 File Offset: 0x0000FD28
		private CrcCalculatorStream(bool leaveOpen, long length, Stream stream, CRC32 crc32)
		{
			this._innerStream = stream;
			this._Crc32 = crc32 ?? new CRC32();
			this._lengthLimit = length;
			this._leaveOpen = leaveOpen;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00011B6C File Offset: 0x0000FD6C
		void IDisposable.Dispose()
		{
			this.Close();
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001371 RID: 4977 RVA: 0x00011B74 File Offset: 0x0000FD74
		public long TotalBytesSlurped
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00011B81 File Offset: 0x0000FD81
		public int Crc
		{
			get
			{
				return this._Crc32.Crc32Result;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001373 RID: 4979 RVA: 0x00011B8E File Offset: 0x0000FD8E
		// (set) Token: 0x06001374 RID: 4980 RVA: 0x00011B96 File Offset: 0x0000FD96
		public bool LeaveOpen
		{
			get
			{
				return this._leaveOpen;
			}
			set
			{
				this._leaveOpen = value;
			}
		}

		// Token: 0x06001375 RID: 4981 RVA: 0x0005C32C File Offset: 0x0005A52C
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = count;
			if (this._lengthLimit != CrcCalculatorStream.UnsetLengthLimit)
			{
				if (this._Crc32.TotalBytesRead >= this._lengthLimit)
				{
					return 0;
				}
				long num2 = this._lengthLimit - this._Crc32.TotalBytesRead;
				if (num2 < (long)count)
				{
					num = (int)num2;
				}
			}
			int num3 = this._innerStream.Read(buffer, offset, num);
			if (num3 > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, num3);
			}
			return num3;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00011B9F File Offset: 0x0000FD9F
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this._Crc32.SlurpBlock(buffer, offset, count);
			}
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x00011BC4 File Offset: 0x0000FDC4
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x00008FA5 File Offset: 0x000071A5
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x00011BD1 File Offset: 0x0000FDD1
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00011BDE File Offset: 0x0000FDDE
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00011BEB File Offset: 0x0000FDEB
		public override long Length
		{
			get
			{
				if (this._lengthLimit == CrcCalculatorStream.UnsetLengthLimit)
				{
					return this._innerStream.Length;
				}
				return this._lengthLimit;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x00011B74 File Offset: 0x0000FD74
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x0000565D File Offset: 0x0000385D
		public override long Position
		{
			get
			{
				return this._Crc32.TotalBytesRead;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600137E RID: 4990 RVA: 0x0000565D File Offset: 0x0000385D
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600137F RID: 4991 RVA: 0x0000565D File Offset: 0x0000385D
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06001380 RID: 4992 RVA: 0x00011C0F File Offset: 0x0000FE0F
		public override void Close()
		{
			base.Close();
			if (!this._leaveOpen)
			{
				this._innerStream.Close();
			}
		}

		// Token: 0x04000DC9 RID: 3529
		private static readonly long UnsetLengthLimit = -99L;

		// Token: 0x04000DCA RID: 3530
		internal Stream _innerStream;

		// Token: 0x04000DCB RID: 3531
		private CRC32 _Crc32;

		// Token: 0x04000DCC RID: 3532
		private long _lengthLimit = -99L;

		// Token: 0x04000DCD RID: 3533
		private bool _leaveOpen;
	}
}
