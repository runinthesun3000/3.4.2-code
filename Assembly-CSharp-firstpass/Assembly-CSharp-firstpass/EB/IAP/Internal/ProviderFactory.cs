using System;
using EB.Sparx;

namespace EB.IAP.Internal
{
	// Token: 0x020000E6 RID: 230
	internal class ProviderFactory
	{
		// Token: 0x06000692 RID: 1682 RVA: 0x00009254 File Offset: 0x00007454
		public static Provider Create(Config config)
		{
			if (Device.MobilePlatform == "amazonapp")
			{
				return AmazonProvider.Create(config);
			}
			return GoogleProvider.Create(config);
		}
	}
}
