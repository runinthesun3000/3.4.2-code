using System;
using Rev;
using UnityEngine;

// Token: 0x020002D8 RID: 728
public class RevSimulator : MonoBehaviour
{
	// Token: 0x170002B7 RID: 695
	// (set) Token: 0x060012F4 RID: 4852 RVA: 0x00011619 File Offset: 0x0000F819
	public float Throttle
	{
		set
		{
			this.SetParam(DspParam.THROTTLE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002B8 RID: 696
	// (set) Token: 0x060012F5 RID: 4853 RVA: 0x00011628 File Offset: 0x0000F828
	public float Brake
	{
		set
		{
			this.SetParam(DspParam.BRAKE, Mathf.Clamp01(value));
		}
	}

	// Token: 0x170002B9 RID: 697
	// (set) Token: 0x060012F6 RID: 4854 RVA: 0x00011637 File Offset: 0x0000F837
	public float Volume
	{
		set
		{
			this.SetParam(DspParam.VOLUME, Mathf.Clamp01(value));
		}
	}

	// Token: 0x060012F7 RID: 4855 RVA: 0x0005AFC4 File Offset: 0x000591C4
	private void Start()
	{
		AudioSettings.outputSampleRate = 24000;
		if (this.ModFile != null)
		{
			this._dsp = Dsp.Create(DspType.SIMULATOR, this.ModFile.bytes);
			this.Volume = 1f;
			this.Throttle = 0f;
			this.Brake = 0f;
			this._dsp.Play();
		}
	}

	// Token: 0x060012F8 RID: 4856 RVA: 0x000055D5 File Offset: 0x000037D5
	private void OnRead(float[] data)
	{
	}

	// Token: 0x060012F9 RID: 4857 RVA: 0x0005B030 File Offset: 0x00059230
	private void OnAudioFilterRead(float[] data, int channels)
	{
		int num = data.Length / channels;
		if (this._dsp != null)
		{
			this._dsp.Render(this._buffer, num);
			int num2 = 0;
			for (int i = 0; i < num; i++)
			{
				data[num2++] = this._buffer[i];
				data[num2++] = this._buffer[i];
			}
		}
	}

	// Token: 0x060012FA RID: 4858 RVA: 0x00011646 File Offset: 0x0000F846
	private void OnDestroy()
	{
		if (this._dsp != null)
		{
			this._dsp.Dispose();
			this._dsp = null;
		}
	}

	// Token: 0x060012FB RID: 4859 RVA: 0x00011665 File Offset: 0x0000F865
	private void Update()
	{
		if (this._dsp != null)
		{
			this._dsp.Update(Time.deltaTime);
		}
	}

	// Token: 0x060012FC RID: 4860 RVA: 0x00011682 File Offset: 0x0000F882
	private void SetParam(DspParam p, float value)
	{
		if (this._dsp != null)
		{
			this._dsp.SetParam(p, value);
		}
	}

	// Token: 0x04000DA6 RID: 3494
	private Dsp _dsp;

	// Token: 0x04000DA7 RID: 3495
	public TextAsset ModFile;

	// Token: 0x04000DA8 RID: 3496
	private float[] _buffer = new float[22528];
}
