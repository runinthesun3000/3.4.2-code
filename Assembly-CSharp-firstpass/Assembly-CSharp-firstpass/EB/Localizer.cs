using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace EB
{
	// Token: 0x0200008C RID: 140
	public static class Localizer
	{
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00008035 File Offset: 0x00006235
		public static Dictionary<string, string> Strings
		{
			get
			{
				return Localizer._strings;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000803C File Offset: 0x0000623C
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00008043 File Offset: 0x00006243
		public static Language Current { get; private set; }

		// Token: 0x0600049C RID: 1180 RVA: 0x0000804B File Offset: 0x0000624B
		public static void Clear()
		{
			Localizer._status.Clear();
			Localizer._strings.Clear();
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00023438 File Offset: 0x00021638
		public static IDictionary LoadAllFromResouces(Language locale, bool loadCommon)
		{
			string sparxLanguageCode = Localizer.GetSparxLanguageCode(locale);
			Localizer.Current = locale;
			if (loadCommon)
			{
				foreach (TextAsset textAsset in Assets.LoadAll("Languages/common", typeof(TextAsset)))
				{
					string @string = Encoding.GetString(textAsset.bytes);
					Localizer.LoadStringsInternal(@string);
					Assets.Unload(textAsset);
				}
			}
			foreach (TextAsset textAsset2 in Assets.LoadAll("Languages/" + sparxLanguageCode, typeof(TextAsset)))
			{
				string string2 = Encoding.GetString(textAsset2.bytes);
				Localizer.LoadStringsInternal(string2);
				Assets.Unload(textAsset2);
			}
			return Localizer._strings;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0002350C File Offset: 0x0002170C
		public static void Dump()
		{
			foreach (string text in Localizer._strings.Keys)
			{
				Debug.Log(string.Concat(new string[]
				{
					"String (",
					text,
					") ",
					Encoding.ToHexString(Encoding.GetBytes(text), 0),
					" ",
					Localizer._strings[text]
				}), new object[0]);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x000235B4 File Offset: 0x000217B4
		public static string GetLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.LanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00023634 File Offset: 0x00021834
		public static string GetSparxLanguageCode(Language locale)
		{
			foreach (KeyValuePair<string, Language> keyValuePair in Symbols.OldLanguageCode)
			{
				if (keyValuePair.Value == locale)
				{
					return keyValuePair.Key;
				}
			}
			return locale.ToString().ToLower();
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x000236B4 File Offset: 0x000218B4
		public static Hashtable LoadStrings(Language locale, string database)
		{
			Localizer.Current = locale;
			string sparxLanguageCode = Localizer.GetSparxLanguageCode(locale);
			string text = "Languages/" + sparxLanguageCode + "/" + database;
			TextAsset textAsset = (TextAsset)Assets.Load(text, typeof(TextAsset));
			if (textAsset != null)
			{
				string @string = Encoding.GetString(textAsset.bytes);
				Hashtable hashtable = Localizer.LoadStringsInternal(@string);
				Debug.Log(string.Concat(new object[] { "Localizer loaded ", hashtable.Count, " strings for database ", database }), new object[0]);
				Assets.Unload(textAsset);
				return hashtable;
			}
			Debug.LogWarning(string.Concat(new object[] { "Failed to load local: ", locale, " for database ", database }), new object[0]);
			return null;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00023790 File Offset: 0x00021990
		public static bool HasString(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			bool flag;
			lock (strings)
			{
				flag = Localizer._strings.ContainsKey(id);
			}
			return flag;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000237D8 File Offset: 0x000219D8
		public static bool GetString(string id, out string value)
		{
			if (string.IsNullOrEmpty(id))
			{
				Debug.LogError("empty or null string id", new object[0]);
				value = "MS_NULL";
				return false;
			}
			if (Localizer.ShowStringIds)
			{
				value = id;
				return true;
			}
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				if (Localizer._strings.TryGetValue(id, out value))
				{
					return true;
				}
			}
			Debug.LogWarning("Missing String (" + id + ") ", new object[0]);
			value = "MS_" + id;
			return false;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00023884 File Offset: 0x00021A84
		public static string GetString(string id)
		{
			string text;
			Localizer.GetString(id, out text);
			return text;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0002389C File Offset: 0x00021A9C
		public static LocStatus GetStatus(string id)
		{
			Dictionary<string, string> strings = Localizer._strings;
			lock (strings)
			{
				LocStatus locStatus;
				if (Localizer._status.TryGetValue(id, out locStatus))
				{
					return locStatus;
				}
			}
			return LocStatus.Missing;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000238F0 File Offset: 0x00021AF0
		public static Color GetColor(string id)
		{
			switch (Localizer.GetStatus(id))
			{
			case LocStatus.Missing:
				return Color.red;
			case LocStatus.Placeholder:
				return Color.yellow;
			case LocStatus.For_Translation:
				return Color.yellow;
			case LocStatus.Translated:
				return Color.blue;
			}
			return Color.white;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00008061 File Offset: 0x00006261
		public static string Format(string id, params object[] args)
		{
			if (Localizer.ShowStringIds)
			{
				return Localizer.GetString(id);
			}
			return string.Format(Localizer._provider, Localizer.GetString(id), args);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00023944 File Offset: 0x00021B44
		private static Hashtable LoadStringsInternal(string data)
		{
			LocFile locFile = new LocFile(Localizer._strings, Localizer._status);
			return locFile.Read(data);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00023968 File Offset: 0x00021B68
		public static string FormatTimeHundredthsSeconds(int totalHundredthsSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalHundredthsSeconds / 100));
			int num2 = totalHundredthsSeconds - totalHundredthsSeconds * 100;
			int num3 = Mathf.FloorToInt((float)(num / 60));
			return string.Concat(new string[]
			{
				(num3 >= 10 || num3 < 0) ? string.Empty : "0",
				(num3 <= 0) ? string.Empty : (num3.ToString() + "+"),
				(num >= 10 || num < 0 || num3 <= 0) ? string.Empty : "0",
				num.ToString(),
				":",
				((totalHundredthsSeconds % 100 >= 10) ? (string.Empty + totalHundredthsSeconds % 100) : "0").ToString()
			});
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00023A54 File Offset: 0x00021C54
		public static string FormatTime(int totalSeconds, bool showSeconds)
		{
			int num = Mathf.FloorToInt((float)(totalSeconds / 3600));
			int num2 = totalSeconds - num * 3600;
			int num3 = Mathf.FloorToInt((float)(num2 / 60));
			string text = ((num <= 0) ? string.Empty : (num.ToString() + ":")) + ((num3 >= 10 || num3 < 0 || num <= 0) ? string.Empty : "0") + num3.ToString();
			if (showSeconds)
			{
				text = text + ":" + ((totalSeconds % 60 >= 10) ? string.Empty : "0") + (totalSeconds % 60).ToString();
			}
			return text;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00023B14 File Offset: 0x00021D14
		public static string FormatNumber(float value, bool removeDecimal)
		{
			if (Localizer._culture == null)
			{
				Localizer._culture = new CultureInfo("en-US");
			}
			string text = string.Format(Localizer._culture, "{0:N}", new object[] { value });
			if (removeDecimal)
			{
				int num = text.IndexOf('.');
				if (num >= 0)
				{
					return text.Substring(0, num);
				}
			}
			return text;
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00023B7C File Offset: 0x00021D7C
		public static string FormatDuration(int seconds, bool showSeconds)
		{
			string text = string.Empty;
			showSeconds = showSeconds || seconds < 60;
			if (seconds >= 86400)
			{
				int num = seconds / 86400;
				if (num > 1)
				{
					text += string.Format("{0} days ", num);
				}
				else
				{
					text += "1 day ";
				}
				seconds %= 86400;
			}
			if (seconds >= 3600)
			{
				int num2 = seconds / 3600;
				if (num2 > 1)
				{
					text += string.Format("{0} hours ", num2);
				}
				else
				{
					text += "1 hour ";
				}
				seconds %= 3600;
			}
			if (seconds >= 60)
			{
				int num3 = seconds / 60;
				if (num3 > 1)
				{
					text += string.Format("{0} minutes ", num3);
				}
				else
				{
					text += "1 minute ";
				}
				seconds %= 60;
			}
			if (seconds > 0 && showSeconds)
			{
				if (seconds > 1)
				{
					text += string.Format("{0} seconds ", seconds);
				}
				else
				{
					text += "1 second";
				}
			}
			return text.Trim();
		}

		// Token: 0x0400033C RID: 828
		private const int SecondsInMin = 60;

		// Token: 0x0400033D RID: 829
		private const int SecondsInHour = 3600;

		// Token: 0x0400033E RID: 830
		private const int SecondsInDay = 86400;

		// Token: 0x0400033F RID: 831
		public static bool ShowStatuses = false;

		// Token: 0x04000340 RID: 832
		public static bool ShowStringIds = false;

		// Token: 0x04000341 RID: 833
		private static Dictionary<string, string> _strings = new Dictionary<string, string>();

		// Token: 0x04000342 RID: 834
		public static Dictionary<string, LocStatus> _status = new Dictionary<string, LocStatus>();

		// Token: 0x04000343 RID: 835
		private static Localizer.FormatProvider _provider = new Localizer.FormatProvider();

		// Token: 0x04000344 RID: 836
		private static CultureInfo _culture = null;

		// Token: 0x0200008D RID: 141
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x060004AE RID: 1198 RVA: 0x00007BE7 File Offset: 0x00005DE7
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x060004AF RID: 1199 RVA: 0x00023CBC File Offset: 0x00021EBC
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
				}
				else
				{
					text = "null";
				}
				if (text.StartsWith("ID_"))
				{
					text = Localizer.GetString(text);
				}
				return text;
			}
		}
	}
}
