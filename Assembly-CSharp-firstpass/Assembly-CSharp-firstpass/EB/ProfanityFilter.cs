using System;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x02000094 RID: 148
	public static class ProfanityFilter
	{
		// Token: 0x060004CE RID: 1230 RVA: 0x00024340 File Offset: 0x00022540
		public static void Init(string words)
		{
			foreach (string text in words.Split(new char[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
			{
				ProfanityFilter._naughtyList.Add(text);
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00024388 File Offset: 0x00022588
		public static bool IsOk(string text)
		{
			foreach (string text2 in ProfanityFilter._naughtyList)
			{
				string text3 = text2.Replace(" ", string.Empty);
				if (text.IndexOf(text2, StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf(text3, StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00024414 File Offset: 0x00022614
		public static string Filter(string text)
		{
			string text2 = text;
			foreach (string text3 in ProfanityFilter._naughtyList)
			{
				string text4 = new string('*', text3.Length);
				int num;
				while ((num = text2.IndexOf(text3, StringComparison.OrdinalIgnoreCase)) >= 0)
				{
					text2 = text2.Substring(0, num) + text4 + text2.Substring(num + text4.Length);
				}
			}
			return text2;
		}

		// Token: 0x04000353 RID: 851
		private static List<string> _naughtyList = new List<string>();
	}
}
