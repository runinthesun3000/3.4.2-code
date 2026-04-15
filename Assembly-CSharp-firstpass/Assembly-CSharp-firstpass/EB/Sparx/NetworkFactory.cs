using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001F0 RID: 496
	public static class NetworkFactory
	{
		// Token: 0x06000CCB RID: 3275 RVA: 0x0000D090 File Offset: 0x0000B290
		public static void Register(string scheme, Type type)
		{
			NetworkFactory._types.Add(scheme, type);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x0003DAD4 File Offset: 0x0003BCD4
		public static Network Create(string url)
		{
			Uri uri = new Uri(url);
			Type type = null;
			if (NetworkFactory._types.TryGetValue(uri.Scheme, out type))
			{
				return (Network)Activator.CreateInstance(type);
			}
			throw new Exception("Uknown network type: " + uri.Scheme);
		}

		// Token: 0x04000891 RID: 2193
		private static Dictionary<string, Type> _types = new Dictionary<string, Type>();
	}
}
