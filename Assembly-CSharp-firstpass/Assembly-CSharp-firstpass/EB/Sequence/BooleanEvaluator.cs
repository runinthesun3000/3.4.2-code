using System;
using System.Collections.Generic;

namespace EB.Sequence
{
	// Token: 0x02000135 RID: 309
	public class BooleanEvaluator
	{
		// Token: 0x06000819 RID: 2073 RVA: 0x000304EC File Offset: 0x0002E6EC
		public static bool Evaluate(string expression)
		{
			string text = expression.ToUpper().Replace("FALSE", "0").Replace("TRUE", "1");
			text = text.Replace("AND", "&&").Replace("OR", "||").Replace(" ", string.Empty);
			text = text.Replace("!0", "1");
			text = text.Replace("!1", "0");
			Dictionary<string, string> rules = BooleanEvaluator.GetRules();
			while (text.Length > 1)
			{
				bool flag = false;
				foreach (KeyValuePair<string, string> keyValuePair in rules)
				{
					if (text.Contains(keyValuePair.Key))
					{
						text = text.Replace(keyValuePair.Key, keyValuePair.Value);
						flag = true;
					}
					if (flag)
					{
						text = text.Replace("!(0)", "(1)");
						text = text.Replace("!(1)", "(0)");
					}
				}
				if (!flag)
				{
					break;
				}
			}
			if (text == "0")
			{
				return false;
			}
			if (text == "1")
			{
				return true;
			}
			throw new Exception("Couldn't evaluate expression: " + expression);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0003065C File Offset: 0x0002E85C
		private static Dictionary<string, string> GetRules()
		{
			return new Dictionary<string, string>
			{
				{ "(0)", "0" },
				{ "(1)", "1" },
				{ "0&&0", "0" },
				{ "0&&1", "0" },
				{ "1&&0", "0" },
				{ "1&&1", "1" },
				{ "0||0", "0" },
				{ "0||1", "1" },
				{ "1||0", "1" },
				{ "1||1", "1" }
			};
		}
	}
}
