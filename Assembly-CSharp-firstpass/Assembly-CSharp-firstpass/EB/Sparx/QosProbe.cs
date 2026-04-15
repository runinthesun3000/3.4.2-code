using System;
using System.Collections;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000206 RID: 518
	public class QosProbe : IDisposable
	{
		// Token: 0x06000DA1 RID: 3489 RVA: 0x0003E940 File Offset: 0x0003CB40
		public QosProbe(int numProbes, int timeoutMs, int size, string hostname, int port)
		{
			this._num = numProbes;
			this._sent = 0;
			this._size = size;
			this._host = hostname;
			this._port = port;
			this._timeout = timeoutMs;
			this._min = 2.14748365E+09f;
			this._max = 0f;
			int num = 10000;
			while (this._client == null)
			{
				try
				{
					this._client = new UdpClient(num, AddressFamily.InterNetwork);
				}
				catch
				{
					num++;
				}
			}
			Debug.Log(string.Concat(new object[] { "QosProbe Bound to ", num, " for  ", hostname }), new object[0]);
			this.SendProbe();
		}

		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06000DA2 RID: 3490 RVA: 0x0000D884 File Offset: 0x0000BA84
		// (remove) Token: 0x06000DA3 RID: 3491 RVA: 0x0000D89D File Offset: 0x0000BA9D
		public event Action OnComplete;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06000DA4 RID: 3492 RVA: 0x0000D8B6 File Offset: 0x0000BAB6
		// (remove) Token: 0x06000DA5 RID: 3493 RVA: 0x0000D8CF File Offset: 0x0000BACF
		public event Action<string> OnError;

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		public int AvgPing
		{
			get
			{
				if (this._received == 0)
				{
					return 0;
				}
				return Mathf.RoundToInt(this._sum / (float)this._received);
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000DA7 RID: 3495 RVA: 0x0000D90A File Offset: 0x0000BB0A
		public byte[] Data
		{
			get
			{
				return this._data;
			}
		}

		// Token: 0x06000DA8 RID: 3496 RVA: 0x0003EA14 File Offset: 0x0003CC14
		public void Dispose()
		{
			this.OnComplete = null;
			try
			{
				this._client.Close();
			}
			catch
			{
			}
		}

		// Token: 0x06000DA9 RID: 3497 RVA: 0x0000D912 File Offset: 0x0000BB12
		private void SendProbe()
		{
			if (this._sent < this._num)
			{
				Coroutines.Run(this._Send());
			}
			else if (this.OnComplete != null)
			{
				this.OnComplete();
			}
		}

		// Token: 0x06000DAA RID: 3498 RVA: 0x0003EA50 File Offset: 0x0003CC50
		private IEnumerator _Send()
		{
			this._sent++;
			byte[] bytes = Crypto.RandomBytes(this._size);
			if (this._hostEntry == null)
			{
				IAsyncResult dns = Dns.BeginGetHostAddresses(this._host, null, null);
				while (!dns.IsCompleted)
				{
					yield return 1;
				}
				try
				{
					IPAddress[] ips = Dns.EndGetHostAddresses(dns);
					foreach (IPAddress ip in ips)
					{
						if (ip.AddressFamily == AddressFamily.InterNetwork)
						{
							this._hostEntry = ip;
							break;
						}
					}
				}
				catch
				{
				}
			}
			if (this._hostEntry == null && this.OnError != null)
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_FAILED_DNS"));
				yield break;
			}
			IPEndPoint ep = new IPEndPoint(this._hostEntry, this._port);
			try
			{
				this._client.Send(bytes, bytes.Length, ep);
			}
			catch
			{
				this.OnError(Localizer.GetString("ID_SPARX_ERROR_UNKNOWN"));
				yield break;
			}
			float ping = 0f;
			DateTime start = DateTime.Now;
			IAsyncResult async = this._client.BeginReceive(delegate(IAsyncResult ar)
			{
				ping = (float)(DateTime.Now - start).TotalMilliseconds;
			}, null);
			float timeout = Time.realtimeSinceStartup + (float)this._timeout / 1000f;
			while (!async.IsCompleted)
			{
				if (Time.realtimeSinceStartup >= timeout)
				{
					Debug.LogWarning("QosProbe timed out to " + this._host, new object[0]);
					yield return new WaitForFixedUpdate();
					this.SendProbe();
					yield break;
				}
				yield return 1;
			}
			this._received++;
			this._data = this._client.EndReceive(async, ref ep);
			this._sum += ping;
			this._max = Mathf.Max(this._max, ping);
			this._min = Mathf.Min(this._min, ping);
			this.SendProbe();
			yield break;
		}

		// Token: 0x040008F8 RID: 2296
		private UdpClient _client;

		// Token: 0x040008F9 RID: 2297
		private int _sent;

		// Token: 0x040008FA RID: 2298
		private int _received;

		// Token: 0x040008FB RID: 2299
		private int _size;

		// Token: 0x040008FC RID: 2300
		private int _num;

		// Token: 0x040008FD RID: 2301
		private string _host;

		// Token: 0x040008FE RID: 2302
		private int _port;

		// Token: 0x040008FF RID: 2303
		private int _timeout;

		// Token: 0x04000900 RID: 2304
		private IPAddress _hostEntry;

		// Token: 0x04000901 RID: 2305
		private byte[] _data;

		// Token: 0x04000902 RID: 2306
		private float _sum;

		// Token: 0x04000903 RID: 2307
		private float _min;

		// Token: 0x04000904 RID: 2308
		private float _max;
	}
}
