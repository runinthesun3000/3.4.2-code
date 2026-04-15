using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x020002FF RID: 767
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public sealed class ZlibCodec
	{
		// Token: 0x0600143B RID: 5179 RVA: 0x000122A3 File Offset: 0x000104A3
		public ZlibCodec()
		{
		}

		// Token: 0x0600143C RID: 5180 RVA: 0x000640F4 File Offset: 0x000622F4
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				int num = this.InitializeDeflate();
				if (num != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				int num2 = this.InitializeInflate();
				if (num2 != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x000122BA File Offset: 0x000104BA
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x0600143E RID: 5182 RVA: 0x000122C2 File Offset: 0x000104C2
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x0600143F RID: 5183 RVA: 0x000122D0 File Offset: 0x000104D0
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x000122DF File Offset: 0x000104DF
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x000122F0 File Offset: 0x000104F0
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x06001442 RID: 5186 RVA: 0x00012328 File Offset: 0x00010528
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x06001443 RID: 5187 RVA: 0x00064168 File Offset: 0x00062368
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int num = this.istate.End();
			this.istate = null;
			return num;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x0001234C File Offset: 0x0001054C
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0001236F File Offset: 0x0001056F
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001446 RID: 5190 RVA: 0x00012378 File Offset: 0x00010578
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001447 RID: 5191 RVA: 0x00012388 File Offset: 0x00010588
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x06001448 RID: 5192 RVA: 0x00012398 File Offset: 0x00010598
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x06001449 RID: 5193 RVA: 0x000123AF File Offset: 0x000105AF
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x000641A0 File Offset: 0x000623A0
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x000123C6 File Offset: 0x000105C6
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x000123EA File Offset: 0x000105EA
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x0001240A File Offset: 0x0001060A
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x0001242D File Offset: 0x0001062D
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x0600144F RID: 5199 RVA: 0x00012452 File Offset: 0x00010652
		public int SetDictionary(byte[] dictionary)
		{
			if (this.istate != null)
			{
				return this.istate.SetDictionary(dictionary);
			}
			if (this.dstate != null)
			{
				return this.dstate.SetDictionary(dictionary);
			}
			throw new ZlibException("No Inflate or Deflate state!");
		}

		// Token: 0x06001450 RID: 5200 RVA: 0x000641F8 File Offset: 0x000623F8
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num == 0)
			{
				return;
			}
			if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
			{
				throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
			}
			Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
			this.NextOut += num;
			this.dstate.nextPending += num;
			this.TotalBytesOut += (long)num;
			this.AvailableBytesOut -= num;
			this.dstate.pendingCount -= num;
			if (this.dstate.pendingCount == 0)
			{
				this.dstate.nextPending = 0;
			}
		}

		// Token: 0x06001451 RID: 5201 RVA: 0x00064358 File Offset: 0x00062558
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.AvailableBytesIn -= num;
			if (this.dstate.WantRfc1950HeaderBytes)
			{
				this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
			}
			Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
			this.NextIn += num;
			this.TotalBytesIn += (long)num;
			return num;
		}

		// Token: 0x04000EFB RID: 3835
		public byte[] InputBuffer;

		// Token: 0x04000EFC RID: 3836
		public int NextIn;

		// Token: 0x04000EFD RID: 3837
		public int AvailableBytesIn;

		// Token: 0x04000EFE RID: 3838
		public long TotalBytesIn;

		// Token: 0x04000EFF RID: 3839
		public byte[] OutputBuffer;

		// Token: 0x04000F00 RID: 3840
		public int NextOut;

		// Token: 0x04000F01 RID: 3841
		public int AvailableBytesOut;

		// Token: 0x04000F02 RID: 3842
		public long TotalBytesOut;

		// Token: 0x04000F03 RID: 3843
		public string Message;

		// Token: 0x04000F04 RID: 3844
		internal DeflateManager dstate;

		// Token: 0x04000F05 RID: 3845
		internal InflateManager istate;

		// Token: 0x04000F06 RID: 3846
		internal uint _Adler32;

		// Token: 0x04000F07 RID: 3847
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x04000F08 RID: 3848
		public int WindowBits = 15;

		// Token: 0x04000F09 RID: 3849
		public CompressionStrategy Strategy;
	}
}
