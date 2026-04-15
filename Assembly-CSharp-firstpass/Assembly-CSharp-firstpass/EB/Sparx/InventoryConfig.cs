using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001B8 RID: 440
	public class InventoryConfig
	{
		// Token: 0x04000785 RID: 1925
		public InventoryListener Listener;

		// Token: 0x04000786 RID: 1926
		public bool Enabled = true;

		// Token: 0x04000787 RID: 1927
		public Hashtable StartingInventory = new Hashtable();
	}
}
