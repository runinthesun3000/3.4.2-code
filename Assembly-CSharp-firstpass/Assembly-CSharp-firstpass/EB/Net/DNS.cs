using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace EB.Net
{
	// Token: 0x020000ED RID: 237
	public static class DNS
	{
		// Token: 0x060006CA RID: 1738 RVA: 0x0002BF44 File Offset: 0x0002A144
		private static DNS.Entry GetEntry(string host)
		{
			Dictionary<string, DNS.Entry> entries = DNS._entries;
			DNS.Entry entry2;
			lock (entries)
			{
				DNS.Entry entry;
				if (!DNS._entries.TryGetValue(host, out entry))
				{
					entry = new DNS.Entry();
					DNS._entries.Add(host, entry);
				}
				entry2 = entry;
			}
			return entry2;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0002BFA8 File Offset: 0x0002A1A8
		public static void StoreLast(string hostname, IPAddress addr)
		{
			DNS.Entry entry = DNS.GetEntry(hostname);
			DNS.Entry entry2 = entry;
			lock (entry2)
			{
				entry.last = addr;
				entry.lastT = DateTime.Now;
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002BFF4 File Offset: 0x0002A1F4
		public static IPAddress[] Lookup(string hostname)
		{
			IPAddress ipaddress;
			if (IPAddress.TryParse(hostname, out ipaddress))
			{
				return new IPAddress[] { ipaddress };
			}
			DNS.Entry entry = DNS.GetEntry(hostname);
			List<IPAddress> list = new List<IPAddress>();
			try
			{
				IAsyncResult asyncResult = Dns.BeginGetHostAddresses(hostname, null, null);
				DateTime dateTime = DateTime.Now + TimeSpan.FromSeconds(5.0);
				while (DateTime.Now < dateTime)
				{
					if (asyncResult.IsCompleted)
					{
						IPAddress[] array = Dns.EndGetHostAddresses(asyncResult);
						if (array != null)
						{
							foreach (IPAddress ipaddress2 in array)
							{
								if (ipaddress2.AddressFamily == AddressFamily.InterNetwork)
								{
									list.Add(ipaddress2);
								}
							}
						}
						break;
					}
				}
			}
			catch (Exception ex)
			{
				Debug.LogError(string.Concat(new object[] { "failed to lookup ", hostname, " ", ex }), new object[0]);
			}
			DNS.Entry entry2 = entry;
			IPAddress[] addresses;
			lock (entry2)
			{
				if (list.Count > 0)
				{
					entry.addresses = list.ToArray();
				}
				else
				{
					Debug.LogError("failed to lookup " + hostname, new object[0]);
				}
				if (entry.last != null)
				{
					int num = Array.IndexOf<IPAddress>(entry.addresses, entry.last);
					if (num >= 0)
					{
						IPAddress ipaddress3 = entry.addresses[0];
						entry.addresses[0] = entry.addresses[num];
						entry.addresses[num] = ipaddress3;
					}
				}
				addresses = entry.addresses;
			}
			return addresses;
		}

		// Token: 0x04000487 RID: 1159
		private static Dictionary<string, DNS.Entry> _entries = new Dictionary<string, DNS.Entry>();

		// Token: 0x020000EE RID: 238
		private class Entry
		{
			// Token: 0x04000488 RID: 1160
			public IPAddress last;

			// Token: 0x04000489 RID: 1161
			public DateTime lastT;

			// Token: 0x0400048A RID: 1162
			public IPAddress[] addresses = new IPAddress[0];
		}
	}
}
