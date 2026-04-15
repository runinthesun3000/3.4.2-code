using System;
using System.Collections;
using System.Collections.Generic;

namespace EB
{
	// Token: 0x0200008B RID: 139
	public class LocFile
	{
		// Token: 0x06000490 RID: 1168 RVA: 0x00007F88 File Offset: 0x00006188
		public LocFile()
		{
			this._strings = new Dictionary<string, string>();
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00007FA6 File Offset: 0x000061A6
		public LocFile(Dictionary<string, string> values)
		{
			this._strings = values;
			this._status = new Dictionary<string, LocStatus>();
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00007FC0 File Offset: 0x000061C0
		public LocFile(Dictionary<string, string> values, Dictionary<string, LocStatus> status)
		{
			this._strings = values;
			this._status = status;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0002328C File Offset: 0x0002148C
		public string NextId(string prefix)
		{
			int num = 1;
			string text;
			for (;;)
			{
				text = string.Format("ID_{0}_{1}", prefix, num).ToUpper();
				if (!this._strings.ContainsKey(text))
				{
					break;
				}
				num++;
			}
			return text;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00007FD6 File Offset: 0x000061D6
		public void Add(string id, string value)
		{
			this._strings[id] = value;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000232D0 File Offset: 0x000214D0
		public LocStatus GetStatus(string id)
		{
			LocStatus locStatus;
			if (this._status.TryGetValue(id, out locStatus))
			{
				return locStatus;
			}
			return LocStatus.Missing;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00007FE5 File Offset: 0x000061E5
		public bool Get(string id, out string result)
		{
			if (!this._strings.TryGetValue(id, out result))
			{
				result = string.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000232F4 File Offset: 0x000214F4
		public Hashtable Read(string data)
		{
			Hashtable hashtable = new Hashtable();
			data = data.Replace("\r\n", "\n");
			string[] array = data.Split(new char[] { '\n' });
			foreach (string text in array)
			{
				if (text.Length <= 0 || text[0] != '#')
				{
					int num = text.IndexOf(',');
					if (num > 0)
					{
						string text2 = text.Substring(0, num);
						string text3 = text.Substring(num + 1);
						if (text2.StartsWith("ID_"))
						{
							string[] array3 = text2.Split(new char[] { '|' });
							text2 = array3[0];
							if (array3.Length > 1)
							{
								this._status[text2] = (LocStatus)((int)Enum.Parse(typeof(LocStatus), array3[1], true));
							}
							else
							{
								this._status[text2] = LocStatus.Source;
							}
							text3 = text3.Replace("\\n", "\n").Replace("\\t", "\t");
							this.Add(text2, text3);
							hashtable[text2] = text3;
						}
					}
				}
			}
			return hashtable;
		}

		// Token: 0x0400033A RID: 826
		private Dictionary<string, string> _strings;

		// Token: 0x0400033B RID: 827
		private Dictionary<string, LocStatus> _status;
	}
}
