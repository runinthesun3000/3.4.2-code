using System;
using UnityEngine;

// Token: 0x02000016 RID: 22
public class HUDFPS : MonoBehaviour
{
	// Token: 0x060000AF RID: 175 RVA: 0x00002AB5 File Offset: 0x00000CB5
	private void Start()
	{
		this.timeleft = this.updateInterval;
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00012E14 File Offset: 0x00011014
	private void Update()
	{
		this.timeleft -= Time.deltaTime;
		this.accum += Time.timeScale / Time.deltaTime;
		this.frames++;
		if ((double)this.timeleft <= 0.0)
		{
			float num = this.accum / (float)this.frames;
			if (num >= 30f)
			{
				if (num < 10f)
				{
				}
				this.timeleft = this.updateInterval;
				this.accum = 0f;
				this.frames = 0;
			}
		}
	}

	// Token: 0x0400005A RID: 90
	public float updateInterval = 0.5f;

	// Token: 0x0400005B RID: 91
	private float accum;

	// Token: 0x0400005C RID: 92
	private int frames;

	// Token: 0x0400005D RID: 93
	private float timeleft;
}
