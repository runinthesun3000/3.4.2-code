using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x02000083 RID: 131
	public static class JSON
	{
		// Token: 0x06000472 RID: 1138 RVA: 0x0002229C File Offset: 0x0002049C
		public static object Parse(string json)
		{
			if (json != null)
			{
				char[] array = json.ToCharArray();
				int num = 0;
				bool flag = true;
				object obj = JSON.ParseValue(array, ref num, ref flag);
				return (!flag) ? null : obj;
			}
			return null;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x000222D4 File Offset: 0x000204D4
		public static string Stringify(object json)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = JSON.SerializeValue(json, stringBuilder);
			return (!flag) ? null : stringBuilder.ToString();
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00022308 File Offset: 0x00020508
		private static Hashtable ParseObject(char[] json, ref int index)
		{
			Hashtable hashtable = new Hashtable();
			JSON.NextToken(json, ref index);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(json, index);
				JSON.Token token2 = token;
				if (token2 == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(json, ref index);
				}
				else
				{
					if (token == JSON.Token.CurlyClose)
					{
						JSON.NextToken(json, ref index);
						return hashtable;
					}
					string text = JSON.ParseString(json, ref index);
					if (text == null)
					{
						return null;
					}
					token = JSON.NextToken(json, ref index);
					if (token != JSON.Token.Colon)
					{
						return null;
					}
					bool flag2 = true;
					object obj = JSON.ParseValue(json, ref index, ref flag2);
					if (!flag2)
					{
						return null;
					}
					hashtable[text] = obj;
				}
			}
			return hashtable;
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000223BC File Offset: 0x000205BC
		private static ArrayList ParseArray(char[] json, ref int index)
		{
			ArrayList arrayList = new ArrayList();
			JSON.NextToken(json, ref index);
			bool flag = false;
			while (!flag)
			{
				JSON.Token token = JSON.LookAhead(json, index);
				if (token == JSON.Token.None)
				{
					return null;
				}
				if (token == JSON.Token.Comma)
				{
					JSON.NextToken(json, ref index);
				}
				else
				{
					if (token == JSON.Token.SquaredClose)
					{
						JSON.NextToken(json, ref index);
						break;
					}
					bool flag2 = true;
					object obj = JSON.ParseValue(json, ref index, ref flag2);
					if (!flag2)
					{
						return null;
					}
					arrayList.Add(obj);
				}
			}
			return arrayList;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0002243C File Offset: 0x0002063C
		private static object ParseValue(char[] json, ref int index, ref bool success)
		{
			switch (JSON.LookAhead(json, index))
			{
			case JSON.Token.CurlyOpen:
				return JSON.ParseObject(json, ref index);
			case JSON.Token.SquaredOpen:
				return JSON.ParseArray(json, ref index);
			case JSON.Token.String:
				return JSON.ParseString(json, ref index);
			case JSON.Token.Number:
				return JSON.ParseNumber(json, ref index);
			case JSON.Token.True:
				JSON.NextToken(json, ref index);
				return true;
			case JSON.Token.False:
				JSON.NextToken(json, ref index);
				return false;
			case JSON.Token.Null:
				JSON.NextToken(json, ref index);
				return null;
			}
			success = false;
			return null;
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x000224E4 File Offset: 0x000206E4
		private static string ParseString(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			char c = json[index];
			index++;
			List<char> list = new List<char>();
			int num = 0;
			bool flag = false;
			while (!flag)
			{
				if (index == json.Length)
				{
					break;
				}
				c = json[index];
				index++;
				if (c == '"')
				{
					flag = true;
					break;
				}
				if (c == '\\')
				{
					if (index == json.Length)
					{
						break;
					}
					c = json[index];
					index++;
					if (c == '"')
					{
						list.Add('"');
					}
					else if (c == '\\')
					{
						list.Add('\\');
					}
					else if (c == '/')
					{
						list.Add('/');
					}
					else if (c == 'b')
					{
						list.Add('\b');
					}
					else if (c == 'f')
					{
						list.Add('\f');
					}
					else if (c == 'n')
					{
						list.Add('\n');
					}
					else if (c == 'r')
					{
						list.Add('\r');
					}
					else if (c == 't')
					{
						list.Add('\t');
					}
					else if (c == 'u')
					{
						int num2 = json.Length - index;
						if (num2 < 4)
						{
							break;
						}
						char[] array = new char[4];
						Array.Copy(json, index, array, 0, 4);
						int num3 = 0;
						for (int i = 0; i < array.Length; i++)
						{
							num3 *= 16;
							char c2 = array[i];
							if (c2 >= 'A' && c2 <= 'F')
							{
								num3 += (int)('\n' + (c2 - 'A'));
							}
							else if (c2 >= 'a' && c2 <= 'f')
							{
								num3 += (int)('\n' + (c2 - 'a'));
							}
							else if (c2 >= '0' && c2 <= '9')
							{
								num3 += (int)(c2 - '0');
							}
						}
						if (num3 < 55295 || num3 >= 57344)
						{
							list.Add((char)num3);
							num = 0;
						}
						else if (num != 0 && char.IsLowSurrogate((char)num3))
						{
							list.Add((char)num);
							list.Add((char)num3);
							num = 0;
						}
						else if (char.IsHighSurrogate((char)num3))
						{
							num = num3;
						}
						else
						{
							num = 0;
						}
						index += 4;
					}
				}
				else
				{
					list.Add(c);
				}
			}
			if (!flag)
			{
				return null;
			}
			return new string(list.ToArray());
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00022760 File Offset: 0x00020960
		private static double ParseNumber(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			int lastIndexOfNumber = JSON.GetLastIndexOfNumber(json, index);
			int num = index;
			index = lastIndexOfNumber + 1;
			string text = new string(json, num, lastIndexOfNumber - num + 1);
			return double.Parse(text);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00022798 File Offset: 0x00020998
		private static int GetLastIndexOfNumber(char[] json, int index)
		{
			int i;
			for (i = index; i < json.Length; i++)
			{
				if ("0123456789+-.eE".IndexOf(json[i]) == -1)
				{
					break;
				}
			}
			return i - 1;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00007EFD File Offset: 0x000060FD
		private static void EatWhitespace(char[] json, ref int index)
		{
			while (index < json.Length)
			{
				if (" \t\n\r".IndexOf(json[index]) == -1)
				{
					break;
				}
				index++;
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000227D4 File Offset: 0x000209D4
		private static JSON.Token LookAhead(char[] json, int index)
		{
			int num = index;
			return JSON.NextToken(json, ref num);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000227EC File Offset: 0x000209EC
		private static JSON.Token NextToken(char[] json, ref int index)
		{
			JSON.EatWhitespace(json, ref index);
			if (index == json.Length)
			{
				return JSON.Token.None;
			}
			char c = json[index];
			index++;
			char c2 = c;
			switch (c2)
			{
			case '"':
				return JSON.Token.String;
			default:
				switch (c2)
				{
				case '[':
					return JSON.Token.SquaredOpen;
				default:
				{
					switch (c2)
					{
					case '{':
						return JSON.Token.CurlyOpen;
					case '}':
						return JSON.Token.CurlyClose;
					}
					index--;
					int num = json.Length - index;
					if (num >= 5 && json[index] == 'f' && json[index + 1] == 'a' && json[index + 2] == 'l' && json[index + 3] == 's' && json[index + 4] == 'e')
					{
						index += 5;
						return JSON.Token.False;
					}
					if (num >= 4 && json[index] == 't' && json[index + 1] == 'r' && json[index + 2] == 'u' && json[index + 3] == 'e')
					{
						index += 4;
						return JSON.Token.True;
					}
					if (num >= 4 && json[index] == 'n' && json[index + 1] == 'u' && json[index + 2] == 'l' && json[index + 3] == 'l')
					{
						index += 4;
						return JSON.Token.Null;
					}
					return JSON.Token.None;
				}
				case ']':
					return JSON.Token.SquaredClose;
				}
				break;
			case ',':
				return JSON.Token.Comma;
			case '-':
			case '0':
			case '1':
			case '2':
			case '3':
			case '4':
			case '5':
			case '6':
			case '7':
			case '8':
			case '9':
				return JSON.Token.Number;
			case ':':
				return JSON.Token.Colon;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000229A8 File Offset: 0x00020BA8
		private static bool SerializeObject(object obj, StringBuilder builder)
		{
			IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(obj);
			if (dictionaryEnumerator == null)
			{
				Debug.LogError("Object does not implement IDictionaryEnumerator interface: " + obj.GetType(), new object[0]);
				return false;
			}
			builder.Append("{");
			bool flag = true;
			bool flag2 = true;
			while (dictionaryEnumerator.MoveNext())
			{
				string text = dictionaryEnumerator.Key.ToString();
				object value = dictionaryEnumerator.Value;
				if (!flag)
				{
					builder.Append(",");
				}
				JSON.SerializeString(text, builder);
				builder.Append(":");
				if (!JSON.SerializeValue(value, builder))
				{
					builder.Append("null");
					flag2 = false;
				}
				flag = false;
			}
			if (dictionaryEnumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)dictionaryEnumerator;
				disposable.Dispose();
			}
			builder.Append("}");
			return flag2;
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00022A7C File Offset: 0x00020C7C
		private static bool SerializeArray(object arr, StringBuilder builder)
		{
			IEnumerator enumerator = AOT.GetEnumerator(arr);
			if (enumerator == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + arr.GetType(), new object[0]);
				return false;
			}
			builder.Append("[");
			bool flag = true;
			bool flag2 = true;
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				if (!flag2)
				{
					builder.Append(",");
				}
				if (!JSON.SerializeValue(obj, builder))
				{
					builder.Append("null");
					flag = false;
				}
				flag2 = false;
			}
			if (enumerator is IDisposable)
			{
				IDisposable disposable = (IDisposable)enumerator;
				disposable.Dispose();
			}
			builder.Append("]");
			return flag;
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00022B30 File Offset: 0x00020D30
		private static bool SerializeValue(object value, StringBuilder builder)
		{
			if (value == null)
			{
				builder.Append("null");
				return true;
			}
			if (value is JSON.Fragment)
			{
				JSON.Fragment fragment = (JSON.Fragment)value;
				builder.Append(fragment.JsonString);
				return true;
			}
			if (value is string)
			{
				JSON.SerializeString((string)value, builder);
				return true;
			}
			if (value is IDictionary)
			{
				return JSON.SerializeObject(value, builder);
			}
			if (value is ICollection)
			{
				return JSON.SerializeArray(value, builder);
			}
			if (value is Enum)
			{
				object obj = Convert.ChangeType(value, typeof(int));
				JSON.SerializeNumber(obj.ToString(), builder);
				return true;
			}
			if (value is bool)
			{
				bool flag = (bool)value;
				builder.Append((!flag) ? "false" : "true");
				return true;
			}
			if (JSON.IsNumeric(value))
			{
				JSON.SerializeNumber(value.ToString(), builder);
				return true;
			}
			Debug.LogError("Failed to serialize type: " + value.GetType(), new object[0]);
			return false;
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00022C40 File Offset: 0x00020E40
		private static void SerializeString(string aString, StringBuilder builder)
		{
			builder.Append("\"");
			foreach (char c in aString.ToCharArray())
			{
				if (c == '"')
				{
					builder.Append("\\\"");
				}
				else if (c == '\\')
				{
					builder.Append("\\\\");
				}
				else if (c == '\b')
				{
					builder.Append("\\b");
				}
				else if (c == '\f')
				{
					builder.Append("\\f");
				}
				else if (c == '\n')
				{
					builder.Append("\\n");
				}
				else if (c == '\r')
				{
					builder.Append("\\r");
				}
				else if (c == '\t')
				{
					builder.Append("\\t");
				}
				else
				{
					int num = (int)c;
					if (num >= 32 && num <= 126)
					{
						builder.Append(c);
					}
					else
					{
						builder.AppendFormat("\\u{0:X4}", num);
					}
				}
			}
			builder.Append("\"");
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00007F2D File Offset: 0x0000612D
		private static void SerializeNumber(string number, StringBuilder builder)
		{
			builder.Append(number);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00022D64 File Offset: 0x00020F64
		private static bool IsNumeric(object o)
		{
			double num;
			return o != null && double.TryParse(o.ToString(), out num);
		}

		// Token: 0x040002EC RID: 748
		private const int BUILDER_CAPACITY = 2048;

		// Token: 0x02000084 RID: 132
		public class Fragment
		{
			// Token: 0x06000483 RID: 1155 RVA: 0x00007F37 File Offset: 0x00006137
			public Fragment(string json)
			{
				this.JsonString = json;
			}

			// Token: 0x17000065 RID: 101
			// (get) Token: 0x06000484 RID: 1156 RVA: 0x00007F46 File Offset: 0x00006146
			// (set) Token: 0x06000485 RID: 1157 RVA: 0x00007F4E File Offset: 0x0000614E
			public string JsonString { get; private set; }
		}

		// Token: 0x02000085 RID: 133
		private enum Token
		{
			// Token: 0x040002EF RID: 751
			None,
			// Token: 0x040002F0 RID: 752
			CurlyOpen,
			// Token: 0x040002F1 RID: 753
			CurlyClose,
			// Token: 0x040002F2 RID: 754
			SquaredOpen,
			// Token: 0x040002F3 RID: 755
			SquaredClose,
			// Token: 0x040002F4 RID: 756
			Colon,
			// Token: 0x040002F5 RID: 757
			Comma,
			// Token: 0x040002F6 RID: 758
			String,
			// Token: 0x040002F7 RID: 759
			Number,
			// Token: 0x040002F8 RID: 760
			True,
			// Token: 0x040002F9 RID: 761
			False,
			// Token: 0x040002FA RID: 762
			Null
		}
	}
}
