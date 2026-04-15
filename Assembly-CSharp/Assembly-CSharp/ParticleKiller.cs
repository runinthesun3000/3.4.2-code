using System;
using UnityEngine;

// Token: 0x02000026 RID: 38
public class ParticleKiller : MonoBehaviour
{
	// Token: 0x06000120 RID: 288 RVA: 0x00002E27 File Offset: 0x00001027
	private void LateUpdate()
	{
		if (base.particleSystem != null && !base.particleSystem.IsAlive())
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
