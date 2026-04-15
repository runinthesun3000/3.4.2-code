using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000BC RID: 188
	public abstract class TrackInstance
	{
		// Token: 0x060005BF RID: 1471
		public abstract void Update(float frameTime);

		// Token: 0x060005C0 RID: 1472 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void SaveState()
		{
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void RestoreState()
		{
		}

		// Token: 0x040003DD RID: 989
		public Track _track;

		// Token: 0x040003DE RID: 990
		public Group _group;

		// Token: 0x040003DF RID: 991
		public Component _parent;

		// Token: 0x040003E0 RID: 992
		public GameObject _target;
	}
}
