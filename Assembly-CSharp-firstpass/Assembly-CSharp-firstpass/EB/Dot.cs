using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000075 RID: 117
	public static class Dot
	{
		// Token: 0x06000417 RID: 1047 RVA: 0x00020730 File Offset: 0x0001E930
		public static object Find(string name, object obj)
		{
			if (string.IsNullOrEmpty(name) || obj == null)
			{
				return obj;
			}
			string text = name;
			string text2 = string.Empty;
			int num = name.IndexOf('.');
			if (num != -1)
			{
				text = name.Substring(0, num);
				text2 = name.Substring(num + 1);
			}
			int num2 = -1;
			int num3 = text.IndexOf('[');
			if (num3 != -1)
			{
				int num4 = text.IndexOf(']', num3 + 1);
				if (num4 != -1)
				{
					string text3 = text.Substring(num3 + 1, num4 - num3 - 1);
					if (!int.TryParse(text3, out num2))
					{
						num2 = -1;
						Debug.LogError("invalid index: " + text3, new object[0]);
						return null;
					}
					text = text.Substring(0, num3);
				}
				if (!string.IsNullOrEmpty(text) && obj is Hashtable)
				{
					Hashtable hashtable = (Hashtable)obj;
					obj = hashtable[text];
				}
				if (num2 >= 0 && obj is ArrayList)
				{
					ArrayList arrayList = (ArrayList)obj;
					if (num2 < arrayList.Count)
					{
						obj = arrayList[num2];
					}
					else
					{
						obj = null;
					}
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				if (obj is Hashtable)
				{
					Hashtable hashtable2 = (Hashtable)obj;
					obj = hashtable2[text];
				}
				else if (obj is ArrayList && int.TryParse(text, out num2))
				{
					ArrayList arrayList2 = (ArrayList)obj;
					if (num2 >= 0 && num2 < arrayList2.Count)
					{
						obj = arrayList2[num2];
					}
				}
			}
			return Dot.Find(text2, obj);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x000208C0 File Offset: 0x0001EAC0
		public static object DeepCopy(object source, object dest)
		{
			if (source is Hashtable)
			{
				Hashtable hashtable = (Hashtable)source;
				Hashtable hashtable2 = (Hashtable)dest;
				foreach (object obj in hashtable)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					object value = dictionaryEntry.Value;
					if (hashtable2.ContainsKey(dictionaryEntry.Key))
					{
						hashtable2[dictionaryEntry.Key] = Dot.DeepCopy(value, hashtable2[dictionaryEntry.Key]);
					}
					else
					{
						hashtable2.Add(dictionaryEntry.Key, dictionaryEntry.Value);
					}
				}
			}
			else
			{
				dest = source;
			}
			return dest;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x00020994 File Offset: 0x0001EB94
		public static ArrayList Array(string name, object obj, ArrayList defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is ArrayList)
			{
				return (ArrayList)obj2;
			}
			return defaultValue;
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000209C4 File Offset: 0x0001EBC4
		public static Hashtable Object(string name, object obj, Hashtable defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null && obj2 is Hashtable)
			{
				return (Hashtable)obj2;
			}
			return defaultValue;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x000209F4 File Offset: 0x0001EBF4
		public static string String(string name, object obj, string defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				return obj2.ToString();
			}
			return defaultValue;
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00020A18 File Offset: 0x0001EC18
		public static int Integer(string name, object obj, int defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				int num = 0;
				if (int.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00020A4C File Offset: 0x0001EC4C
		public static uint UInteger(string name, object obj, uint defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				uint num = 0U;
				if (uint.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00020A80 File Offset: 0x0001EC80
		public static long Long(string name, object obj, long defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				long num = 0L;
				if (long.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00020AB4 File Offset: 0x0001ECB4
		public static float Single(string name, object obj, float defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				float num = 0f;
				if (float.TryParse(obj2.ToString(), out num))
				{
					return num;
				}
			}
			return defaultValue;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00020AEC File Offset: 0x0001ECEC
		public static bool Bool(string name, object obj, bool defaultValue)
		{
			object obj2 = Dot.Find(name, obj);
			if (obj2 != null)
			{
				bool flag = false;
				if (bool.TryParse(obj2.ToString(), out flag))
				{
					return flag;
				}
			}
			return defaultValue;
		}
	}
}
