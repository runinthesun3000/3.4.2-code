using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB.Director.Serialization
{
	// Token: 0x020000CD RID: 205
	[Serializable]
	public class KeyFrame
	{
		// Token: 0x06000605 RID: 1541 RVA: 0x00029370 File Offset: 0x00027570
		public KeyFrame Clone()
		{
			return new KeyFrame
			{
				frame = this.frame,
				mode = this.mode,
				data = (byte[])this.data.Clone()
			};
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x000293B4 File Offset: 0x000275B4
		private void AddRange(List<byte> b, byte[] d)
		{
			foreach (byte b2 in d)
			{
				b.Add(b2);
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x00008BC6 File Offset: 0x00006DC6
		// (set) Token: 0x06000608 RID: 1544 RVA: 0x00008BE6 File Offset: 0x00006DE6
		public bool BoolValue
		{
			get
			{
				return this.data.Length > 0 && this.data[0] != 0;
			}
			set
			{
				this.data = new byte[] { (!value) ? 0 : 1 };
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00008C04 File Offset: 0x00006E04
		// (set) Token: 0x0600060A RID: 1546 RVA: 0x00008C1E File Offset: 0x00006E1E
		public byte ByteValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return this.data[0];
				}
				return 0;
			}
			set
			{
				this.data = new byte[] { value };
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x00008C30 File Offset: 0x00006E30
		// (set) Token: 0x0600060C RID: 1548 RVA: 0x00008C52 File Offset: 0x00006E52
		public float FloatValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return BitConverter.ToSingle(this.data, 0);
				}
				return 0f;
			}
			set
			{
				this.data = BitConverter.GetBytes(value);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x00008C60 File Offset: 0x00006E60
		// (set) Token: 0x0600060E RID: 1550 RVA: 0x000293E4 File Offset: 0x000275E4
		public Vector2 Vector2Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector2(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4));
				}
				return Vector2.zero;
			}
			set
			{
				List<byte> list = new List<byte>(8);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00008C93 File Offset: 0x00006E93
		// (set) Token: 0x06000610 RID: 1552 RVA: 0x0002942C File Offset: 0x0002762C
		public Vector3 Vector3Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector3(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8));
				}
				return Vector3.zero;
			}
			set
			{
				List<byte> list = new List<byte>(12);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x00029488 File Offset: 0x00027688
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x000294E0 File Offset: 0x000276E0
		public Vector4 Vector4Value
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Vector4(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return Vector4.zero;
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.x));
				this.AddRange(list, BitConverter.GetBytes(value.y));
				this.AddRange(list, BitConverter.GetBytes(value.z));
				this.AddRange(list, BitConverter.GetBytes(value.w));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x00029550 File Offset: 0x00027750
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x000295BC File Offset: 0x000277BC
		public Color ColorValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return new Color(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
				}
				return new Color(0f, 0f, 0f, 0f);
			}
			set
			{
				List<byte> list = new List<byte>(16);
				this.AddRange(list, BitConverter.GetBytes(value.r));
				this.AddRange(list, BitConverter.GetBytes(value.g));
				this.AddRange(list, BitConverter.GetBytes(value.b));
				this.AddRange(list, BitConverter.GetBytes(value.a));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0002962C File Offset: 0x0002782C
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x000296C4 File Offset: 0x000278C4
		public QuatPos QuatPosValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					QuatPos quatPos;
					quatPos.quat = new Quaternion(BitConverter.ToSingle(this.data, 0), BitConverter.ToSingle(this.data, 4), BitConverter.ToSingle(this.data, 8), BitConverter.ToSingle(this.data, 12));
					quatPos.pos = new Vector3(BitConverter.ToSingle(this.data, 16), BitConverter.ToSingle(this.data, 20), BitConverter.ToSingle(this.data, 24));
					return quatPos;
				}
				return default(QuatPos);
			}
			set
			{
				List<byte> list = new List<byte>(28);
				this.AddRange(list, BitConverter.GetBytes(value.quat.x));
				this.AddRange(list, BitConverter.GetBytes(value.quat.y));
				this.AddRange(list, BitConverter.GetBytes(value.quat.z));
				this.AddRange(list, BitConverter.GetBytes(value.quat.w));
				this.AddRange(list, BitConverter.GetBytes(value.pos.x));
				this.AddRange(list, BitConverter.GetBytes(value.pos.y));
				this.AddRange(list, BitConverter.GetBytes(value.pos.z));
				this.data = list.ToArray();
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x00008CD2 File Offset: 0x00006ED2
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x00008CF8 File Offset: 0x00006EF8
		public string StringValue
		{
			get
			{
				if (this.data.Length > 0)
				{
					return KeyFrame._encoding.GetString(this.data);
				}
				return string.Empty;
			}
			set
			{
				this.data = KeyFrame._encoding.GetBytes(value);
			}
		}

		// Token: 0x04000408 RID: 1032
		public int frame;

		// Token: 0x04000409 RID: 1033
		public BlendMode mode = BlendMode.Linear;

		// Token: 0x0400040A RID: 1034
		public byte[] data = new byte[0];

		// Token: 0x0400040B RID: 1035
		private static Encoding _encoding = new UTF8Encoding();
	}
}
