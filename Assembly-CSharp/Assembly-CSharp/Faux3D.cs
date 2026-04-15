using System;
using UnityEngine;

// Token: 0x02000032 RID: 50
public class Faux3D : MonoBehaviour
{
	// Token: 0x0600016B RID: 363 RVA: 0x00003241 File Offset: 0x00001441
	private void Awake()
	{
		this._audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		this._audioEmitter.m_PlayMode = AudioEmitter.PlayMode.Stack;
		this._audioEmitter.m_AudioEvent = this._sound;
		this._audioEmitter.m_PlayAtStart = true;
	}

	// Token: 0x0600016C RID: 364 RVA: 0x000186E4 File Offset: 0x000168E4
	private void Update()
	{
		if (this._audioListenerObject != null)
		{
			float num = Vector3.Distance(this._audioListenerObject.transform.position, base.transform.position);
			float num2 = 1f - (Mathf.Clamp(num, this._rmin, this._rmax) - this._rmin) / (this._rmax - this._rmin);
			num2 = num2 * (this._vmax - this._vmin) + this._vmin;
			this._audioEmitter.SetVolumeScalar(num2);
		}
		else
		{
			this.AcquireAudioListener();
		}
	}

	// Token: 0x0600016D RID: 365 RVA: 0x00018780 File Offset: 0x00016980
	private void AcquireAudioListener()
	{
		GameObject gameObject = GameObject.FindGameObjectWithTag(this._audioListenerTag);
		if (gameObject != null)
		{
			this._audioListenerObject = gameObject;
		}
	}

	// Token: 0x04000154 RID: 340
	public AudioEvent _sound;

	// Token: 0x04000155 RID: 341
	public float _rmin;

	// Token: 0x04000156 RID: 342
	public float _rmax = 100f;

	// Token: 0x04000157 RID: 343
	public float _vmin;

	// Token: 0x04000158 RID: 344
	public float _vmax = 1f;

	// Token: 0x04000159 RID: 345
	public string _audioListenerTag = "DirectorCamera";

	// Token: 0x0400015A RID: 346
	private AudioEmitter _audioEmitter;

	// Token: 0x0400015B RID: 347
	private GameObject _audioListenerObject;
}
