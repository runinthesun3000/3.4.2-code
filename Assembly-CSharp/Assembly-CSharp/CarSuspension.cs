using System;
using UnityEngine;

// Token: 0x02000076 RID: 118
public class CarSuspension : MonoBehaviour
{
	// Token: 0x06000381 RID: 897 RVA: 0x000217FC File Offset: 0x0001F9FC
	public void CopyFrom(CarSuspension fromData)
	{
		this._springEquilibriumValue = fromData._springEquilibriumValue;
		this._stiffness = fromData._stiffness;
		this._dampingFactor = fromData._dampingFactor;
		this._frequency = fromData._frequency;
		this._mass = fromData._mass;
		this._animationWeight = fromData._animationWeight;
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000383 RID: 899 RVA: 0x00004782 File Offset: 0x00002982
	// (set) Token: 0x06000382 RID: 898 RVA: 0x00004779 File Offset: 0x00002979
	public float SpringEquilibriumValue
	{
		get
		{
			return this._springEquilibriumValue;
		}
		set
		{
			this._springEquilibriumValue = value;
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000385 RID: 901 RVA: 0x00004793 File Offset: 0x00002993
	// (set) Token: 0x06000384 RID: 900 RVA: 0x0000478A File Offset: 0x0000298A
	public float SpringStiffness
	{
		get
		{
			return this._stiffness;
		}
		set
		{
			this._stiffness = value;
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x06000387 RID: 903 RVA: 0x000047A4 File Offset: 0x000029A4
	// (set) Token: 0x06000386 RID: 902 RVA: 0x0000479B File Offset: 0x0000299B
	public float SpringDampingFactor
	{
		get
		{
			return this._dampingFactor;
		}
		set
		{
			this._dampingFactor = value;
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000389 RID: 905 RVA: 0x000047B5 File Offset: 0x000029B5
	// (set) Token: 0x06000388 RID: 904 RVA: 0x000047AC File Offset: 0x000029AC
	public float Mass
	{
		get
		{
			return this._mass;
		}
		set
		{
			this._mass = value;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600038A RID: 906 RVA: 0x000047BD File Offset: 0x000029BD
	public float CurrentPitchValue
	{
		get
		{
			return this._blocks[0].curLocation;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x0600038B RID: 907 RVA: 0x000047D0 File Offset: 0x000029D0
	public float CurrentRollValue
	{
		get
		{
			return this._blocks[1].curLocation;
		}
	}

	// Token: 0x0600038C RID: 908 RVA: 0x00021854 File Offset: 0x0001FA54
	public void Initialize()
	{
		for (int i = 0; i < 2; i++)
		{
			this._grounds[i].curLocation = 0f;
			this._grounds[i].prevLocation = 0f;
			this._grounds[i].initialLocation = 0f;
			this._blocks[i].curLocation = this._grounds[i].curLocation + this._springEquilibriumValue;
		}
	}

	// Token: 0x0600038D RID: 909 RVA: 0x000047E3 File Offset: 0x000029E3
	public void ApplyForce(CarSuspension.FLIGHT_DYNAMIC_FORCE forceType, float force)
	{
		this._blocks[(int)forceType].curLocation = force;
	}

	// Token: 0x0600038E RID: 910 RVA: 0x000218E0 File Offset: 0x0001FAE0
	public void UpdateSuspension()
	{
		this._curTime += Time.deltaTime;
		if (Time.deltaTime > 0f)
		{
			for (int i = 0; i < 2; i++)
			{
				this._grounds[i].prevLocation = this._grounds[i].curLocation;
				this._grounds[i].curLocation = this._grounds[i].initialLocation + 70f * Mathf.Sin(6.28318548f * this._frequency * this._curTime);
				this._grounds[i].velocity = (this._grounds[i].curLocation - this._grounds[i].prevLocation) / Time.deltaTime;
				float num = this._stiffness * (this._blocks[i].curLocation - this._grounds[i].curLocation - this._springEquilibriumValue);
				float num2 = this._dampingFactor * (this._blocks[i].velocity - this._grounds[i].velocity);
				float num3 = (num + num2) / this._mass;
				CarSuspension.BouncingBlock[] blocks = this._blocks;
				int num4 = i;
				blocks[num4].velocity = blocks[num4].velocity + num3 * Time.deltaTime;
				CarSuspension.BouncingBlock[] blocks2 = this._blocks;
				int num5 = i;
				blocks2[num5].curLocation = blocks2[num5].curLocation + this._blocks[i].velocity * Time.deltaTime;
			}
		}
	}

	// Token: 0x0400036A RID: 874
	public float _springEquilibriumValue = 0.5f;

	// Token: 0x0400036B RID: 875
	public float _stiffness = -43f;

	// Token: 0x0400036C RID: 876
	public float _dampingFactor = -10f;

	// Token: 0x0400036D RID: 877
	public float _frequency;

	// Token: 0x0400036E RID: 878
	public float _mass = 3.5f;

	// Token: 0x0400036F RID: 879
	public float _animationWeight = 1f;

	// Token: 0x04000370 RID: 880
	private CarSuspension.BouncingBlock[] _blocks = new CarSuspension.BouncingBlock[2];

	// Token: 0x04000371 RID: 881
	private CarSuspension.Ground[] _grounds = new CarSuspension.Ground[2];

	// Token: 0x04000372 RID: 882
	private float _curTime;

	// Token: 0x02000077 RID: 119
	public struct Ground
	{
		// Token: 0x04000373 RID: 883
		public float initialLocation;

		// Token: 0x04000374 RID: 884
		public float curLocation;

		// Token: 0x04000375 RID: 885
		public float prevLocation;

		// Token: 0x04000376 RID: 886
		public float velocity;
	}

	// Token: 0x02000078 RID: 120
	public struct BouncingBlock
	{
		// Token: 0x04000377 RID: 887
		public float curLocation;

		// Token: 0x04000378 RID: 888
		public float velocity;
	}

	// Token: 0x02000079 RID: 121
	public enum FLIGHT_DYNAMIC_FORCE
	{
		// Token: 0x0400037A RID: 890
		PITCH,
		// Token: 0x0400037B RID: 891
		ROLL,
		// Token: 0x0400037C RID: 892
		COUNT
	}
}
