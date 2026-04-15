using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001CB RID: 459
	public interface ISaveLoadInterface
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000BA7 RID: 2983
		string Key { get; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000BA8 RID: 2984
		bool PostLoadSaveRequired { get; }

		// Token: 0x06000BA9 RID: 2985
		IEnumerator Save(Id userId, Hashtable data);

		// Token: 0x06000BAA RID: 2986
		IEnumerator Load(Id userId, Hashtable data);

		// Token: 0x06000BAB RID: 2987
		IEnumerator PostLoad(Id userId);
	}
}
