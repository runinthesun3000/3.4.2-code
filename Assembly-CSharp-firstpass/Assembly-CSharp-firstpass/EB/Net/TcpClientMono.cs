using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000EC RID: 236
	public class TcpClientMono : ITcpClient
	{
		// Token: 0x060006B6 RID: 1718 RVA: 0x0002BA84 File Offset: 0x00029C84
		public TcpClientMono(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientMono.RefCount++;
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0000936D File Offset: 0x0000756D
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x0002BAE0 File Offset: 0x00029CE0
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509Certificate2 x509Certificate = new X509Certificate2(certData);
				string text = Encoding.ToHexString(x509Certificate.GetCertHash(), 0);
				TcpClientMono._validCerts.Add(text);
				Debug.Log("got cert hash: " + text, new object[0]);
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002BB54 File Offset: 0x00029D54
		private bool TryConnect(string hostname, IPAddress ip, int port, int connectTimeout)
		{
			Debug.Log("Try connect " + ip, new object[0]);
			IAsyncResult asyncResult = this._client.BeginConnect(ip, port, null, null);
			DateTime dateTime = DateTime.Now + TimeSpan.FromMilliseconds((double)connectTimeout);
			while (!asyncResult.IsCompleted && DateTime.Now < dateTime)
			{
				Thread.Sleep(100);
			}
			if (!asyncResult.IsCompleted)
			{
				return false;
			}
			this._client.EndConnect(asyncResult);
			if (!this._client.Connected)
			{
				Debug.LogError("Failed to connect to " + ip, new object[0]);
				return false;
			}
			this._net = this._client.GetStream();
			this._stream = this._net;
			if (this._secure)
			{
				this._ssl = new SslStream(this._stream, true, new RemoteCertificateValidationCallback(this.RemoteCertificateValidationCallback), null);
				try
				{
					this._ssl.AuthenticateAsClient(hostname);
				}
				catch (Exception ex)
				{
					Debug.LogError("Failed to authenticate: " + ex, new object[0]);
					return false;
				}
				this._stream = this._ssl;
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x0002BCC0 File Offset: 0x00029EC0
		public bool Connect(string host, int port, int connectTimeout)
		{
			IPAddress[] array = DNS.Lookup(host);
			if (array.Length == 0)
			{
				Debug.LogError("failed to lookup " + host, new object[0]);
			}
			foreach (IPAddress ipaddress in array)
			{
				if (this.TryConnect(host, ipaddress, port, connectTimeout))
				{
					DNS.StoreLast(host, ipaddress);
					return true;
				}
			}
			return false;
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x0002BD28 File Offset: 0x00029F28
		public void Close()
		{
			TcpClientMono.RefCount--;
			try
			{
				if (this._ssl != null)
				{
					this._ssl.Dispose();
				}
			}
			catch
			{
			}
			this._ssl = null;
			try
			{
				if (this._client != null)
				{
					IDisposable client = this._client;
					client.Dispose();
				}
			}
			catch
			{
			}
			this._client = null;
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x0002BDB0 File Offset: 0x00029FB0
		private bool RemoteCertificateValidationCallback(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			string text = Encoding.ToHexString(certificate.GetCertHash(), 0);
			Debug.Log("checking cert hash: " + text, new object[0]);
			foreach (string text2 in TcpClientMono._validCerts)
			{
				if (text == text2)
				{
					return true;
				}
			}
			Debug.LogError("Cant find certificate in pinned certificate!", new object[0]);
			return false;
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x0002BE4C File Offset: 0x0002A04C
		private void CheckRead()
		{
			if (this._stream == null)
			{
				return;
			}
			if (this._async != null)
			{
				if (this._async.IsCompleted)
				{
					this._readCount = this._stream.EndRead(this._async);
					this._readOffset = 0;
					this._async = null;
					if (this._readCount > 0)
					{
						this.LastTime = DateTime.Now;
					}
				}
			}
			else if (this.Available == 0)
			{
				this._async = this._stream.BeginRead(this._readBuffer, 0, this._readBuffer.Length, null, null);
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0002BEF0 File Offset: 0x0002A0F0
		public int Read(byte[] buffer, int offset, int count)
		{
			this.CheckRead();
			int num = 0;
			if (this.Available > 0)
			{
				num = Mathf.Min(count, this.Available);
				Array.Copy(this._readBuffer, this._readOffset, buffer, offset, num);
				this._readOffset += num;
			}
			return num;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x0000937C File Offset: 0x0000757C
		public void Write(byte[] buffer, int offset, int count)
		{
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0000938C File Offset: 0x0000758C
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00009399 File Offset: 0x00007599
		public int ReadTimeout
		{
			get
			{
				return this._client.ReceiveTimeout;
			}
			set
			{
				this._client.ReceiveTimeout = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x000093A7 File Offset: 0x000075A7
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x000093B4 File Offset: 0x000075B4
		public int WriteTimeout
		{
			get
			{
				return this._client.SendTimeout;
			}
			set
			{
				this._client.SendTimeout = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000093C2 File Offset: 0x000075C2
		public bool Connected
		{
			get
			{
				return this._client.Connected && (this._ssl == null || this._ssl.IsAuthenticated);
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x000093EE File Offset: 0x000075EE
		public bool DataAvailable
		{
			get
			{
				this.CheckRead();
				return this.Available > 0;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x000093FF File Offset: 0x000075FF
		// (set) Token: 0x060006C8 RID: 1736 RVA: 0x00009407 File Offset: 0x00007607
		public DateTime LastTime { get; private set; }

		// Token: 0x0400047B RID: 1147
		private TcpClient _client;

		// Token: 0x0400047C RID: 1148
		private NetworkStream _net;

		// Token: 0x0400047D RID: 1149
		private SslStream _ssl;

		// Token: 0x0400047E RID: 1150
		private Stream _stream;

		// Token: 0x0400047F RID: 1151
		private bool _secure;

		// Token: 0x04000480 RID: 1152
		private IAsyncResult _async;

		// Token: 0x04000481 RID: 1153
		private byte[] _readBuffer;

		// Token: 0x04000482 RID: 1154
		private int _readCount;

		// Token: 0x04000483 RID: 1155
		private int _readOffset;

		// Token: 0x04000484 RID: 1156
		private static int RefCount = 0;

		// Token: 0x04000485 RID: 1157
		private static List<string> _validCerts = new List<string>();
	}
}
