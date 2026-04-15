using System;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class AudioCategory : MonoBehaviour
{
	// Token: 0x0600019F RID: 415 RVA: 0x0000605E File Offset: 0x0000425E
	public void SetUp()
	{
		if (!this.m_IsSetUp)
		{
			this.m_VolumeScalarLerper.Lerp(Utilities.VolumeDecibelsToScalar(this.m_VolumeDB), 0f);
			this.m_IsSetUp = true;
		}
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000608D File Offset: 0x0000428D
	public void ShutDown()
	{
		this.m_IsSetUp = false;
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x00006096 File Offset: 0x00004296
	public void UpdateLerpers(float DeltaTime)
	{
		this.SetUp();
		this.m_VolumeScalarLerper.Update(DeltaTime);
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x000060AA File Offset: 0x000042AA
	public float GetVolumeScalar()
	{
		this.SetUp();
		return this.m_VolumeScalarLerper.GetValue() * this._modulate;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x000060C4 File Offset: 0x000042C4
	public void SetVolumeScalar(float VolumeScalar, float TransitionTime)
	{
		this.SetUp();
		this.m_VolumeScalarLerper.Lerp(Mathf.Clamp(VolumeScalar, 0.0001f, 1f), TransitionTime);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x000060E8 File Offset: 0x000042E8
	public void SetVolumeScalar(float VolumeScalar)
	{
		this.SetVolumeScalar(VolumeScalar, 0f);
	}

	// Token: 0x17000026 RID: 38
	// (set) Token: 0x060001A5 RID: 421 RVA: 0x000060F6 File Offset: 0x000042F6
	public float Modulate
	{
		set
		{
			this._modulate = value;
			this.SetVolumeScalar(this.m_VolumeScalarLerper.GetValue(), 0f);
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060001A6 RID: 422 RVA: 0x00006115 File Offset: 0x00004315
	// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000611D File Offset: 0x0000431D
	public bool Muted
	{
		get
		{
			return this._muted;
		}
		set
		{
			this._muted = value;
			Debug.Log("FUCKER : " + this._muted);
		}
	}

	// Token: 0x04000135 RID: 309
	[HideInInspector]
	public float m_VolumeDB;

	// Token: 0x04000136 RID: 310
	[NonSerialized]
	private bool m_IsSetUp;

	// Token: 0x04000137 RID: 311
	[NonSerialized]
	private AudioLerper m_VolumeScalarLerper = new AudioLerper();

	// Token: 0x04000138 RID: 312
	private float _modulate = 1f;

	// Token: 0x04000139 RID: 313
	private bool _muted;
}
