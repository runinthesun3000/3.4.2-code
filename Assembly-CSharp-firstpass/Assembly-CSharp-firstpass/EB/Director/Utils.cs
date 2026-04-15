using System;
using System.Reflection;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000B9 RID: 185
	public static class Utils
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x000279C0 File Offset: 0x00025BC0
		public static bool HasGroupInput(GroupType type)
		{
			switch (type)
			{
			case GroupType.Actor:
			case GroupType.Camera:
			case GroupType.ImageEffect:
				return true;
			}
			return false;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x000279F4 File Offset: 0x00025BF4
		public static bool HasBlendMode(TrackType type)
		{
			switch (type)
			{
			case TrackType.Event:
			case TrackType.EnableComponent:
				return false;
			}
			return true;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00027A24 File Offset: 0x00025C24
		private static void SetValue(FieldInfo field, object instance, object value)
		{
			try
			{
				field.SetValue(instance, value);
			}
			catch
			{
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00027A54 File Offset: 0x00025C54
		public static void ApplyVariable(VariableType type, FieldInfo field, object instance, float blend, KeyFrame from, KeyFrame to)
		{
			switch (type)
			{
			case VariableType.Float:
				Utils.SetValue(field, instance, Mathf.Lerp(from.FloatValue, to.FloatValue, blend));
				break;
			case VariableType.Vector2:
				Utils.SetValue(field, instance, Vector2.Lerp(from.Vector2Value, to.Vector2Value, blend));
				break;
			case VariableType.Vector3:
				Utils.SetValue(field, instance, Vector3.Lerp(from.Vector3Value, to.Vector3Value, blend));
				break;
			case VariableType.Vector4:
				Utils.SetValue(field, instance, Vector4.Lerp(from.Vector4Value, to.Vector4Value, blend));
				break;
			case VariableType.Color:
				Utils.SetValue(field, instance, Color.Lerp(from.ColorValue, to.ColorValue, blend));
				break;
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x00027B40 File Offset: 0x00025D40
		public static VariableType GetVariableType(FieldInfo field)
		{
			if (field != null)
			{
				if (field.FieldType == typeof(float))
				{
					return VariableType.Float;
				}
				if (field.FieldType == typeof(Vector2))
				{
					return VariableType.Vector2;
				}
				if (field.FieldType == typeof(Vector3))
				{
					return VariableType.Vector3;
				}
				if (field.FieldType == typeof(Vector4))
				{
					return VariableType.Vector4;
				}
				if (field.FieldType == typeof(Color))
				{
					return VariableType.Color;
				}
			}
			return VariableType.None;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00008888 File Offset: 0x00006A88
		public static Type GetType(string name)
		{
			return Type.GetType(name, false);
		}
	}
}
