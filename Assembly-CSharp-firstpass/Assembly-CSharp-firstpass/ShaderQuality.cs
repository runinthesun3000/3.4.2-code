using System;
using UnityEngine;

// Token: 0x02000236 RID: 566
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Examples/Shader Quality")]
public class ShaderQuality : MonoBehaviour
{
	// Token: 0x06000E93 RID: 3731 RVA: 0x00043078 File Offset: 0x00041278
	private void Update()
	{
		int num = (QualitySettings.GetQualityLevel() + 1) * 100;
		if (this.mCurrent != num)
		{
			this.mCurrent = num;
			Shader.globalMaximumLOD = this.mCurrent;
		}
	}

	// Token: 0x040009D7 RID: 2519
	private int mCurrent = 600;
}
