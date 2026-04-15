using System;

namespace EB
{
	// Token: 0x0200005E RID: 94
	public class Buffer
	{
		// Token: 0x0600035C RID: 860 RVA: 0x000076F8 File Offset: 0x000058F8
		public Buffer(int capacity)
		{
			this._buffer = new byte[capacity];
			this._offset = 0;
			this._capacity = capacity;
			this._length = 0;
		}

		// Token: 0x0600035D RID: 861 RVA: 0x00007721 File Offset: 0x00005921
		public Buffer(byte[] bytes, bool setLength)
		{
			this._buffer = bytes;
			this._offset = 0;
			this._capacity = bytes.Length;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0001EDCC File Offset: 0x0001CFCC
		public Buffer(ArraySegment<byte> segment, bool setLength)
		{
			this._buffer = segment.Array;
			this._offset = segment.Offset;
			this._capacity = segment.Count;
			this._length = ((!setLength) ? 0 : this._capacity);
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600035F RID: 863 RVA: 0x00007758 File Offset: 0x00005958
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00007760 File Offset: 0x00005960
		public int Capacity
		{
			get
			{
				return this._capacity;
			}
		}

		// Token: 0x17000050 RID: 80
		public byte this[int index]
		{
			get
			{
				return this._buffer[this._offset + index];
			}
			set
			{
				if (index >= this._capacity)
				{
					throw new IndexOutOfRangeException("Buffer Overflow");
				}
				this._buffer[this._offset + index] = value;
			}
		}

		// Token: 0x06000363 RID: 867 RVA: 0x000077A2 File Offset: 0x000059A2
		public void Reset()
		{
			this._length = 0;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0001EE20 File Offset: 0x0001D020
		public byte ReadByte()
		{
			return this[this._length++];
		}

		// Token: 0x06000365 RID: 869 RVA: 0x000077AB File Offset: 0x000059AB
		public int Digest()
		{
			return Hash.FNV32(this._buffer, this._offset, this._length, (int)Hash.HASH_INIT_32);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0001EE44 File Offset: 0x0001D044
		public void WriteBuffer(Buffer other)
		{
			for (int i = 0; i < other.Length; i++)
			{
				this.WriteByte(other[i]);
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0001EE78 File Offset: 0x0001D078
		public void WriteByte(byte value)
		{
			this[this._length++] = value;
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0001EEA0 File Offset: 0x0001D0A0
		public void Sign(Hmac hmac)
		{
			hmac.Update(this._buffer, this._offset, this.Length);
			byte[] array = hmac.Final();
			this.WriteBytes(array);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0001EED4 File Offset: 0x0001D0D4
		public bool Verify(Hmac hmac)
		{
			int digestSize = hmac.DigestSize;
			if (this._capacity < digestSize)
			{
				return false;
			}
			hmac.Update(this._buffer, this._offset, this._capacity - digestSize);
			byte[] array = hmac.Final();
			int num = this._offset + this._capacity - array.Length;
			int i = 0;
			while (i < array.Length)
			{
				if (this._buffer[num] != array[i])
				{
					return false;
				}
				i++;
				num++;
			}
			this._capacity -= array.Length;
			return true;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0001EF64 File Offset: 0x0001D164
		public void WriteBytes(byte[] array)
		{
			int num = array.Length;
			if (num + this._length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "WriteBytes buffer overflow length: ", this.Length, " count:", num, " capacity", this._capacity }));
			}
			int num2 = this._offset + this._length;
			for (int i = 0; i < num; i++)
			{
				this._buffer[num2++] = array[i];
			}
			this._length += array.Length;
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0001F018 File Offset: 0x0001D218
		public ArraySegment<byte> ReadBytes(int count)
		{
			if (count + this.Length > this._capacity)
			{
				throw new ArgumentOutOfRangeException(string.Concat(new object[] { "ReadBytes buffer underun length: ", this.Length, " count:", count, " capacity", this._capacity }));
			}
			ArraySegment<byte> arraySegment = new ArraySegment<byte>(this._buffer, this._offset + this._length, count);
			this._length += count;
			return arraySegment;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x000077C9 File Offset: 0x000059C9
		public Buffer Slice(int start, int end, bool setLength)
		{
			return new Buffer(new ArraySegment<byte>(this._buffer, this._offset + start, end - start), setLength);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x000077E7 File Offset: 0x000059E7
		public Buffer Slice(int start)
		{
			return this.Slice(start, this.Length, true);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x000077F7 File Offset: 0x000059F7
		public Buffer Slice()
		{
			return this.Slice(0, this.Length, true);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00007807 File Offset: 0x00005A07
		public Buffer Clone()
		{
			return this.Slice(0, this.Length, false);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00007817 File Offset: 0x00005A17
		public Buffer Remaining()
		{
			return this.Slice(this.Length, this.Capacity, false);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000782C File Offset: 0x00005A2C
		public ArraySegment<byte> ToArraySegment(bool all)
		{
			return new ArraySegment<byte>(this._buffer, this._offset, (!all) ? this._length : this._capacity);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0001F0B0 File Offset: 0x0001D2B0
		public ushort ReadUInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0001F108 File Offset: 0x0001D308
		public ushort ReadUInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			ushort num = BitConverter.ToUInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0001F160 File Offset: 0x0001D360
		public void WriteUInt16LE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0001F18C File Offset: 0x0001D38C
		public void WriteUInt16BE(ushort value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0001F1B8 File Offset: 0x0001D3B8
		public short ReadInt16LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0001F210 File Offset: 0x0001D410
		public short ReadInt16BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 2);
			}
			short num = BitConverter.ToInt16(this._buffer, this._offset + this._length);
			this._length += 2;
			return num;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001F268 File Offset: 0x0001D468
		public void WriteInt16LE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0001F294 File Offset: 0x0001D494
		public void WriteInt16BE(short value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001F2C0 File Offset: 0x0001D4C0
		public uint ReadUInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0001F318 File Offset: 0x0001D518
		public uint ReadUInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			uint num = BitConverter.ToUInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0001F370 File Offset: 0x0001D570
		public void WriteUInt32LE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0001F39C File Offset: 0x0001D59C
		public void WriteUInt32BE(uint value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0001F3C8 File Offset: 0x0001D5C8
		public int ReadInt32LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0001F420 File Offset: 0x0001D620
		public int ReadInt32BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			int num = BitConverter.ToInt32(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001F478 File Offset: 0x0001D678
		public void WriteInt32LE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0001F4A4 File Offset: 0x0001D6A4
		public void WriteInt32BE(int value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0001F4D0 File Offset: 0x0001D6D0
		public ulong ReadUInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0001F528 File Offset: 0x0001D728
		public ulong ReadUInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			ulong num = BitConverter.ToUInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0001F580 File Offset: 0x0001D780
		public void WriteUInt64LE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		public void WriteUInt64BE(ulong value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
		public long ReadInt64LE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001F630 File Offset: 0x0001D830
		public long ReadInt64BE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			long num = BitConverter.ToInt64(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0001F688 File Offset: 0x0001D888
		public void WriteInt64LE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0001F6B4 File Offset: 0x0001D8B4
		public void WriteInt64BE(long value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001F6E0 File Offset: 0x0001D8E0
		public float ReadFloatLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001F738 File Offset: 0x0001D938
		public float ReadFloatBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 4);
			}
			float num = BitConverter.ToSingle(this._buffer, this._offset + this._length);
			this._length += 4;
			return num;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001F790 File Offset: 0x0001D990
		public void WriteFloatLE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001F7BC File Offset: 0x0001D9BC
		public void WriteFloatBE(float value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
		public double ReadDoubleLE()
		{
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001F840 File Offset: 0x0001DA40
		public double ReadDoubleBE()
		{
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(this._buffer, this._offset + this._length, 8);
			}
			double num = BitConverter.ToDouble(this._buffer, this._offset + this._length);
			this._length += 8;
			return num;
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001F898 File Offset: 0x0001DA98
		public void WriteDoubleLE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001F8C4 File Offset: 0x0001DAC4
		public void WriteDoubleBE(double value)
		{
			byte[] bytes = BitConverter.GetBytes(value);
			if (BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			this.WriteBytes(bytes);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001F8F0 File Offset: 0x0001DAF0
		public void WriteString(string value)
		{
			byte[] bytes = Encoding.GetBytes(value);
			this.WriteBytes(bytes);
			this.WriteByte(0);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001F914 File Offset: 0x0001DB14
		public string ReadString()
		{
			int length = this._length;
			while (this._length < this._capacity)
			{
				if (this[this._length] == 0)
				{
					break;
				}
				this._length++;
			}
			string @string = Encoding.GetString(this._buffer, this._offset + length, this._length - length);
			this._length++;
			return @string;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00007856 File Offset: 0x00005A56
		public string ToHexString()
		{
			return Encoding.ToHexString(this._buffer, this._offset, this.Length, 0);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00007870 File Offset: 0x00005A70
		public override string ToString()
		{
			return string.Format("[Buffer: Length={0}, Capacity={1}, Offset={2}]", this.Length, this.Capacity, this._offset);
		}

		// Token: 0x04000275 RID: 629
		private byte[] _buffer;

		// Token: 0x04000276 RID: 630
		private int _offset;

		// Token: 0x04000277 RID: 631
		private int _capacity;

		// Token: 0x04000278 RID: 632
		private int _length;
	}
}
