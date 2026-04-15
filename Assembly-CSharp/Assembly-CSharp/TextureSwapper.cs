using System;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class TextureSwapper : MonoBehaviour
{
	// Token: 0x06000127 RID: 295 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00017AF0 File Offset: 0x00015CF0
	private void Update()
	{
		this.currentTimer += Time.deltaTime;
		if (this.currentTimer >= this.timeToSwitch)
		{
			this.firstFrame = !this.firstFrame;
			if (this.firstFrame)
			{
				base.renderer.material.SetTexture("_MainTex", this.frame1);
			}
			else
			{
				base.renderer.material.SetTexture("_MainTex", this.frame2);
			}
			this.currentTimer = 0f;
		}
	}

	// Token: 0x04000101 RID: 257
	public Texture2D frame1;

	// Token: 0x04000102 RID: 258
	public Texture2D frame2;

	// Token: 0x04000103 RID: 259
	public float timeToSwitch = 2f;

	// Token: 0x04000104 RID: 260
	private float currentTimer;

	// Token: 0x04000105 RID: 261
	private bool firstFrame = true;
}
