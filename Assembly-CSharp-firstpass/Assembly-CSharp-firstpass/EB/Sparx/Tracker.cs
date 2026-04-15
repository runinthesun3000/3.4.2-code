using System;

namespace EB.Sparx
{
	// Token: 0x020001ED RID: 493
	public struct Tracker
	{
		// Token: 0x06000CAB RID: 3243 RVA: 0x0000CEC6 File Offset: 0x0000B0C6
		public void Add(int v)
		{
			this.counter += v;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0003DA80 File Offset: 0x0003BC80
		public void Update(float dT)
		{
			this.interval += dT;
			if (this.interval > 1f)
			{
				this.rate = (float)this.counter / this.interval;
				this.counter = 0;
				this.interval = 0f;
			}
		}

		// Token: 0x04000883 RID: 2179
		public int counter;

		// Token: 0x04000884 RID: 2180
		public int total;

		// Token: 0x04000885 RID: 2181
		public float interval;

		// Token: 0x04000886 RID: 2182
		public float rate;
	}
}
