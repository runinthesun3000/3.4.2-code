using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001FA RID: 506
	public static class EndPointFactory
	{
		// Token: 0x06000D2A RID: 3370 RVA: 0x0003E30C File Offset: 0x0003C50C
		public static EndPoint Create(string url, EndPointOptions options)
		{
			Uri uri = new Uri(url);
			string scheme = uri.Scheme;
			if (scheme != null)
			{
				if (EndPointFactory.<>f__switch$mapA == null)
				{
					EndPointFactory.<>f__switch$mapA = new Dictionary<string, int>(4)
					{
						{ "http", 0 },
						{ "https", 0 },
						{ "ws", 1 },
						{ "wss", 1 }
					};
				}
				int num;
				if (EndPointFactory.<>f__switch$mapA.TryGetValue(scheme, out num))
				{
					if (num == 0)
					{
						return new HttpEndPoint(url, options);
					}
					if (num == 1)
					{
						return new WebSocketEndPoint(url, options);
					}
				}
			}
			throw new ArgumentException("Unknown scheme " + uri.Scheme);
		}
	}
}
