using System;
using System.Collections;
using EB;
using Rev;
using UnityEngine;

// Token: 0x020002D6 RID: 726
public class RevEngineModel : MonoBehaviour
{
	// Token: 0x170002AD RID: 685
	// (get) Token: 0x060012D3 RID: 4819 RVA: 0x000114AC File Offset: 0x0000F6AC
	// (set) Token: 0x060012D2 RID: 4818 RVA: 0x0001149D File Offset: 0x0000F69D
	public float Throttle
	{
		get
		{
			return this.GetParam(DspParam.THROTTLE);
		}
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002AE RID: 686
	// (get) Token: 0x060012D5 RID: 4821 RVA: 0x000114C4 File Offset: 0x0000F6C4
	// (set) Token: 0x060012D4 RID: 4820 RVA: 0x000114B5 File Offset: 0x0000F6B5
	public float RPM
	{
		get
		{
			return this.GetParam(DspParam.RPM);
		}
		set
		{
			this.SetParam(DspParam.RPM, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002AF RID: 687
	// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000114DF File Offset: 0x0000F6DF
	// (set) Token: 0x060012D6 RID: 4822 RVA: 0x000114CD File Offset: 0x0000F6CD
	public int Gear
	{
		get
		{
			return (int)this.GetParam(DspParam.GEAR);
		}
		set
		{
			this.SetParam(DspParam.GEAR, (float)Mathf.Clamp(value, 1, 7));
		}
	}

	// Token: 0x170002B0 RID: 688
	// (get) Token: 0x060012D9 RID: 4825 RVA: 0x000114F3 File Offset: 0x0000F6F3
	// (set) Token: 0x060012D8 RID: 4824 RVA: 0x000114E9 File Offset: 0x0000F6E9
	public float Velocity
	{
		get
		{
			return this.GetParam(DspParam.SPEED);
		}
		set
		{
			this.SetParam(DspParam.SPEED, value);
		}
	}

	// Token: 0x170002B1 RID: 689
	// (get) Token: 0x060012DA RID: 4826 RVA: 0x000114FC File Offset: 0x0000F6FC
	// (set) Token: 0x060012DB RID: 4827 RVA: 0x00011504 File Offset: 0x0000F704
	public bool isAICar { get; set; }

	// Token: 0x170002B2 RID: 690
	// (set) Token: 0x060012DC RID: 4828 RVA: 0x0001150D File Offset: 0x0000F70D
	public static float GlobalVolume
	{
		set
		{
			RevEngineModel._sGlobalSFXVolume = value;
		}
	}

	// Token: 0x170002B3 RID: 691
	// (get) Token: 0x060012DE RID: 4830 RVA: 0x00011523 File Offset: 0x0000F723
	// (set) Token: 0x060012DD RID: 4829 RVA: 0x00011515 File Offset: 0x0000F715
	public float Volume
	{
		get
		{
			return this._volume;
		}
		set
		{
			this._volume = Mathf.Clamp01(value);
		}
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x0001152B File Offset: 0x0000F72B
	public void CopyFrom(RevEngineModel fromData)
	{
		this._defaultEngineSoundModFileName = fromData._defaultEngineSoundModFileName;
		this._defaultMaxVolume = fromData._defaultMaxVolume;
	}

	// Token: 0x170002B4 RID: 692
	// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0001154E File Offset: 0x0000F74E
	// (set) Token: 0x060012E0 RID: 4832 RVA: 0x00011545 File Offset: 0x0000F745
	public float MaxVolume
	{
		get
		{
			return this._maxVolume;
		}
		set
		{
			this._maxVolume = value;
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x00011556 File Offset: 0x0000F756
	public void ToggleMute(bool muteON)
	{
		global::EB.Debug.Log("ENGINE RECEIVED MUTEON " + muteON, new object[0]);
		this._muted = muteON;
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x0005AC4C File Offset: 0x00058E4C
	public void Initialize(string engineSoundModFileName, float volume)
	{
		this.isAICar = base.transform.root.tag == "AI";
		this.MaxVolume = volume;
		if (string.IsNullOrEmpty(engineSoundModFileName))
		{
			engineSoundModFileName = this._defaultEngineSoundModFileName;
		}
		string text = "Bundles/audio/engineSound/" + engineSoundModFileName;
		TextAsset textAsset = Assets.Load(text, typeof(TextAsset)) as TextAsset;
		if (textAsset != null)
		{
			this._file = engineSoundModFileName;
			this.DestroyRevDSP();
			this._dsp = Dsp.Create(DspType.ENGINE_MODEL, textAsset.bytes);
			this.Volume = volume;
			this.Throttle = 0f;
			this.RPM = 0f;
			this.Gear = 1;
			this.Velocity = 0f;
			if (this._dsp != null)
			{
				this._clip = AudioClip.Create("rev", 1, 1, 24000, false, false, new AudioClip.PCMReaderCallback(this.OnRead));
				AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
				audioSource.bypassEffects = false;
				audioSource.bypassListenerEffects = true;
				audioSource.bypassReverbZones = true;
				audioSource.loop = true;
				audioSource.clip = this._clip;
				audioSource.Play();
			}
			Assets.Unload(textAsset);
			this.Update();
		}
		else
		{
			global::UnityEngine.Debug.LogError("Failed to load " + text + ": " + engineSoundModFileName);
		}
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x000055D5 File Offset: 0x000037D5
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060012E5 RID: 4837 RVA: 0x0001157A File Offset: 0x0000F77A
	private void OnApplicationPause(bool paused)
	{
		if (paused)
		{
			this.DestroyRevDSP();
		}
		else if (!string.IsNullOrEmpty(this._file))
		{
			this.Initialize(this._file, this.MaxVolume);
		}
	}

	// Token: 0x060012E6 RID: 4838 RVA: 0x0005ADA4 File Offset: 0x00058FA4
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		if (this._dsp != null)
		{
			Dsp dsp = this._dsp;
			lock (dsp)
			{
				this._dsp.Render(RevEngineModel._buffer, num);
			}
			if (channels == 1)
			{
				Array.Copy(RevEngineModel._buffer, data, data.Length);
			}
			else
			{
				int num2 = 0;
				for (int i = 0; i < num; i++)
				{
					data[num2++] = RevEngineModel._buffer[i];
					data[num2++] = RevEngineModel._buffer[i];
				}
			}
		}
	}

	// Token: 0x060012E7 RID: 4839 RVA: 0x0005AE48 File Offset: 0x00059048
	private void Update()
	{
		if (this._dsp != null)
		{
			this._dsp.SetParam(DspParam.VOLUME, (!this._muted) ? (this._volume * RevEngineModel._sGlobalSFXVolume) : 0f);
			this._dsp.Update(global::UnityEngine.Time.deltaTime);
		}
	}

	// Token: 0x060012E8 RID: 4840 RVA: 0x000115AF File Offset: 0x0000F7AF
	private void OnDestroy()
	{
		this.DestroyRevDSP();
	}

	// Token: 0x060012E9 RID: 4841 RVA: 0x0005AEA0 File Offset: 0x000590A0
	private void DestroyRevDSP()
	{
		global::UnityEngine.Object.Destroy(base.GetComponent<AudioSource>());
		global::UnityEngine.Object.Destroy(this._clip);
		if (this._dsp != null)
		{
			Dsp dsp = this._dsp;
			lock (dsp)
			{
				this._dsp.SetParam(DspParam.VOLUME, 0f);
				this._dsp.Stop();
				Coroutines.Run(RevEngineModel.DestoryLater(this._dsp));
				this._dsp = null;
			}
		}
		this._clip = null;
	}

	// Token: 0x060012EA RID: 4842 RVA: 0x0005AF34 File Offset: 0x00059134
	private static IEnumerator DestoryLater(Dsp dsp)
	{
		yield return new WaitForSeconds(1f);
		if (dsp != null)
		{
			dsp.Dispose();
		}
		yield break;
	}

	// Token: 0x060012EB RID: 4843 RVA: 0x000115B7 File Offset: 0x0000F7B7
	private void SetParam(DspParam p, float value)
	{
		if (this._dsp != null)
		{
			this._dsp.SetParam(p, value);
		}
	}

	// Token: 0x060012EC RID: 4844 RVA: 0x000115D1 File Offset: 0x0000F7D1
	private float GetParam(DspParam p)
	{
		if (this._dsp != null)
		{
			return this._dsp.GetParam(p);
		}
		return -1f;
	}

	// Token: 0x04000D97 RID: 3479
	public string _defaultEngineSoundModFileName = string.Empty;

	// Token: 0x04000D98 RID: 3480
	public float _defaultMaxVolume = 0.5f;

	// Token: 0x04000D99 RID: 3481
	private static float _sGlobalSFXVolume = 1f;

	// Token: 0x04000D9A RID: 3482
	private static float[] _buffer = new float[22528];

	// Token: 0x04000D9B RID: 3483
	private float _volume;

	// Token: 0x04000D9C RID: 3484
	private Dsp _dsp;

	// Token: 0x04000D9D RID: 3485
	private float _maxVolume = 0.5f;

	// Token: 0x04000D9E RID: 3486
	private bool _muted;

	// Token: 0x04000D9F RID: 3487
	private string _file = string.Empty;

	// Token: 0x04000DA0 RID: 3488
	private AudioClip _clip;
}
