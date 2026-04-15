using System;
using UnityEngine;

// Token: 0x02000223 RID: 547
public class OmitSlow : MonoBehaviour
{
	// Token: 0x06000D7E RID: 3454 RVA: 0x000586DC File Offset: 0x000568DC
	private void Start()
	{
		if (Misc.IsSlow())
		{
			global::UnityEngine.Object.Destroy(base.renderer);
			foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
			{
				global::UnityEngine.Object.Destroy(renderer);
			}
		}
	}
}
