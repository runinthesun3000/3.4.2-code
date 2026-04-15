using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace EB.Net
{
	// Token: 0x020000F5 RID: 245
	public class WebSocket : IDisposable
	{
		// Token: 0x06000704 RID: 1796 RVA: 0x0000966E File Offset: 0x0000786E
		public WebSocket()
		{
			this.PingTimeout = 10000;
		}

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000705 RID: 1797 RVA: 0x00009681 File Offset: 0x00007881
		// (remove) Token: 0x06000706 RID: 1798 RVA: 0x0000969A File Offset: 0x0000789A
		public event Action OnConnect;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000707 RID: 1799 RVA: 0x000096B3 File Offset: 0x000078B3
		// (remove) Token: 0x06000708 RID: 1800 RVA: 0x000096CC File Offset: 0x000078CC
		public event Action<string> OnError;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000709 RID: 1801 RVA: 0x000096E5 File Offset: 0x000078E5
		// (remove) Token: 0x0600070A RID: 1802 RVA: 0x000096FE File Offset: 0x000078FE
		public event Action<string> OnMessage;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x0600070B RID: 1803 RVA: 0x00009717 File Offset: 0x00007917
		// (remove) Token: 0x0600070C RID: 1804 RVA: 0x00009730 File Offset: 0x00007930
		public event Action<byte[]> OnData;

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00009749 File Offset: 0x00007949
		public WebSocketState State
		{
			get
			{
				return (this._impl == null) ? WebSocketState.None : this._impl._state;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x00009767 File Offset: 0x00007967
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x0000976F File Offset: 0x0000796F
		public int PingTimeout { get; set; }

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00009778 File Offset: 0x00007978
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00009780 File Offset: 0x00007980
		public int ActivityTimeout { get; set; }

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00009789 File Offset: 0x00007989
		public int Ping
		{
			get
			{
				return (this._impl == null) ? 0 : this._impl._ping;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x000097A7 File Offset: 0x000079A7
		private void DisposeImpl()
		{
			if (this._impl != null)
			{
				this._impl._running = false;
				this._impl = null;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000097C7 File Offset: 0x000079C7
		private void QueueFrame(WebSocket.WebSocketFrame frame)
		{
			if (this._impl != null)
			{
				this._impl.QueueFrame(frame);
			}
			else
			{
				this.Error("sending without connecting");
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x000097F0 File Offset: 0x000079F0
		public virtual void Dispose()
		{
			this.OnError = null;
			this.OnMessage = null;
			this.OnData = null;
			this.DisposeImpl();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0000980D File Offset: 0x00007A0D
		public void ConnectAsync(Uri uri, string protocol, byte[] key)
		{
			this.DisposeImpl();
			this._impl = new WebSocket.Impl(this);
			this._impl.Connect(uri, protocol, key);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0002D270 File Offset: 0x0002B470
		public void SendUTF8(string message)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 1,
				payload = Encoding.GetBytes(message)
			});
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0002D2A4 File Offset: 0x0002B4A4
		public void SendBinary(byte[] binary)
		{
			this.QueueFrame(new WebSocket.WebSocketFrame
			{
				fin = true,
				opcode = 2,
				payload = binary
			});
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0002D2D4 File Offset: 0x0002B4D4
		public void SendBinary(ArraySegment<byte> segment)
		{
			WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
			webSocketFrame.fin = true;
			webSocketFrame.opcode = 2;
			webSocketFrame.payload = new byte[segment.Count];
			Array.Copy(segment.Array, segment.Offset, webSocketFrame.payload, 0, segment.Count);
			this.QueueFrame(webSocketFrame);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0000982F File Offset: 0x00007A2F
		protected virtual void Error(string err)
		{
			Debug.LogError("WebSocketError: " + err, new object[0]);
			this.DisposeImpl();
			if (this.OnError != null)
			{
				this.OnError(err);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00009864 File Offset: 0x00007A64
		public void SendBinary(Buffer buffer)
		{
			this.SendBinary(buffer.ToArraySegment(false));
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000055D5 File Offset: 0x000037D5
		protected virtual void DidClose(WebSocket.Impl impl)
		{
		}

		// Token: 0x040004C2 RID: 1218
		private WebSocket.Impl _impl;

		// Token: 0x020000F6 RID: 246
		public class WebSocketFrame
		{
			// Token: 0x040004C9 RID: 1225
			public bool fin;

			// Token: 0x040004CA RID: 1226
			public bool rsv1;

			// Token: 0x040004CB RID: 1227
			public bool rsv2;

			// Token: 0x040004CC RID: 1228
			public bool rsv3;

			// Token: 0x040004CD RID: 1229
			public int opcode;

			// Token: 0x040004CE RID: 1230
			public int mask;

			// Token: 0x040004CF RID: 1231
			public byte[] payload;
		}

		// Token: 0x020000F7 RID: 247
		protected class Impl
		{
			// Token: 0x0600071E RID: 1822 RVA: 0x00009873 File Offset: 0x00007A73
			public Impl(WebSocket parent)
			{
				this._parent = parent;
			}

			// Token: 0x0600071F RID: 1823 RVA: 0x0002D330 File Offset: 0x0002B530
			public void Connect(Uri uri, string protocol, byte[] key)
			{
				this.GenerateKeyAndAccept(key);
				this._uri = uri;
				this._protocol = protocol;
				this._state = WebSocketState.Connecting;
				this._running = true;
				this._thread = new Thread(new ParameterizedThreadStart(this.DoConnectSafe), 262144);
				this._thread.Start();
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x0002D388 File Offset: 0x0002B588
			public void QueueFrame(WebSocket.WebSocketFrame frame)
			{
				Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
				lock (writeQueue)
				{
					this._writeQueue.Enqueue(frame);
				}
			}

			// Token: 0x06000721 RID: 1825 RVA: 0x000098A3 File Offset: 0x00007AA3
			private void Error(string err)
			{
				if (this.IsActive())
				{
					this._parent.Error(err);
				}
			}

			// Token: 0x06000722 RID: 1826 RVA: 0x000098BC File Offset: 0x00007ABC
			private bool IsActive()
			{
				return this._parent._impl == this;
			}

			// Token: 0x06000723 RID: 1827 RVA: 0x000098CC File Offset: 0x00007ACC
			private void OnConnect()
			{
				if (this.IsActive() && this._parent.OnConnect != null)
				{
					this._parent.OnConnect();
				}
			}

			// Token: 0x06000724 RID: 1828 RVA: 0x000098F9 File Offset: 0x00007AF9
			private void OnMessage(string message)
			{
				if (this.IsActive() && this._parent.OnMessage != null)
				{
					this._parent.OnMessage(message);
				}
			}

			// Token: 0x06000725 RID: 1829 RVA: 0x00009927 File Offset: 0x00007B27
			private void OnData(byte[] message)
			{
				if (this.IsActive() && this._parent.OnData != null)
				{
					this._parent.OnData(message);
				}
			}

			// Token: 0x06000726 RID: 1830 RVA: 0x0002D3CC File Offset: 0x0002B5CC
			private void DoConnectSafe(object state)
			{
				try
				{
					Thread.CurrentThread.Name = "websocket";
				}
				catch
				{
				}
				try
				{
					if (this.DoConnect() && this.SendUpgradeRequest())
					{
						this.MainLoop();
					}
				}
				catch (ThreadAbortException)
				{
				}
				catch (Exception ex)
				{
					this.Error("exception " + ex.ToString());
				}
				this._state = WebSocketState.None;
				Debug.Log("Disconnecting from socket " + this._uri, new object[0]);
				try
				{
					if (this._client != null)
					{
						this._client.Close();
					}
				}
				catch
				{
				}
				this._client = null;
				if (this._parent != null)
				{
					this._parent.DidClose(this);
				}
			}

			// Token: 0x06000727 RID: 1831 RVA: 0x0002D4CC File Offset: 0x0002B6CC
			private bool DoConnect()
			{
				this._client = TcpClientFactory.Create(this._uri.Scheme == "wss");
				Debug.Log(string.Concat(new object[]
				{
					"connect ",
					this._uri.Host,
					" ",
					this._uri.Port
				}), new object[0]);
				if (!this._client.Connect(this._uri.Host, this._uri.Port, 5000))
				{
					this._client.Close();
					this._client = null;
					this._state = WebSocketState.None;
					this.Error("failed to connect");
					return false;
				}
				this._client.ReadTimeout = 5000;
				this._client.WriteTimeout = 5000;
				return this._running;
			}

			// Token: 0x06000728 RID: 1832 RVA: 0x000293B4 File Offset: 0x000275B4
			private void AddRange(List<byte> dst, byte[] src)
			{
				foreach (byte b in src)
				{
					dst.Add(b);
				}
			}

			// Token: 0x06000729 RID: 1833 RVA: 0x0002D5C0 File Offset: 0x0002B7C0
			private void GenerateKeyAndAccept(byte[] key)
			{
				if (key == null)
				{
					key = Crypto.RandomBytes(64);
				}
				this._key = Convert.ToBase64String(key);
				List<byte> list = new List<byte>();
				this.AddRange(list, Encoding.GetBytes(this._key));
				this.AddRange(list, Encoding.GetBytes("258EAFA5-E914-47DA-95CA-C5AB0DC85B11"));
				byte[] array = Digest.Sha1().Hash(list.ToArray());
				this._accept = Convert.ToBase64String(array);
			}

			// Token: 0x0600072A RID: 1834 RVA: 0x0002D630 File Offset: 0x0002B830
			private string ReadLine(ITcpClient s)
			{
				List<byte> list = new List<byte>(64);
				byte[] array = new byte[1];
				for (;;)
				{
					if (s.Read(array, 0, 1) == 0)
					{
						Thread.Sleep(10);
					}
					else
					{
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
				}
				return Encoding.GetString(list.ToArray());
			}

			// Token: 0x0600072B RID: 1835 RVA: 0x0002D698 File Offset: 0x0002B898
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

			// Token: 0x0600072C RID: 1836 RVA: 0x0002D700 File Offset: 0x0002B900
			private string GetResponseHeader(string key)
			{
				string text;
				if (this._responseHeaders.TryGetValue(key.ToLower(), out text))
				{
					return text;
				}
				return string.Empty;
			}

			// Token: 0x0600072D RID: 1837 RVA: 0x0002D72C File Offset: 0x0002B92C
			private byte[] Read(int count)
			{
				byte[] array = new byte[count];
				int i = 0;
				while (i < count)
				{
					if (!this._running)
					{
						throw new Exception("Read aborted");
					}
					int num = this._client.Read(array, i, count - i);
					if (num < 0)
					{
						throw new Exception("Read Failed");
					}
					i += num;
					if (num == 0)
					{
						Thread.Sleep(10);
					}
				}
				return array;
			}

			// Token: 0x0600072E RID: 1838 RVA: 0x0002D79C File Offset: 0x0002B99C
			private short ReadInt16()
			{
				byte[] array = this.Read(2);
				Array.Reverse(array);
				return BitConverter.ToInt16(array, 0);
			}

			// Token: 0x0600072F RID: 1839 RVA: 0x0002D7C0 File Offset: 0x0002B9C0
			private int ReadInt32()
			{
				byte[] array = this.Read(4);
				Array.Reverse(array);
				return BitConverter.ToInt32(array, 0);
			}

			// Token: 0x06000730 RID: 1840 RVA: 0x0002D7E4 File Offset: 0x0002B9E4
			private long ReadInt64()
			{
				byte[] array = this.Read(8);
				Array.Reverse(array);
				return BitConverter.ToInt64(array, 0);
			}

			// Token: 0x06000731 RID: 1841 RVA: 0x0002D808 File Offset: 0x0002BA08
			private byte[] WriteInt16(short value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x06000732 RID: 1842 RVA: 0x0002D824 File Offset: 0x0002BA24
			private byte[] WriteInt32(int value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x06000733 RID: 1843 RVA: 0x0002D840 File Offset: 0x0002BA40
			private byte[] WriteInt64(long value)
			{
				byte[] bytes = BitConverter.GetBytes(value);
				Array.Reverse(bytes);
				return bytes;
			}

			// Token: 0x06000734 RID: 1844 RVA: 0x0002D85C File Offset: 0x0002BA5C
			private WebSocket.WebSocketFrame ReadFrame()
			{
				WebSocket.WebSocketFrame webSocketFrame = new WebSocket.WebSocketFrame();
				byte[] array = this.Read(2);
				byte b = array[0];
				byte b2 = array[1];
				webSocketFrame.fin = (b & 128) != 0;
				webSocketFrame.rsv1 = (b & 64) != 0;
				webSocketFrame.rsv2 = (b & 32) != 0;
				webSocketFrame.rsv3 = (b & 16) != 0;
				webSocketFrame.opcode = (int)(b & 15);
				bool flag = (b2 & 128) != 0;
				int num = (int)(b2 & 127);
				if ((webSocketFrame.opcode & 8) != 0 && num > 125)
				{
					throw new Exception("Protocol error, control frame not allow to have payload > 125");
				}
				if (num == 126)
				{
					num = (int)this.ReadInt16();
				}
				else if (num == 127)
				{
					num = (int)this.ReadInt64();
				}
				if (flag)
				{
					webSocketFrame.mask = this.ReadInt32();
				}
				webSocketFrame.payload = this.Read(num);
				return webSocketFrame;
			}

			// Token: 0x06000735 RID: 1845 RVA: 0x0002D94C File Offset: 0x0002BB4C
			private void WriteFrame(WebSocket.WebSocketFrame frame)
			{
				List<byte> list = new List<byte>();
				byte b = (byte)frame.opcode;
				if (frame.fin)
				{
					b |= 128;
				}
				list.Add(b);
				int num = ((frame.payload == null) ? 0 : frame.payload.Length);
				if (num <= 125)
				{
					list.Add((byte)(128 | num));
				}
				else if (num < 32767)
				{
					list.Add(254);
					this.AddRange(list, this.WriteInt16((short)num));
				}
				else
				{
					list.Add(byte.MaxValue);
					this.AddRange(list, this.WriteInt64((long)num));
				}
				frame.mask = this._random.Next();
				byte[] array = this.WriteInt32(frame.mask);
				this.AddRange(list, array);
				if (frame.payload != null)
				{
					for (int i = 0; i < frame.payload.Length; i++)
					{
						list.Add(frame.payload[i] ^ array[i % 4]);
					}
				}
				this._client.Write(list.ToArray(), 0, list.Count);
			}

			// Token: 0x06000736 RID: 1846 RVA: 0x0002DA78 File Offset: 0x0002BC78
			private bool SendUpgradeRequest()
			{
				string hostAndPort = this._uri.HostAndPort;
				string text = "http://" + hostAndPort;
				string text2 = string.Concat(new string[]
				{
					"GET ",
					this._uri.PathAndQuery,
					" HTTP/1.1\r\nUpgrade: WebSocket\r\nConnection: Upgrade\r\nHost: ",
					hostAndPort,
					"\r\nOrigin: ",
					text,
					"\r\nSec-WebSocket-Key: ",
					this._key,
					"\r\nSec-WebSocket-Protocol: ",
					this._protocol,
					"\r\nSec-WebSocket-Version: 13\r\n\r\n"
				});
				byte[] bytes = Encoding.GetBytes(text2);
				this._client.Write(bytes, 0, bytes.Length);
				string text3 = this.ReadLine(this._client);
				if (text3 != "HTTP/1.1 101 Switching Protocols")
				{
					throw new IOException("Invalid handshake response: " + text3);
				}
				while (this._running)
				{
					string text4 = this.ReadLine(this._client);
					if (text4.Length != 0)
					{
						if (this.ParseHeader(text4))
						{
							continue;
						}
						Debug.LogError("Failed to parse header: " + text4, new object[0]);
					}
					if (this.GetResponseHeader("connection").ToLower() != "upgrade")
					{
						throw new IOException("Unknow connection header: " + this.GetResponseHeader("connection"));
					}
					if (this.GetResponseHeader("upgrade").ToLower() != "websocket")
					{
						throw new IOException("Unknow upgrade header: " + this.GetResponseHeader("upgrade"));
					}
					if (this.GetResponseHeader("Sec-WebSocket-Accept") != this._accept)
					{
						throw new IOException("Unknow connection accpet key " + this.GetResponseHeader("Sec-WebSocket-Accept"));
					}
					this._state = WebSocketState.Open;
					this.OnConnect();
					return true;
				}
				return false;
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x0002DC60 File Offset: 0x0002BE60
			private int Since(DateTime dt)
			{
				return (int)(DateTime.Now - dt).TotalMilliseconds;
			}

			// Token: 0x06000738 RID: 1848 RVA: 0x0002DC84 File Offset: 0x0002BE84
			private bool NeedPing()
			{
				if (this._parent.PingTimeout == 0)
				{
					return false;
				}
				int num = this.Since(this._lastPing);
				int num2 = this._parent.PingTimeout / 2;
				return num > num2;
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x0002DCC8 File Offset: 0x0002BEC8
			private void CheckTimeout()
			{
				if (this._parent.PingTimeout > 0 && this.Since(this._lastRead) > this._parent.PingTimeout)
				{
					throw new IOException("connection timed out");
				}
				if (this._parent.ActivityTimeout > 0 && this.Since(this._lastActivity) > this._parent.ActivityTimeout)
				{
					Debug.Log("Closing idle connection", new object[0]);
					this._running = false;
				}
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0002DD54 File Offset: 0x0002BF54
			private void SendPing()
			{
				this._lastPing = DateTime.Now;
				this.WriteFrame(new WebSocket.WebSocketFrame
				{
					fin = true,
					opcode = 9
				});
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x0002DD88 File Offset: 0x0002BF88
			private void MainLoop()
			{
				this._lastPing = DateTime.Now;
				this._lastActivity = DateTime.Now;
				this._lastRead = DateTime.Now;
				while (this._running)
				{
					WebSocket.WebSocketFrame webSocketFrame = null;
					Queue<WebSocket.WebSocketFrame> writeQueue = this._writeQueue;
					lock (writeQueue)
					{
						if (this._writeQueue.Count > 0)
						{
							webSocketFrame = this._writeQueue.Dequeue();
						}
					}
					if (!this._client.Connected)
					{
						this.Error("Lost connection");
						return;
					}
					if (webSocketFrame != null)
					{
						this._lastActivity = DateTime.Now;
						this.WriteFrame(webSocketFrame);
					}
					else if (this._client.DataAvailable)
					{
						webSocketFrame = this.ReadFrame();
						int opcode = webSocketFrame.opcode;
						if (opcode != 1)
						{
							if (opcode != 2)
							{
								if (opcode != 9)
								{
									if (opcode == 10)
									{
										this._ping = this.Since(this._lastPing);
									}
								}
								else
								{
									this.WriteFrame(new WebSocket.WebSocketFrame
									{
										fin = true,
										opcode = 10
									});
								}
							}
							else
							{
								this._lastActivity = DateTime.Now;
								this.OnData(webSocketFrame.payload);
							}
						}
						else
						{
							this._lastActivity = DateTime.Now;
							this.OnMessage(Encoding.GetString(webSocketFrame.payload));
						}
						this._lastPing = DateTime.Now;
						this._lastRead = DateTime.Now;
					}
					else if (this.NeedPing())
					{
						this.SendPing();
					}
					else
					{
						this.CheckTimeout();
						Thread.Sleep(10);
					}
				}
			}

			// Token: 0x040004D0 RID: 1232
			public WebSocket _parent;

			// Token: 0x040004D1 RID: 1233
			public ITcpClient _client;

			// Token: 0x040004D2 RID: 1234
			public Uri _uri;

			// Token: 0x040004D3 RID: 1235
			public bool _running;

			// Token: 0x040004D4 RID: 1236
			public Thread _thread;

			// Token: 0x040004D5 RID: 1237
			public Random _random = new Random();

			// Token: 0x040004D6 RID: 1238
			public WebSocketState _state;

			// Token: 0x040004D7 RID: 1239
			public string _protocol;

			// Token: 0x040004D8 RID: 1240
			public int _ping;

			// Token: 0x040004D9 RID: 1241
			public DateTime _lastPing;

			// Token: 0x040004DA RID: 1242
			public DateTime _lastRead;

			// Token: 0x040004DB RID: 1243
			public DateTime _lastActivity;

			// Token: 0x040004DC RID: 1244
			public string _key;

			// Token: 0x040004DD RID: 1245
			public string _accept;

			// Token: 0x040004DE RID: 1246
			public Dictionary<string, string> _responseHeaders = new Dictionary<string, string>();

			// Token: 0x040004DF RID: 1247
			public Queue<WebSocket.WebSocketFrame> _writeQueue = new Queue<WebSocket.WebSocketFrame>();
		}
	}
}
