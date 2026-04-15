using System;

namespace EB.Sparx
{
	// Token: 0x020001DC RID: 476
	public interface Updatable
	{
		// Token: 0x06000C26 RID: 3110
		void Update();

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000C27 RID: 3111
		bool UpdateOffline { get; }
	}
}
