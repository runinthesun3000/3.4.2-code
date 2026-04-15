using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000D0 RID: 208
	[Serializable]
	public class Group
	{
		// Token: 0x04000413 RID: 1043
		public int id = -1;

		// Token: 0x04000414 RID: 1044
		public string name = string.Empty;

		// Token: 0x04000415 RID: 1045
		public string targetName = string.Empty;

		// Token: 0x04000416 RID: 1046
		public GroupType type;

		// Token: 0x04000417 RID: 1047
		public List<Track> tracks = new List<Track>();
	}
}
