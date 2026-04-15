using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200005D RID: 93
	public class BitStream : IDisposable
	{
		// Token: 0x06000339 RID: 825 RVA: 0x0000733F File Offset: 0x0000553F
		public BitStream(int capacity)
		{
			this.isReading = false;
			this._buffer = new Buffer(capacity);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00007368 File Offset: 0x00005568
		public BitStream(byte[] data)
		{
			this.isReading = true;
			this._buffer = new Buffer(data, false);
			this._buffer.Reset();
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000739D File Offset: 0x0000559D
		public BitStream(Buffer buffer, bool write)
		{
			this.isReading = !write;
			this._buffer = buffer;
			this._bufferStart = buffer.Length;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000073D0 File Offset: 0x000055D0
		// (set) Token: 0x0600033D RID: 829 RVA: 0x000073D8 File Offset: 0x000055D8
		public bool isReading { get; private set; }

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000073E1 File Offset: 0x000055E1
		public bool isWriting
		{
			get
			{
				return !this.isReading;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600033F RID: 831 RVA: 0x000073EC File Offset: 0x000055EC
		public bool DataAvailable
		{
			get
			{
				return this._buffer.Length < this._buffer.Capacity;
			}
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0001E8E8 File Offset: 0x0001CAE8
		public Buffer Slice()
		{
			if (this.isWriting)
			{
				int bufferStart = this._bufferStart;
				this._bufferStart = this._buffer.Length;
				return this._buffer.Slice(bufferStart, this._buffer.Length, true);
			}
			throw new Exception("Can't call to buffer when writing");
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00007406 File Offset: 0x00005606
		public void Reset()
		{
			this._buffer.Reset();
			this._bufferStart = this._buffer.Length;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0001E93C File Offset: 0x0001CB3C
		public int Reserve()
		{
			if (this.isWriting)
			{
				int length = this._buffer.Length;
				this._buffer.WriteByte(0);
				return length;
			}
			throw new Exception("Can't reserve space while reading");
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00007424 File Offset: 0x00005624
		public void Poke(int index, byte data)
		{
			if (this.isWriting)
			{
				this._buffer[index] = data;
				return;
			}
			throw new Exception("Can't poke while reading");
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00007449 File Offset: 0x00005649
		public void ResetBoolFlag()
		{
			this._bitIndex = -1;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0001E978 File Offset: 0x0001CB78
		public void Serialize(ref bool data)
		{
			if (this.isReading)
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.ReadByte();
					this._bitShift = 0;
				}
				byte b = this._buffer[this._bitIndex];
				int num = 1 << this._bitShift;
				data = ((int)b & num) != 0;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
			else
			{
				if (this._bitIndex == -1)
				{
					this._bitIndex = this._buffer.Length;
					this._buffer.WriteByte(0);
					this._bitShift = 0;
				}
				byte b2 = this._buffer[this._bitIndex];
				if (data)
				{
					b2 |= (byte)(1 << this._bitShift);
				}
				this._buffer[this._bitIndex] = b2;
				this._bitShift++;
				if (this._bitShift == 8)
				{
					this._bitIndex = -1;
				}
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00007452 File Offset: 0x00005652
		public void Serialize(ref byte data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadByte();
			}
			else
			{
				this._buffer.WriteByte(data);
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0000747E File Offset: 0x0000567E
		public void Serialize(ref SafeInt data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000074BC File Offset: 0x000056BC
		public void Serialize(ref SafeFloat data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001EA9C File Offset: 0x0001CC9C
		public void Serialize(ref byte[] data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				ArraySegment<byte> arraySegment = this._buffer.ReadBytes(num);
				data = new byte[num];
				Array.Copy(arraySegment.Array, arraySegment.Offset, data, 0, num);
			}
			else
			{
				int num2 = data.Length;
				if (num2 >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + num2);
				}
				if (num2 >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)num2);
				}
				else
				{
					this._buffer.WriteByte((byte)num2);
				}
				this._buffer.WriteBytes(data);
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001EB78 File Offset: 0x0001CD78
		public void Serialize(ref Buffer data)
		{
			if (this.isReading)
			{
				int num = (int)this._buffer.ReadByte();
				if (num == 255)
				{
					num = (int)this._buffer.ReadUInt16LE();
				}
				data = new Buffer(this._buffer.ReadBytes(num), false);
			}
			else
			{
				int length = data.Length;
				if (length >= 65535)
				{
					throw new ArgumentException("Byte array too large for bitstream " + length);
				}
				if (length >= 255)
				{
					this._buffer.WriteByte(byte.MaxValue);
					this._buffer.WriteUInt16LE((ushort)length);
				}
				else
				{
					this._buffer.WriteByte((byte)length);
				}
				this._buffer.WriteBuffer(data);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000074FA File Offset: 0x000056FA
		public void Serialize(ref ushort data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt16LE();
			}
			else
			{
				this._buffer.WriteUInt16LE(data);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00007526 File Offset: 0x00005726
		public void Serialize(ref short data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt16LE();
			}
			else
			{
				this._buffer.WriteInt16LE(data);
			}
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00007552 File Offset: 0x00005752
		public void Serialize(ref uint data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt32LE();
			}
			else
			{
				this._buffer.WriteUInt32LE(data);
			}
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0000757E File Offset: 0x0000577E
		public void Serialize(ref int data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt32LE();
			}
			else
			{
				this._buffer.WriteInt32LE(data);
			}
		}

		// Token: 0x0600034F RID: 847 RVA: 0x000075AA File Offset: 0x000057AA
		public void Serialize(ref ulong data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadUInt64LE();
			}
			else
			{
				this._buffer.WriteUInt64LE(data);
			}
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000075D6 File Offset: 0x000057D6
		public void Serialize(ref long data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadInt64LE();
			}
			else
			{
				this._buffer.WriteInt64LE(data);
			}
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00007602 File Offset: 0x00005802
		public void Serialize(ref float data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadFloatLE();
			}
			else
			{
				this._buffer.WriteFloatLE(data);
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0000762E File Offset: 0x0000582E
		public void Serialize(ref double data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadDoubleLE();
			}
			else
			{
				this._buffer.WriteDoubleLE(data);
			}
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0000765A File Offset: 0x0000585A
		public void Serialize(ref string data)
		{
			if (this.isReading)
			{
				data = this._buffer.ReadString();
			}
			else
			{
				this._buffer.WriteString(data);
			}
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00007686 File Offset: 0x00005886
		public void Serialize(ref Vector2 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x000076A0 File Offset: 0x000058A0
		public void Serialize(ref Vector3 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x000076C6 File Offset: 0x000058C6
		public void Serialize(ref Vector4 data)
		{
			this.Serialize(ref data.x);
			this.Serialize(ref data.y);
			this.Serialize(ref data.z);
			this.Serialize(ref data.w);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0001EC3C File Offset: 0x0001CE3C
		public void Serialize(ref Quaternion data)
		{
			if (this.isReading)
			{
				Vector3 vector = default(Vector3);
				this.Serialize(ref vector);
				data = Quaternion.Euler(vector);
			}
			else
			{
				Vector3 eulerAngles = data.eulerAngles;
				this.Serialize(ref eulerAngles);
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Dispose()
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0001EC88 File Offset: 0x0001CE88
		public void SerializeFixed8(ref float value, int bits)
		{
			if (this.isReading)
			{
				byte b = this._buffer.ReadByte();
				value = Fixed.FromFixed8(b, bits);
			}
			else
			{
				byte b2 = Fixed.ToFixed8(value, bits);
				this._buffer.WriteByte(b2);
			}
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0001ECD0 File Offset: 0x0001CED0
		public void SerializeFixed16(ref float value, int bits)
		{
			if (this.isReading)
			{
				short num = this._buffer.ReadInt16LE();
				value = Fixed.FromFixed16(num, bits);
			}
			else
			{
				short num2 = Fixed.ToFixed16(value, bits);
				this._buffer.WriteInt16LE(num2);
			}
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0001ED18 File Offset: 0x0001CF18
		public void SerializeUInt24(ref uint value)
		{
			if (this.isReading)
			{
				value = 0U;
				value += (uint)((uint)this._buffer.ReadByte() << 16);
				value += (uint)((uint)this._buffer.ReadByte() << 8);
				value += (uint)this._buffer.ReadByte();
			}
			else
			{
				if (value > 16777215U)
				{
					throw new Exception("uint too big to store in 24-bits");
				}
				uint num = (value & 16711680U) >> 16;
				this._buffer.WriteByte((byte)num);
				num = (value & 65280U) >> 8;
				this._buffer.WriteByte((byte)num);
				num = value & 255U;
				this._buffer.WriteByte((byte)num);
			}
		}

		// Token: 0x04000270 RID: 624
		private Buffer _buffer;

		// Token: 0x04000271 RID: 625
		private int _bufferStart;

		// Token: 0x04000272 RID: 626
		private int _bitIndex = -1;

		// Token: 0x04000273 RID: 627
		private int _bitShift = -1;
	}
}
