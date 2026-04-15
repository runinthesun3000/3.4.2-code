using System;

namespace EB
{
	// Token: 0x020000AD RID: 173
	public class Uri
	{
		// Token: 0x06000555 RID: 1365 RVA: 0x000085DE File Offset: 0x000067DE
		public Uri(string url)
		{
			this.Parse(url);
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000085FA File Offset: 0x000067FA
		public Uri()
		{
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000557 RID: 1367 RVA: 0x0000860E File Offset: 0x0000680E
		public string Protocol
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000860E File Offset: 0x0000680E
		public string Scheme
		{
			get
			{
				return this.GetComponent(Uri.Component.Protocol, string.Empty);
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x0000861C File Offset: 0x0000681C
		public string User
		{
			get
			{
				return this.GetComponent(Uri.Component.User, string.Empty);
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0000862A File Offset: 0x0000682A
		public string Password
		{
			get
			{
				return this.GetComponent(Uri.Component.Password, string.Empty);
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600055B RID: 1371 RVA: 0x00008638 File Offset: 0x00006838
		public string Host
		{
			get
			{
				return this.GetComponent(Uri.Component.Host, string.Empty);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x00008646 File Offset: 0x00006846
		public string Query
		{
			get
			{
				return this.GetComponent(Uri.Component.Query, string.Empty);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x00008654 File Offset: 0x00006854
		public string Path
		{
			get
			{
				return this.GetComponent(Uri.Component.Path, "/");
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x00025D04 File Offset: 0x00023F04
		public int Port
		{
			get
			{
				return int.Parse(this.GetComponent(Uri.Component.Port, this.GetDefaultPort().ToString()));
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00025D2C File Offset: 0x00023F2C
		public string HostAndPort
		{
			get
			{
				string text = this.Host;
				if (this.Port != this.GetDefaultPort())
				{
					text = text + ":" + this.Port;
				}
				return text;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00025D6C File Offset: 0x00023F6C
		public string PathAndQuery
		{
			get
			{
				string text = this.Path;
				if (!string.IsNullOrEmpty(this.Query))
				{
					text = text + '?' + this.Query;
				}
				return text;
			}
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00025DA8 File Offset: 0x00023FA8
		public bool Parse(string url)
		{
			this.SetComponent(Uri.Component.Original, url);
			int num = url.IndexOf(':');
			if (num <= 0)
			{
				Debug.LogError("failed to parse protocol " + url, new object[0]);
				return false;
			}
			string text = url.Substring(0, num);
			this.SetComponent(Uri.Component.Protocol, text);
			url = url.Substring(num);
			if (!url.StartsWith("://"))
			{
				Debug.LogError("failed to parse protocol " + url, new object[0]);
				return false;
			}
			url = url.Substring(3);
			int num2 = url.IndexOf('/');
			int num3 = url.IndexOf('@');
			if (num3 >= 0 && (num2 < 0 || num2 > num3))
			{
				string text2 = url.Substring(0, num3);
				url = url.Substring(num3 + 1);
				num = text2.IndexOf(':');
				if (num >= 0)
				{
					this.SetComponent(Uri.Component.User, text2.Substring(0, num));
					this.SetComponent(Uri.Component.User, text2.Substring(num + 1));
				}
				else
				{
					this.SetComponent(Uri.Component.User, text2);
				}
			}
			num = url.IndexOfAny(new char[] { '/', '?', ':' });
			if (num < 0)
			{
				this.SetComponent(Uri.Component.Host, url);
			}
			else
			{
				this.SetComponent(Uri.Component.Host, url.Substring(0, num));
				char c = url[num];
				url = url.Substring(num + 1);
				if (c == ':')
				{
					num = url.IndexOfAny(new char[] { '/', '?' });
					string text3 = string.Empty;
					if (num < 0)
					{
						text3 = url;
						url = string.Empty;
					}
					else
					{
						text3 = url.Substring(0, num);
						url = url.Substring(num + 1);
					}
					int num4 = 0;
					if (!int.TryParse(text3, out num4))
					{
						Debug.LogError("failed to parse port " + url, new object[0]);
						return false;
					}
					this.SetComponent(Uri.Component.Port, num4.ToString());
				}
				num = url.IndexOf('?');
				if (num < 0)
				{
					this.SetComponent(Uri.Component.Path, "/" + url);
				}
				else
				{
					this.SetComponent(Uri.Component.Path, "/" + url.Substring(0, num));
					this.SetComponent(Uri.Component.Query, url.Substring(num + 1));
				}
			}
			return true;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00025FDC File Offset: 0x000241DC
		public int GetDefaultPort()
		{
			string protocol = this.Protocol;
			switch (protocol)
			{
			case "http":
			case "ws":
				return 80;
			case "https":
			case "wss":
				return 443;
			case "ssh":
				return 22;
			case "ftp":
				return 21;
			}
			return 0;
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00026094 File Offset: 0x00024294
		public void Print()
		{
			for (int i = 0; i < this._components.Length; i++)
			{
				Debug.Log("Component {0}:{1}", new object[]
				{
					(Uri.Component)i,
					this._components[i]
				});
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x000260E0 File Offset: 0x000242E0
		public override string ToString()
		{
			string text = this.Protocol + "://";
			if (!string.IsNullOrEmpty(this.User))
			{
				text += this.User;
				if (!string.IsNullOrEmpty(this.Password))
				{
					text = text + ":" + this.Password;
				}
				text += "@";
			}
			text += this.HostAndPort;
			return text + this.PathAndQuery;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00008662 File Offset: 0x00006862
		public void SetComponent(Uri.Component c, string value)
		{
			this._components[(int)c] = value;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00026164 File Offset: 0x00024364
		public string GetComponent(Uri.Component c, string def)
		{
			string text = this._components[(int)c];
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			return def;
		}

		// Token: 0x04000378 RID: 888
		private string[] _components = new string[8];

		// Token: 0x020000AE RID: 174
		public enum Component
		{
			// Token: 0x0400037B RID: 891
			Original,
			// Token: 0x0400037C RID: 892
			Protocol,
			// Token: 0x0400037D RID: 893
			User,
			// Token: 0x0400037E RID: 894
			Password,
			// Token: 0x0400037F RID: 895
			Host,
			// Token: 0x04000380 RID: 896
			Port,
			// Token: 0x04000381 RID: 897
			Path,
			// Token: 0x04000382 RID: 898
			Query,
			// Token: 0x04000383 RID: 899
			Count
		}
	}
}
