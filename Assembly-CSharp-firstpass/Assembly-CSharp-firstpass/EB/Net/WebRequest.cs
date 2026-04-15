using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using Ionic.Zlib;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000F1 RID: 241
	public class WebRequest
	{
		// Token: 0x060006D9 RID: 1753 RVA: 0x0002C64C File Offset: 0x0002A84C
		public WebRequest(string url)
		{
			url = this.GetUrl(url);
			this._url = url;
			this._uri = new Uri(url);
			this._method = "GET";
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0002C6A8 File Offset: 0x0002A8A8
		public WebRequest(string url, byte[] postData, Hashtable headers)
		{
			url = this.GetUrl(url);
			this._url = url;
			this._uri = new Uri(url);
			this._method = "POST";
			foreach (object obj in headers)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				this._requestHeaders[dictionaryEntry.Key.ToString()] = dictionaryEntry.Value.ToString();
			}
			this._requestHeaders["Content-Length"] = postData.Length.ToString();
			this._body = postData;
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Dispose()
		{
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x000094FE File Offset: 0x000076FE
		public string url
		{
			get
			{
				return this._url;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060006DE RID: 1758 RVA: 0x00009506 File Offset: 0x00007706
		public Dictionary<string, string> responseHeaders
		{
			get
			{
				return this._responseHeaders;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0000950E File Offset: 0x0000770E
		public bool isDone
		{
			get
			{
				return this._done;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060006E0 RID: 1760 RVA: 0x00009516 File Offset: 0x00007716
		// (set) Token: 0x060006E1 RID: 1761 RVA: 0x0000951E File Offset: 0x0000771E
		public Action<byte[]> OnDataCallback { get; set; }

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x00009527 File Offset: 0x00007727
		// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0000952F File Offset: 0x0000772F
		public Action<WebRequest> OnHeaders { get; set; }

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x00009538 File Offset: 0x00007738
		// (set) Token: 0x060006E5 RID: 1765 RVA: 0x00009540 File Offset: 0x00007740
		public int statusCode { get; set; }

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00009549 File Offset: 0x00007749
		// (set) Token: 0x060006E7 RID: 1767 RVA: 0x00009551 File Offset: 0x00007751
		public string statusText { get; set; }

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0000955A File Offset: 0x0000775A
		public byte[] bytes
		{
			get
			{
				return this._data.ToArray();
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00009567 File Offset: 0x00007767
		public int size
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0002C794 File Offset: 0x0002A994
		public int responseTime
		{
			get
			{
				if (this.statusCode == 200)
				{
					return (int)(this._headersReceived - this._requestSent).TotalMilliseconds;
				}
				return -1;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00009574 File Offset: 0x00007774
		public string text
		{
			get
			{
				if (this._data != null && this._data.Count > 0)
				{
					return Encoding.UTF8.GetString(this._data.ToArray());
				}
				return null;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x000095A9 File Offset: 0x000077A9
		public string error
		{
			get
			{
				if (this._error != null)
				{
					return this._error;
				}
				if (this.statusCode != 200)
				{
					return string.Format("Non-200 error ({0})", this.statusCode);
				}
				return null;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x000095E4 File Offset: 0x000077E4
		private string connectionKey
		{
			get
			{
				return this._uri.HostAndPort;
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00008FD0 File Offset: 0x000071D0
		private string GetUrl(string url)
		{
			return url;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0002C7D0 File Offset: 0x0002A9D0
		public void Start()
		{
			if (WebRequest._randomSeed == 0)
			{
				WebRequest._randomSeed = global::UnityEngine.Random.Range(0, int.MaxValue);
			}
			if (WebRequest._pool == null)
			{
				WebRequest._pool = new ThreadPool(1);
			}
			WebRequest._pool.Queue(new Action<object>(this.ThreadTask), this);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0002C824 File Offset: 0x0002AA24
		private void ThreadTask(object ignore)
		{
			ITcpClient tcpClient = null;
			try
			{
				tcpClient = this.GetClient();
				if (this.Connect(tcpClient))
				{
					if (this.WriteRequest(tcpClient))
					{
						this.ReadResponse(tcpClient);
					}
				}
				else
				{
					WebRequest._connectionFailures++;
				}
			}
			catch (Exception ex)
			{
				WebRequest._connectionFailures++;
				this.Error(ex.Message, new object[0]);
			}
			if (tcpClient != null)
			{
				this.ReturnClient(tcpClient);
			}
			this._done = true;
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0002C8B8 File Offset: 0x0002AAB8
		private ITcpClient GetClient()
		{
			Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
			lock (connections)
			{
				List<ITcpClient> list = null;
				if (WebRequest._connections.TryGetValue(this.connectionKey, out list))
				{
					list.RemoveAll(delegate(ITcpClient client)
					{
						if (!client.Connected || Time.Since(client.LastTime) >= 45)
						{
							client.Close();
							return true;
						}
						return false;
					});
					if (list.Count > 0)
					{
						ITcpClient tcpClient = list[list.Count - 1];
						list.RemoveAt(list.Count - 1);
						return tcpClient;
					}
				}
			}
			return TcpClientFactory.Create(this._uri.Scheme == "https");
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0002C978 File Offset: 0x0002AB78
		private void ReturnClient(ITcpClient client)
		{
			try
			{
				if (this.statusCode == 200 && client.Connected && this.GetResponseHeader("Connection") != "close" && string.IsNullOrEmpty(this._error))
				{
					Dictionary<string, List<ITcpClient>> connections = WebRequest._connections;
					lock (connections)
					{
						List<ITcpClient> list = null;
						if (!WebRequest._connections.TryGetValue(this.connectionKey, out list))
						{
							list = new List<ITcpClient>();
							WebRequest._connections[this.connectionKey] = list;
						}
						list.Add(client);
					}
				}
				else
				{
					client.Close();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0002CA4C File Offset: 0x0002AC4C
		private bool Connect(ITcpClient client)
		{
			if (client.Connected)
			{
				return true;
			}
			Debug.Log(string.Concat(new object[]
			{
				"Connecting to ",
				this._uri.Host,
				" on port ",
				this._uri.Port
			}), new object[0]);
			if (!client.Connect(this._uri.Host, this._uri.Port, 5000))
			{
				client.Close();
				this.Error("Connect failed", new object[0]);
				return false;
			}
			client.ReadTimeout = 25000;
			client.WriteTimeout = 10000;
			WebRequest._connectionFailures = 0;
			return true;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0002CB0C File Offset: 0x0002AD0C
		private void Error(string fmt, params object[] args)
		{
			WebRequest._randomSeed = 0;
			if (args.Length > 0)
			{
				this._error = string.Format(fmt, args);
			}
			else
			{
				this._error = fmt;
			}
			Debug.LogError("http error: (" + this.url + "): " + this._error, new object[0]);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002CB68 File Offset: 0x0002AD68
		private void AddData(byte[] bytes)
		{
			if (this.OnDataCallback != null)
			{
				this.OnDataCallback(bytes);
			}
			else if (bytes != null && bytes.Length > 0)
			{
				foreach (byte b in bytes)
				{
					this._data.Add(b);
				}
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002CBC8 File Offset: 0x0002ADC8
		private byte[] Decompress(byte[] src)
		{
			MemoryStream memoryStream = new MemoryStream(src);
			GZipStream gzipStream = new GZipStream(memoryStream, CompressionMode.Decompress);
			MemoryStream memoryStream2 = new MemoryStream(src.Length * 5);
			byte[] array = new byte[4096];
			for (;;)
			{
				int num = gzipStream.Read(array, 0, array.Length);
				if (num == 0)
				{
					break;
				}
				memoryStream2.Write(array, 0, num);
			}
			return memoryStream2.ToArray();
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000095F1 File Offset: 0x000077F1
		private bool WriteRequest(ITcpClient stream)
		{
			if (!this.WriteHeaders(stream))
			{
				return false;
			}
			if (this._body != null && this._body.Length > 0)
			{
				return this.WriteRequestBody(stream);
			}
			this._requestSent = DateTime.Now;
			return true;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002CC28 File Offset: 0x0002AE28
		private bool WriteHeaders(ITcpClient stream)
		{
			this._requestHeaders["Host"] = this._uri.Host;
			if (this.OnDataCallback == null)
			{
				this._requestHeaders["Accept-Encoding"] = "gzip";
			}
			this._requestHeaders["User-Agent"] = "Sparx/1.0";
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("{0} {1} HTTP/1.1\r\n", this._method, this._uri.PathAndQuery);
			foreach (KeyValuePair<string, string> keyValuePair in this._requestHeaders)
			{
				stringBuilder.AppendFormat("{0}:{1}\r\n", keyValuePair.Key, keyValuePair.Value);
			}
			stringBuilder.Append("\r\n");
			byte[] bytes = Encoding.UTF8.GetBytes(stringBuilder.ToString());
			stream.Write(bytes, 0, bytes.Length);
			return true;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0000962E File Offset: 0x0000782E
		private bool WriteRequestBody(ITcpClient stream)
		{
			stream.Write(this._body, 0, this._body.Length);
			return true;
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002CD34 File Offset: 0x0002AF34
		private bool ReadResponse(ITcpClient stream)
		{
			string text = this.ReadLine(stream);
			if (!this.ParseStatus(text))
			{
				this.Error("Failed to parse status header: " + text, new object[0]);
				return false;
			}
			string text2;
			for (;;)
			{
				text2 = this.ReadLine(stream);
				if (text2.Length == 0)
				{
					break;
				}
				if (!this.ParseHeader(text2))
				{
					goto Block_3;
				}
			}
			if (this.OnHeaders != null)
			{
				this.OnHeaders(this);
			}
			this._headersReceived = DateTime.Now;
			bool flag;
			if (this.GetResponseHeader("Transfer-Encoding") == "chunked")
			{
				flag = this.ReadBodyChunked(stream);
			}
			else
			{
				flag = this.ReadBody(stream);
			}
			if (flag && this.GetResponseHeader("Content-Encoding") == "gzip")
			{
				byte[] array = this._data.ToArray();
				this._data = new List<byte>(array.Length * 5);
				foreach (byte b in this.Decompress(array))
				{
					this._data.Add(b);
				}
			}
			return flag;
			Block_3:
			this.Error("Failed to parse header: " + text2, new object[0]);
			return false;
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002CE78 File Offset: 0x0002B078
		private bool ReadBody(ITcpClient stream)
		{
			string responseHeader = this.GetResponseHeader("Content-Length");
			if (string.IsNullOrEmpty(responseHeader))
			{
				if (!(this.GetResponseHeader("Connection") == "close"))
				{
					this.Error("Missing Content-Length header!", new object[0]);
					return false;
				}
				List<byte> list = new List<byte>();
				byte[] array = new byte[1024];
				for (;;)
				{
					try
					{
						int num = stream.Read(array, 0, array.Length);
						if (num > 0)
						{
							for (int i = 0; i < num; i++)
							{
								list.Add(array[i]);
							}
						}
					}
					catch
					{
						break;
					}
				}
			}
			int j = 0;
			if (!int.TryParse(responseHeader, out j))
			{
				this.Error("Failed to read body, content length header is missing", new object[0]);
				return false;
			}
			if (j == 0)
			{
				Debug.LogWarning("Zero length response for url " + this.url, new object[0]);
				return true;
			}
			int num2 = 65536;
			while (j > 0)
			{
				int num3 = Mathf.Min(j, num2);
				this.AddData(this.Read(stream, num3));
				j -= num3;
			}
			return true;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0002CFB4 File Offset: 0x0002B1B4
		private bool ReadBodyChunked(ITcpClient stream)
		{
			for (;;)
			{
				int num = this.ReadChunk(stream);
				if (num < 0)
				{
					break;
				}
				if (num == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0002CFE4 File Offset: 0x0002B1E4
		private int ReadChunk(ITcpClient stream)
		{
			string text = this.ReadLine(stream);
			int num = 0;
			try
			{
				num = int.Parse(text, NumberStyles.HexNumber);
			}
			catch
			{
				this.Error("Failed to decoded chunked response, line:" + text, new object[0]);
				return -1;
			}
			if (num == 0)
			{
				this.ReadLine(stream);
				return 0;
			}
			byte[] array = this.Read(stream, num);
			this.AddData(array);
			this.ReadLine(stream);
			return array.Length;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0002D070 File Offset: 0x0002B270
		private byte[] Read(ITcpClient stream, int count)
		{
			byte[] array = new byte[count];
			int i = 0;
			DateTime dateTime = DateTime.Now + WebRequest._span;
			while (i < count)
			{
				int num = stream.Read(array, i, count - i);
				if (num < 0)
				{
					throw new IOException("Read Failed");
				}
				if (num == 0)
				{
					if (DateTime.Now > dateTime)
					{
						throw new IOException("Read Timed out");
					}
					Thread.Sleep(TimeSpan.FromMilliseconds(1.0));
				}
				else
				{
					dateTime = DateTime.Now + WebRequest._span;
					i += num;
				}
			}
			return array;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0002D110 File Offset: 0x0002B310
		private string ReadLine(ITcpClient s)
		{
			List<byte> list = new List<byte>(64);
			for (;;)
			{
				byte[] array = this.Read(s, 1);
				byte b = array[0];
				if (b == 10)
				{
					break;
				}
				if (b != 13)
				{
					list.Add(b);
				}
			}
			return Encoding.GetString(list.ToArray());
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0002D160 File Offset: 0x0002B360
		public string GetResponseHeader(string key)
		{
			string text;
			if (this._responseHeaders.TryGetValue(key.ToLower(), out text))
			{
				return text;
			}
			return string.Empty;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0002D18C File Offset: 0x0002B38C
		private bool ParseHeader(string header)
		{
			int num = header.IndexOf(':');
			if (num < 0)
			{
				Debug.LogError("Failed to parse header: " + header, new object[0]);
				return false;
			}
			string text = header.Substring(0, num).Trim().ToLower();
			string text2 = header.Substring(num + 1).Trim();
			this._responseHeaders[text] = text2;
			return true;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0002D1F4 File Offset: 0x0002B3F4
		private bool ParseStatus(string status)
		{
			string[] array = status.Split(new char[] { ' ' });
			if (array.Length < 3)
			{
				return false;
			}
			int num = 0;
			if (!int.TryParse(array[1], out num))
			{
				return false;
			}
			this.statusCode = num;
			this.statusText = array[2];
			for (int i = 3; i < array.Length; i++)
			{
				this.statusText = this.statusText + " " + array[3];
			}
			return true;
		}

		// Token: 0x04000492 RID: 1170
		private const int kReadTimeout = 25;

		// Token: 0x04000493 RID: 1171
		private const int kConnectionTimeout = 45;

		// Token: 0x04000494 RID: 1172
		private string _url;

		// Token: 0x04000495 RID: 1173
		private Uri _uri;

		// Token: 0x04000496 RID: 1174
		private Dictionary<string, string> _requestHeaders = new Dictionary<string, string>();

		// Token: 0x04000497 RID: 1175
		private Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

		// Token: 0x04000498 RID: 1176
		private string _method;

		// Token: 0x04000499 RID: 1177
		private byte[] _body;

		// Token: 0x0400049A RID: 1178
		private string _error;

		// Token: 0x0400049B RID: 1179
		private bool _done;

		// Token: 0x0400049C RID: 1180
		private List<byte> _data = new List<byte>();

		// Token: 0x0400049D RID: 1181
		private DateTime _requestSent;

		// Token: 0x0400049E RID: 1182
		private DateTime _headersReceived;

		// Token: 0x0400049F RID: 1183
		private static Dictionary<string, List<ITcpClient>> _connections = new Dictionary<string, List<ITcpClient>>();

		// Token: 0x040004A0 RID: 1184
		private static int _randomSeed = 0;

		// Token: 0x040004A1 RID: 1185
		private static int _connectionFailures = 0;

		// Token: 0x040004A2 RID: 1186
		private static ThreadPool _pool;

		// Token: 0x040004A3 RID: 1187
		private static TimeSpan _span = TimeSpan.FromSeconds(25.0);
	}
}
