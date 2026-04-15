using System;
using System.IO;

namespace Ionic.Crc
{
	// Token: 0x020002E2 RID: 738
	public class CRC32
	{
		// Token: 0x06001356 RID: 4950 RVA: 0x00011A2B File Offset: 0x0000FC2B
		public CRC32()
			: this(false)
		{
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00011A34 File Offset: 0x0000FC34
		public CRC32(bool reverseBits)
			: this(-306674912, reverseBits)
		{
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00011A42 File Offset: 0x0000FC42
		public CRC32(int polynomial, bool reverseBits)
		{
			this.reverseBits = reverseBits;
			this.dwPolynomial = (uint)polynomial;
			this.GenerateLookupTable();
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x00011A65 File Offset: 0x0000FC65
		public long TotalBytesRead
		{
			get
			{
				return this._TotalBytesRead;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x00011A6D File Offset: 0x0000FC6D
		public int Crc32Result
		{
			get
			{
				return (int)(~(int)this._register);
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00011A76 File Offset: 0x0000FC76
		public int GetCrc32(Stream input)
		{
			return this.GetCrc32AndCopy(input, null);
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x0005BE78 File Offset: 0x0005A078
		public int GetCrc32AndCopy(Stream input, Stream output)
		{
			if (input == null)
			{
				throw new Exception("The input stream must not be null.");
			}
			byte[] array = new byte[8192];
			int num = 8192;
			this._TotalBytesRead = 0L;
			int i = input.Read(array, 0, num);
			if (output != null)
			{
				output.Write(array, 0, i);
			}
			this._TotalBytesRead += (long)i;
			while (i > 0)
			{
				this.SlurpBlock(array, 0, i);
				i = input.Read(array, 0, num);
				if (output != null)
				{
					output.Write(array, 0, i);
				}
				this._TotalBytesRead += (long)i;
			}
			return (int)(~(int)this._register);
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00011A80 File Offset: 0x0000FC80
		public int ComputeCrc32(int W, byte B)
		{
			return this._InternalComputeCrc32((uint)W, B);
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00011A8A File Offset: 0x0000FC8A
		internal int _InternalComputeCrc32(uint W, byte B)
		{
			return (int)(this.crc32Table[(int)((UIntPtr)((W ^ (uint)B) & 255U))] ^ (W >> 8));
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0005BF1C File Offset: 0x0005A11C
		public void SlurpBlock(byte[] block, int offset, int count)
		{
			if (block == null)
			{
				throw new Exception("The data buffer must not be null.");
			}
			for (int i = 0; i < count; i++)
			{
				int num = offset + i;
				byte b = block[num];
				if (this.reverseBits)
				{
					uint num2 = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
				}
				else
				{
					uint num3 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num3)];
				}
			}
			this._TotalBytesRead += (long)count;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x0005BFC0 File Offset: 0x0005A1C0
		public void UpdateCRC(byte b)
		{
			if (this.reverseBits)
			{
				uint num = (this._register >> 24) ^ (uint)b;
				this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)num)];
			}
			else
			{
				uint num2 = (this._register & 255U) ^ (uint)b;
				this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)num2)];
			}
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x0005C028 File Offset: 0x0005A228
		public void UpdateCRC(byte b, int n)
		{
			while (n-- > 0)
			{
				if (this.reverseBits)
				{
					uint num = (this._register >> 24) ^ (uint)b;
					this._register = (this._register << 8) ^ this.crc32Table[(int)((UIntPtr)((num < 0U) ? (num + 256U) : num))];
				}
				else
				{
					uint num2 = (this._register & 255U) ^ (uint)b;
					this._register = (this._register >> 8) ^ this.crc32Table[(int)((UIntPtr)((num2 < 0U) ? (num2 + 256U) : num2))];
				}
			}
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0005C0C8 File Offset: 0x0005A2C8
		private static uint ReverseBits(uint data)
		{
			uint num = ((data & 1431655765U) << 1) | ((data >> 1) & 1431655765U);
			num = ((num & 858993459U) << 2) | ((num >> 2) & 858993459U);
			num = ((num & 252645135U) << 4) | ((num >> 4) & 252645135U);
			return (num << 24) | ((num & 65280U) << 8) | ((num >> 8) & 65280U) | (num >> 24);
		}

		// Token: 0x06001363 RID: 4963 RVA: 0x0005C134 File Offset: 0x0005A334
		private static byte ReverseBits(byte data)
		{
			uint num = (uint)data * 131586U;
			uint num2 = 17055760U;
			uint num3 = num & num2;
			uint num4 = (num << 2) & (num2 << 1);
			return (byte)(16781313U * (num3 + num4) >> 24);
		}

		// Token: 0x06001364 RID: 4964 RVA: 0x0005C168 File Offset: 0x0005A368
		private void GenerateLookupTable()
		{
			this.crc32Table = new uint[256];
			byte b = 0;
			do
			{
				uint num = (uint)b;
				for (byte b2 = 8; b2 > 0; b2 -= 1)
				{
					if ((num & 1U) == 1U)
					{
						num = (num >> 1) ^ this.dwPolynomial;
					}
					else
					{
						num >>= 1;
					}
				}
				if (this.reverseBits)
				{
					this.crc32Table[(int)CRC32.ReverseBits(b)] = CRC32.ReverseBits(num);
				}
				else
				{
					this.crc32Table[(int)b] = num;
				}
				b += 1;
			}
			while (b != 0);
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x0005C1F0 File Offset: 0x0005A3F0
		private uint gf2_matrix_times(uint[] matrix, uint vec)
		{
			uint num = 0U;
			int num2 = 0;
			while (vec != 0U)
			{
				if ((vec & 1U) == 1U)
				{
					num ^= matrix[num2];
				}
				vec >>= 1;
				num2++;
			}
			return num;
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x0005C228 File Offset: 0x0005A428
		private void gf2_matrix_square(uint[] square, uint[] mat)
		{
			for (int i = 0; i < 32; i++)
			{
				square[i] = this.gf2_matrix_times(mat, mat[i]);
			}
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x0005C258 File Offset: 0x0005A458
		public void Combine(int crc, int length)
		{
			uint[] array = new uint[32];
			uint[] array2 = new uint[32];
			if (length == 0)
			{
				return;
			}
			uint num = ~this._register;
			array2[0] = this.dwPolynomial;
			uint num2 = 1U;
			for (int i = 1; i < 32; i++)
			{
				array2[i] = num2;
				num2 <<= 1;
			}
			this.gf2_matrix_square(array, array2);
			this.gf2_matrix_square(array2, array);
			uint num3 = (uint)length;
			do
			{
				this.gf2_matrix_square(array, array2);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array, num);
				}
				num3 >>= 1;
				if (num3 == 0U)
				{
					break;
				}
				this.gf2_matrix_square(array2, array);
				if ((num3 & 1U) == 1U)
				{
					num = this.gf2_matrix_times(array2, num);
				}
				num3 >>= 1;
			}
			while (num3 != 0U);
			num ^= (uint)crc;
			this._register = ~num;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00011AA1 File Offset: 0x0000FCA1
		public void Reset()
		{
			this._register = uint.MaxValue;
		}

		// Token: 0x04000DC3 RID: 3523
		private const int BUFFER_SIZE = 8192;

		// Token: 0x04000DC4 RID: 3524
		private uint dwPolynomial;

		// Token: 0x04000DC5 RID: 3525
		private long _TotalBytesRead;

		// Token: 0x04000DC6 RID: 3526
		private bool reverseBits;

		// Token: 0x04000DC7 RID: 3527
		private uint[] crc32Table;

		// Token: 0x04000DC8 RID: 3528
		private uint _register = uint.MaxValue;
	}
}
