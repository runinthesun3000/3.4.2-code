using System;
using System.Collections.Generic;

namespace EB.Director.Serialization
{
	// Token: 0x020000CE RID: 206
	[Serializable]
	public class Track
	{
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00008D30 File Offset: 0x00006F30
		public string name
		{
			get
			{
				return this.type.ToString();
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00029790 File Offset: 0x00027990
		public void Add(KeyFrame kf)
		{
			this.frames.RemoveAll((KeyFrame kf1) => kf1.frame == kf.frame);
			this.frames.Add(kf);
			this.Sort();
		}

		// Token: 0x0600061C RID: 1564 RVA: 0x00008D42 File Offset: 0x00006F42
		public void Rmv(KeyFrame kf)
		{
			this.frames.Remove(kf);
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00008D51 File Offset: 0x00006F51
		public void Sort()
		{
			this.frames.Sort((KeyFrame kf1, KeyFrame fk2) => kf1.frame - fk2.frame);
		}

		// Token: 0x0400040C RID: 1036
		public bool restoreState = true;

		// Token: 0x0400040D RID: 1037
		public TrackType type;

		// Token: 0x0400040E RID: 1038
		public SpaceType space;

		// Token: 0x0400040F RID: 1039
		public List<KeyFrame> frames = new List<KeyFrame>();

		// Token: 0x04000410 RID: 1040
		public string target = string.Empty;
	}
}
