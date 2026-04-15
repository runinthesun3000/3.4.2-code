using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EB
{
	// Token: 0x020000A1 RID: 161
	public static class Serialization
	{
		// Token: 0x06000515 RID: 1301 RVA: 0x00024D4C File Offset: 0x00022F4C
		public static void RegisterCallbacks(Type type, Serialization.SerializeDelagate serialize, Serialization.DeserializeDelagate deserialize)
		{
			Serialization.SerializationCallbacks serializationCallbacks = default(Serialization.SerializationCallbacks);
			serializationCallbacks.serialize = serialize;
			serializationCallbacks.deserialize = deserialize;
			Serialization._callbacks[type] = serializationCallbacks;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000847D File Offset: 0x0000667D
		public static void RegisterDefault(object value)
		{
			Serialization.RegisterDefault(value.GetType(), value);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000848B File Offset: 0x0000668B
		public static void RegisterDefault(Type type, object value)
		{
			Serialization._defaults[type] = value;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00024D80 File Offset: 0x00022F80
		public static bool Deserialize<T>(string name, IDictionary hashtable, ref T result)
		{
			try
			{
				object obj = hashtable[name];
				if (obj == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(obj, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x00024E14 File Offset: 0x00023014
		public static bool Deserialize<T>(object value, ref T result)
		{
			try
			{
				if (value == null)
				{
					return false;
				}
				result = (T)((object)Serialization.InternalDeserialize(value, typeof(T)));
			}
			catch (Exception ex)
			{
				Debug.Log("Failed to deserialize: " + ex.ToString(), new object[0]);
				return false;
			}
			return result != null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x00024EA0 File Offset: 0x000230A0
		public static Serialization.CachedClassInfo GetClassInfo(Type type)
		{
			Serialization.CachedClassInfo cachedClassInfo = null;
			if (!Serialization._classInfo.TryGetValue(type, out cachedClassInfo))
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(SerializableAttribute), true);
				if (customAttributes.Length > 0)
				{
					cachedClassInfo = new Serialization.CachedClassInfo();
					cachedClassInfo.type = type;
					cachedClassInfo.main = (SerializableAttribute)customAttributes[0];
					cachedClassInfo.fields = new Dictionary<string, FieldInfo>();
					FieldInfo[] fields = type.GetFields();
					foreach (FieldInfo fieldInfo in fields)
					{
						if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic)
						{
							string fieldName = Serialization.GetFieldName(fieldInfo);
							if (cachedClassInfo.fields.ContainsKey(fieldName))
							{
								Debug.LogError("Error: Type {0} contains conflicting field name {1}", new object[] { type.Name, fieldName });
							}
							cachedClassInfo.fields[fieldName] = fieldInfo;
						}
					}
					Serialization._classInfo[type] = cachedClassInfo;
				}
			}
			return cachedClassInfo;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00024FA8 File Offset: 0x000231A8
		private static object CopyArray(List<object> items, Type arrayType, ArrayList counts)
		{
			if (!arrayType.IsArray)
			{
				IList list = (IList)Activator.CreateInstance(arrayType);
				foreach (object obj in items)
				{
					list.Add(obj);
				}
				return list;
			}
			if (arrayType.GetArrayRank() == 2)
			{
				int num = int.Parse(counts[0].ToString());
				int num2 = int.Parse(counts[1].ToString());
				Array array = Array.CreateInstance(arrayType.GetElementType(), num, num2);
				int num3 = num * num2;
				if (num3 != items.Count)
				{
					Debug.Log(string.Concat(new object[] { "Bad!!! size= ", num3, " count=", items.Count }), new object[0]);
				}
				int num4 = 0;
				int num5 = 0;
				for (int i = 0; i < items.Count; i++)
				{
					array.SetValue(items[i], num4, num5);
					num5++;
					if (num5 == num2)
					{
						num5 = 0;
						num4++;
					}
				}
				return array;
			}
			Array array2 = Array.CreateInstance(arrayType.GetElementType(), items.Count);
			Array.Copy(items.ToArray(), array2, items.Count);
			return array2;
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00025120 File Offset: 0x00023320
		private static Type GetType(object name)
		{
			if (name == null)
			{
				return null;
			}
			Type type = Type.GetType(name.ToString(), false);
			if (type == null)
			{
				string fullName = Assembly.GetExecutingAssembly().FullName;
				type = Type.GetType(string.Format("{0}, {1}", name.ToString(), fullName));
			}
			return type;
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0002516C File Offset: 0x0002336C
		private static Type GetElementType(Type type)
		{
			if (type.IsArray)
			{
				return type.GetElementType();
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				if (genericArguments.Length > 0)
				{
					return genericArguments[0];
				}
			}
			return null;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x000251AC File Offset: 0x000233AC
		private static object InternalDeserializeArray(object value, Type type)
		{
			Type elementType = Serialization.GetElementType(type);
			if (elementType == null)
			{
				Debug.LogError("failed to determine element type of :" + type.ToString(), new object[0]);
				return null;
			}
			ArrayList arrayList = null;
			ArrayList arrayList2 = new ArrayList();
			if (value is ArrayList)
			{
				arrayList = (ArrayList)value;
				arrayList2 = new ArrayList();
				arrayList2.Add(arrayList.Count);
			}
			else if (value is Hashtable)
			{
				Hashtable hashtable = (Hashtable)value;
				arrayList = hashtable["items"] as ArrayList;
				arrayList2 = hashtable["ranks"] as ArrayList;
			}
			if (arrayList != null)
			{
				List<object> list = new List<object>();
				foreach (object obj in arrayList)
				{
					object obj2 = Serialization.InternalDeserialize(obj, elementType);
					if (obj2 != null)
					{
						list.Add(obj2);
					}
				}
				return Serialization.CopyArray(list, type, arrayList2);
			}
			Debug.LogError("Failed to deserialize array of type:" + type.ToString(), new object[0]);
			return null;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x000252E8 File Offset: 0x000234E8
		private static object InternalDeserialize(object value, Type type)
		{
			if (value == null || value.ToString() == "null")
			{
				return null;
			}
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].deserialize(value);
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalDeserializeArray(value, type);
			}
			if (type.IsEnum)
			{
				try
				{
					return Enum.Parse(type, value.ToString(), true);
				}
				catch
				{
					return null;
				}
			}
			if (type == typeof(string))
			{
				return value.ToString();
			}
			if (type == typeof(bool))
			{
				string text = value.ToString().ToLower();
				switch (text)
				{
				case "true":
					return true;
				case "false":
					return false;
				case "0":
					return false;
				case "1":
					return true;
				}
				return false;
			}
			if (type.IsPrimitive)
			{
				return Convert.ChangeType(value.ToString(), type);
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				object obj = Activator.CreateInstance(type);
				if (value is Hashtable)
				{
					Hashtable hashtable = (Hashtable)value;
					foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
					{
						FieldInfo value2 = keyValuePair.Value;
						string key = keyValuePair.Key;
						object obj2 = Serialization.InternalDeserialize(hashtable[key], value2.FieldType);
						if (obj2 != null)
						{
							value2.SetValue(obj, obj2);
						}
					}
				}
				return obj;
			}
			Debug.Log("missing serialization attribute " + type.FullName, new object[0]);
			return null;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00025548 File Offset: 0x00023748
		public static T CopyFields<T>(object dest, object src)
		{
			Type typeFromHandle = typeof(T);
			FieldInfo[] fields = typeFromHandle.GetFields();
			foreach (FieldInfo fieldInfo in fields)
			{
				if (fieldInfo.GetCustomAttributes(typeof(NoSerializeAttribute), true).Length <= 0 && fieldInfo.IsPublic && !fieldInfo.IsStatic)
				{
					object value = fieldInfo.GetValue(src);
					fieldInfo.SetValue(dest, value);
				}
			}
			return (T)((object)dest);
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00008499 File Offset: 0x00006699
		public static void Serialize(string name, object obj, IDictionary hashtable)
		{
			hashtable[name] = Serialization.InternalSerialize(obj);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x000084A8 File Offset: 0x000066A8
		public static object Serialize(object obj)
		{
			return Serialization.InternalSerialize(obj);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x000255D4 File Offset: 0x000237D4
		private static object InternalSerializeArray(object obj)
		{
			if (obj == null || !(obj is IList))
			{
				return string.Empty;
			}
			IList list = obj as IList;
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < list.Count; i++)
			{
				arrayList.Add(Serialization.InternalSerialize(list[i]));
			}
			return arrayList;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x000084B0 File Offset: 0x000066B0
		private static bool IsNumeric(object o)
		{
			return Array.IndexOf<Type>(Serialization.kNumericTypes, o.GetType()) >= 0;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00025630 File Offset: 0x00023830
		private static bool IsArray(Type type)
		{
			if (type.IsArray)
			{
				return true;
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				if (type2.Equals(typeof(IList)))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00025684 File Offset: 0x00023884
		private static string GetFieldName(FieldInfo field)
		{
			object[] customAttributes = field.GetCustomAttributes(typeof(SerializableAttribute), true);
			if (customAttributes.Length > 0)
			{
				SerializableAttribute serializableAttribute = (SerializableAttribute)customAttributes[0];
				if (!string.IsNullOrEmpty(serializableAttribute.Tag))
				{
					return serializableAttribute.Tag;
				}
			}
			return field.Name.Replace("_", string.Empty);
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x000256E4 File Offset: 0x000238E4
		private static object InternalSerialize(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type type = obj.GetType();
			if (Serialization._callbacks.ContainsKey(type))
			{
				return Serialization._callbacks[type].serialize(obj);
			}
			if (Serialization.IsNumeric(obj) || obj is bool)
			{
				return obj;
			}
			if (Serialization.IsArray(type))
			{
				return Serialization.InternalSerializeArray(obj);
			}
			if (type.IsEnum)
			{
				return Convert.ChangeType(obj, typeof(int));
			}
			if (type.IsPrimitive || type == typeof(string))
			{
				return obj.ToString();
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(type);
			if (classInfo != null)
			{
				Hashtable hashtable = new Hashtable();
				object obj2 = null;
				Serialization._defaults.TryGetValue(type, out obj2);
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					FieldInfo value = keyValuePair.Value;
					string key = keyValuePair.Key;
					object value2 = value.GetValue(obj);
					if (obj2 != null)
					{
						object value3 = value.GetValue(obj2);
						if (value3 != null && value3.Equals(value2))
						{
							continue;
						}
					}
					hashtable[key] = Serialization.InternalSerialize(value2);
				}
				return hashtable;
			}
			Debug.Log("missing serialization attribute " + type.Name, new object[0]);
			return string.Empty;
		}

		// Token: 0x04000363 RID: 867
		private static Dictionary<Type, Serialization.SerializationCallbacks> _callbacks = new Dictionary<Type, Serialization.SerializationCallbacks>();

		// Token: 0x04000364 RID: 868
		private static Dictionary<Type, object> _defaults = new Dictionary<Type, object>();

		// Token: 0x04000365 RID: 869
		private static Dictionary<Type, Serialization.CachedClassInfo> _classInfo = new Dictionary<Type, Serialization.CachedClassInfo>();

		// Token: 0x04000366 RID: 870
		private static Type[] kNumericTypes = new Type[]
		{
			typeof(short),
			typeof(int),
			typeof(long),
			typeof(double),
			typeof(float),
			typeof(byte)
		};

		// Token: 0x020000A2 RID: 162
		private struct SerializationCallbacks
		{
			// Token: 0x04000368 RID: 872
			public Serialization.SerializeDelagate serialize;

			// Token: 0x04000369 RID: 873
			public Serialization.DeserializeDelagate deserialize;
		}

		// Token: 0x020000A3 RID: 163
		public class CachedClassInfo
		{
			// Token: 0x0400036A RID: 874
			public Type type;

			// Token: 0x0400036B RID: 875
			public SerializableAttribute main;

			// Token: 0x0400036C RID: 876
			public Dictionary<string, FieldInfo> fields;
		}

		// Token: 0x020000A4 RID: 164
		// (Invoke) Token: 0x0600052A RID: 1322
		public delegate object SerializeDelagate(object obj);

		// Token: 0x020000A5 RID: 165
		// (Invoke) Token: 0x0600052E RID: 1326
		public delegate object DeserializeDelagate(object value);
	}
}
