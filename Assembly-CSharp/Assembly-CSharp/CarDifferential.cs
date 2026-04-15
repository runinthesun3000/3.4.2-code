using System;
using UnityEngine;

// Token: 0x0200006E RID: 110
public class CarDifferential : MonoBehaviour
{
	// Token: 0x060002D8 RID: 728 RVA: 0x00003E66 File Offset: 0x00002066
	public void CopyFrom(CarDifferential fromData)
	{
		this._differentialRatio = fromData._differentialRatio;
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x060002D9 RID: 729 RVA: 0x00003E74 File Offset: 0x00002074
	public float DifferentialRatio
	{
		get
		{
			return this._differentialRatio + this._differentialRatioIncrease;
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x060002DA RID: 730 RVA: 0x00003E83 File Offset: 0x00002083
	public float DifferentialRatioStock
	{
		get
		{
			return this._differentialRatio;
		}
	}

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x060002DB RID: 731 RVA: 0x00003E8B File Offset: 0x0000208B
	public float DifferentialRatioIncrease
	{
		get
		{
			return this._differentialRatioIncrease;
		}
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00003E93 File Offset: 0x00002093
	public void UpgradeDifferentialRatio(float differentialRatioIncrease)
	{
		if (this._differentialRatio + differentialRatioIncrease <= 0f)
		{
			return;
		}
		this._differentialRatioIncrease = differentialRatioIncrease;
	}

	// Token: 0x040002D5 RID: 725
	public float _differentialRatio;

	// Token: 0x040002D6 RID: 726
	private float _differentialRatioIncrease;
}
