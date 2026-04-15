using System;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x0200016D RID: 365
	public class Config
	{
		// Token: 0x0400064B RID: 1611
		public string ApiEndpoint = string.Empty;

		// Token: 0x0400064C RID: 1612
		public Key ApiKey;

		// Token: 0x0400064D RID: 1613
		public int ApiKeepAlive = 60;

		// Token: 0x0400064E RID: 1614
		public Language Locale = Language.English;

		// Token: 0x0400064F RID: 1615
		public bool LoadLocalizer = true;

		// Token: 0x04000650 RID: 1616
		public bool BackgroundOnPause = true;

		// Token: 0x04000651 RID: 1617
		public bool UsePush = true;

		// Token: 0x04000652 RID: 1618
		public LoginConfig LoginConfig = new LoginConfig();

		// Token: 0x04000653 RID: 1619
		public GameManagerConfig GameManagerConfig = new GameManagerConfig();

		// Token: 0x04000654 RID: 1620
		public InventoryConfig InventoryConfig = new InventoryConfig();

		// Token: 0x04000655 RID: 1621
		public WalletConfig WalletConfig = new WalletConfig();

		// Token: 0x04000656 RID: 1622
		public GameCenterConfig GameCenterConfig = new GameCenterConfig();

		// Token: 0x04000657 RID: 1623
		public FacebookConfig FacebookConfig = new FacebookConfig();

		// Token: 0x04000658 RID: 1624
		public AppiraterConfig AppiraterConfig = new AppiraterConfig();

		// Token: 0x04000659 RID: 1625
		public GachaConfig GachaConfig = new GachaConfig();

		// Token: 0x0400065A RID: 1626
		public Type HubType = typeof(SparxHub);

		// Token: 0x0400065B RID: 1627
		public List<Type> GameComponents = new List<Type>();
	}
}
