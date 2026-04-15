using System;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class CarCityMovingReflection : MonoBehaviour
{
	// Token: 0x060000A2 RID: 162 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00002A77 File Offset: 0x00000C77
	private void Update()
	{
		base.renderer.material.SetFloat("_SpeedZ", this.mainSpeed * Time.time);
	}

	// Token: 0x04000059 RID: 89
	public float mainSpeed;
}
