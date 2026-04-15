using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Tls;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;
using UnityEngine;

namespace EB.Net
{
	// Token: 0x020000E9 RID: 233
	public class TcpClientBouncy : ITcpClient
	{
		// Token: 0x0600069F RID: 1695 RVA: 0x0002B58C File Offset: 0x0002978C
		public TcpClientBouncy(bool secure)
		{
			this._client = new TcpClient();
			this._client.NoDelay = true;
			this._secure = secure;
			this._readBuffer = new byte[4096];
			this._readOffset = 0;
			this._readCount = 0;
			TcpClientBouncy.RefCount++;
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0002B5E8 File Offset: 0x000297E8
		public static void AddCertificate(byte[] certData)
		{
			try
			{
				X509CertificateParser x509CertificateParser = new X509CertificateParser();
				X509Certificate x509Certificate = x509CertificateParser.ReadCertificate(certData);
				if (x509Certificate != null)
				{
					Debug.Log("Adding cert " + x509Certificate.SubjectDN.ToString(), new object[0]);
					TcpClientBouncy._validCerts.Add(Encoding.ToBase64String(x509Certificate.GetEncoded()));
				}
			}
			catch (Exception ex)
			{
				Debug.LogError("Failed to load certificate! " + ex, new object[0]);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00009291 File Offset: 0x00007491
		public int Available
		{
			get
			{
				return this._readCount - this._readOffset;
			}
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x0002B670 File Offset: 0x00029870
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
				Debug.Log("doing ssl connect", new object[0]);
				try
				{
					global::System.Random random = new global::System.Random();
					byte[] array = new byte[20];
					random.NextBytes(array);
					SecureRandom secureRandom = new SecureRandom(array);
					this._auth = new TcpClientBouncy.MyTlsAuthentication();
					this._tlsClient = new TcpClientBouncy.MyTlsClient(this._auth);
					this._handler = new TlsProtocolHandler(this._net, secureRandom);
					this._handler.Connect(this._tlsClient);
					this._stream = this._handler.Stream;
					if (this._stream == null)
					{
						Debug.LogError("stream is null", new object[0]);
						return false;
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("ssl connect failed " + ex, new object[0]);
					return false;
				}
			}
			Debug.Log("Connected to  " + ip, new object[0]);
			this.LastTime = DateTime.Now;
			return true;
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0002B848 File Offset: 0x00029A48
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

		// Token: 0x060006A5 RID: 1701 RVA: 0x0002B8B0 File Offset: 0x00029AB0
		public void Close()
		{
			TcpClientBouncy.RefCount--;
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

		// Token: 0x060006A6 RID: 1702 RVA: 0x0002B904 File Offset: 0x00029B04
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

		// Token: 0x060006A7 RID: 1703 RVA: 0x0002B9A8 File Offset: 0x00029BA8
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

		// Token: 0x060006A8 RID: 1704 RVA: 0x0002B9FC File Offset: 0x00029BFC
		public void Write(byte[] buffer, int offset, int count)
		{
			IAsyncResult asyncResult = this._stream.BeginWrite(buffer, offset, count, null, null);
			this._stream.EndWrite(asyncResult);
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x000092A0 File Offset: 0x000074A0
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x000092AD File Offset: 0x000074AD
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x000092BB File Offset: 0x000074BB
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x000092C8 File Offset: 0x000074C8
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

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x000092D6 File Offset: 0x000074D6
		public bool Connected
		{
			get
			{
				return this._client.Connected && (!this._secure || (this._handler != null && this._handler.Stream != null));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x00009316 File Offset: 0x00007516
		public bool DataAvailable
		{
			get
			{
				return this._net != null && this._net.DataAvailable;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00009330 File Offset: 0x00007530
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00009338 File Offset: 0x00007538
		public DateTime LastTime { get; private set; }

		// Token: 0x0400046C RID: 1132
		private TcpClient _client;

		// Token: 0x0400046D RID: 1133
		private NetworkStream _net;

		// Token: 0x0400046E RID: 1134
		private TlsProtocolHandler _handler;

		// Token: 0x0400046F RID: 1135
		private TcpClientBouncy.MyTlsAuthentication _auth;

		// Token: 0x04000470 RID: 1136
		private TcpClientBouncy.MyTlsClient _tlsClient;

		// Token: 0x04000471 RID: 1137
		private Stream _stream;

		// Token: 0x04000472 RID: 1138
		private bool _secure;

		// Token: 0x04000473 RID: 1139
		private IAsyncResult _async;

		// Token: 0x04000474 RID: 1140
		private byte[] _readBuffer;

		// Token: 0x04000475 RID: 1141
		private int _readCount;

		// Token: 0x04000476 RID: 1142
		private int _readOffset;

		// Token: 0x04000477 RID: 1143
		private static List<string> _validCerts = new List<string>();

		// Token: 0x04000478 RID: 1144
		private static int RefCount = 0;

		// Token: 0x020000EA RID: 234
		private class MyTlsAuthentication : TlsAuthentication
		{
			// Token: 0x060006B2 RID: 1714 RVA: 0x0002BA28 File Offset: 0x00029C28
			public void NotifyServerCertificate(Certificate serverCertificate)
			{
				X509CertificateStructure[] certs = serverCertificate.GetCerts();
				foreach (X509CertificateStructure x509CertificateStructure in certs)
				{
					byte[] derEncoded = x509CertificateStructure.GetDerEncoded();
					string text = Encoding.ToBase64String(derEncoded);
					if (TcpClientBouncy._validCerts.IndexOf(text) >= 0)
					{
						return;
					}
				}
				throw new TlsFatalAlert(AlertDescription.bad_certificate);
			}

			// Token: 0x060006B3 RID: 1715 RVA: 0x00009341 File Offset: 0x00007541
			public TlsCredentials GetClientCredentials(CertificateRequest certificateRequest)
			{
				return null;
			}
		}

		// Token: 0x020000EB RID: 235
		private class MyTlsClient : DefaultTlsClient
		{
			// Token: 0x060006B4 RID: 1716 RVA: 0x00009344 File Offset: 0x00007544
			public MyTlsClient(TlsAuthentication auth)
			{
				this._auth = auth;
			}

			// Token: 0x060006B5 RID: 1717 RVA: 0x00009353 File Offset: 0x00007553
			public override TlsAuthentication GetAuthentication()
			{
				return this._auth;
			}

			// Token: 0x0400047A RID: 1146
			private TlsAuthentication _auth;
		}
	}
}
