using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace EB
{
	// Token: 0x02000095 RID: 149
	public static class QueryString
	{
		// Token: 0x060004D1 RID: 1233 RVA: 0x000244B0 File Offset: 0x000226B0
		public static Hashtable Parse(string query)
		{
			Hashtable hashtable = new Hashtable();
			int num = query.IndexOf('?');
			if (num >= 0)
			{
				query = query.Substring(num + 1);
			}
			foreach (string text in query.Split(new char[] { '&' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string[] array2 = text.Split(new char[] { '=' });
				string text2 = WWW.UnEscapeURL(array2[0]);
				if (array2.Length == 1)
				{
					hashtable[text2] = string.Empty;
				}
				else if (array2.Length == 2)
				{
					hashtable[text2] = WWW.UnEscapeURL(array2[1]);
				}
			}
			return hashtable;
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00024564 File Offset: 0x00022764
		public static string Escape(string str)
		{
			string text = string.Empty;
			foreach (char c in str)
			{
				if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.' || c == '!' || c == '~' || c == '*' || c == '\'' || c == '(' || c == ')')
				{
					text += c;
				}
				else
				{
					text += string.Format("%{0:X2}", (int)c);
				}
			}
			return text;
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00024638 File Offset: 0x00022838
		public static string Stringify(Hashtable data)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = true;
			foreach (object obj in data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = QueryString.Escape(dictionaryEntry.Key.ToString()) + '=' + QueryString.Escape(dictionaryEntry.Value.ToString());
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x000246F0 File Offset: 0x000228F0
		public static string StringifySorted(Hashtable data)
		{
			StringBuilder stringBuilder = new StringBuilder(2048);
			bool flag = true;
			List<string> list = new List<string>(data.Keys.Count);
			foreach (object obj in data.Keys)
			{
				list.Add(obj.ToString());
			}
			list.Sort();
			foreach (string text in list)
			{
				string text2 = data[text].ToString();
				string text3 = QueryString.Escape(text) + '=' + QueryString.Escape(text2);
				if (!flag)
				{
					stringBuilder.Append('&');
				}
				flag = false;
				stringBuilder.Append(text3);
			}
			return stringBuilder.ToString();
		}
	}
}
