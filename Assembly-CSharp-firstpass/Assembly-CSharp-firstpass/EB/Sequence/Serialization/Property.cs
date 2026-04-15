using System;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200012B RID: 299
	[Serializable]
	public class Property : ICloneable
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0000A4D8 File Offset: 0x000086D8
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x0000A4F5 File Offset: 0x000086F5
		public Vector2 vector2Value
		{
			get
			{
				return new Vector2(this.vector4Value.x, this.vector4Value.y);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, 0f, 0f);
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0000A51A File Offset: 0x0000871A
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x0000A542 File Offset: 0x00008742
		public Vector3 vector3Value
		{
			get
			{
				return new Vector3(this.vector4Value.x, this.vector4Value.y, this.vector4Value.z);
			}
			set
			{
				this.vector4Value = new Vector4(value.x, value.y, value.z, 0f);
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0002FE1C File Offset: 0x0002E01C
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x0002FECC File Offset: 0x0002E0CC
		public object Value
		{
			get
			{
				switch (this.type)
				{
				case PropertyType.Int:
					return this.intValue;
				case PropertyType.Float:
					return this.floatValue;
				case PropertyType.String:
					return this.stringValue;
				case PropertyType.GameObject:
					return this.gameObjectValue;
				case PropertyType.Boolean:
					return this.intValue != 0;
				case PropertyType.Color:
					return this.colorValue;
				case PropertyType.Vector2:
					return this.vector2Value;
				case PropertyType.Vector3:
					return this.vector3Value;
				case PropertyType.Vector4:
					return this.vector4Value;
				default:
					return null;
				}
			}
			set
			{
				switch (this.type)
				{
				case PropertyType.Int:
					this.intValue = (int)value;
					break;
				case PropertyType.Float:
					this.floatValue = (float)value;
					break;
				case PropertyType.String:
					this.stringValue = (string)value;
					break;
				case PropertyType.GameObject:
					this.gameObjectValue = (GameObject)value;
					break;
				case PropertyType.Boolean:
				{
					bool flag = (bool)value;
					this.intValue = ((!flag) ? 0 : 1);
					break;
				}
				case PropertyType.Color:
				{
					Color color = (Color)value;
					this.vector4Value = new Vector4(color.r, color.g, color.b, color.a);
					this.colorValue = color;
					break;
				}
				case PropertyType.Vector2:
					this.vector2Value = (Vector2)value;
					break;
				case PropertyType.Vector3:
					this.vector3Value = (Vector3)value;
					break;
				case PropertyType.Vector4:
					this.vector4Value = (Vector4)value;
					break;
				}
			}
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0000A569 File Offset: 0x00008769
		public object Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x0400058D RID: 1421
		public PropertyType type;

		// Token: 0x0400058E RID: 1422
		public string name;

		// Token: 0x0400058F RID: 1423
		public int intValue;

		// Token: 0x04000590 RID: 1424
		public float floatValue;

		// Token: 0x04000591 RID: 1425
		public string stringValue = string.Empty;

		// Token: 0x04000592 RID: 1426
		public GameObject gameObjectValue;

		// Token: 0x04000593 RID: 1427
		public Color colorValue = default(Color);

		// Token: 0x04000594 RID: 1428
		public Vector4 vector4Value = Vector4.zero;
	}
}
