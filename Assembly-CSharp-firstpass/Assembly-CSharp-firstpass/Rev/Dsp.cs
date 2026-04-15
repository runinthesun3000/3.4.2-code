using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace Rev
{
	// Token: 0x020002D5 RID: 725
	public class Dsp : IDisposable
	{
		// Token: 0x060012BE RID: 4798 RVA: 0x00011347 File Offset: 0x0000F547
		private Dsp(IntPtr handle, IntPtr dataPtr)
		{
			Debug.Log("H/W Audio sample rate: " + AudioSettings.outputSampleRate);
			this._raw = handle;
			this._data = dataPtr;
		}

		// Token: 0x060012C0 RID: 4800
		[DllImport("rev")]
		private static extern IntPtr REV_Create(int type, IntPtr userData);

		// Token: 0x060012C1 RID: 4801
		[DllImport("rev")]
		private static extern void REV_Destroy(IntPtr raw);

		// Token: 0x060012C2 RID: 4802
		[DllImport("rev")]
		private static extern void REV_Play(IntPtr raw);

		// Token: 0x060012C3 RID: 4803
		[DllImport("rev")]
		private static extern void REV_Stop(IntPtr raw);

		// Token: 0x060012C4 RID: 4804
		[DllImport("rev")]
		private static extern void REV_SetParam(IntPtr raw, int index, float value);

		// Token: 0x060012C5 RID: 4805
		[DllImport("rev")]
		private static extern float REV_GetParam(IntPtr raw, int index);

		// Token: 0x060012C6 RID: 4806
		[DllImport("rev")]
		private static extern void REV_Update(IntPtr raw, float dT);

		// Token: 0x060012C7 RID: 4807
		[DllImport("rev")]
		private static extern void REV_Render(IntPtr raw, float[] buffer, int length);

		// Token: 0x060012C8 RID: 4808 RVA: 0x0005AB4C File Offset: 0x00058D4C
		public void Dispose()
		{
			this.Stop();
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Destroy(this._raw);
			}
			if (this._data != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this._data);
			}
			Dsp._refCount--;
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00011376 File Offset: 0x0000F576
		public void Play()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Play(this._raw);
			}
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x00011398 File Offset: 0x0000F598
		public void Stop()
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Stop(this._raw);
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x000113BA File Offset: 0x0000F5BA
		public void SetParam(DspParam index, float value)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_SetParam(this._raw, (int)index, value);
			}
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x000113DE File Offset: 0x0000F5DE
		public float GetParam(DspParam index)
		{
			if (this._raw != IntPtr.Zero)
			{
				return Dsp.REV_GetParam(this._raw, (int)index);
			}
			return 0f;
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x00011407 File Offset: 0x0000F607
		public void Update(float dt)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Update(this._raw, dt);
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0001142A File Offset: 0x0000F62A
		public void Render(float[] buffer, int length)
		{
			if (this._raw != IntPtr.Zero)
			{
				Dsp.REV_Render(this._raw, buffer, length);
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0005ABAC File Offset: 0x00058DAC
		public static Dsp Create(DspType type, byte[] data)
		{
			Dsp._refCount++;
			IntPtr intPtr = Marshal.AllocHGlobal(data.Length + 16);
			ulong num = (ulong)intPtr.ToInt64();
			ulong num2 = num % 16UL;
			if (num2 != 0UL)
			{
				num += 16UL - num2;
			}
			IntPtr intPtr2 = new IntPtr((long)num);
			Marshal.Copy(data, 0, intPtr2, data.Length);
			IntPtr intPtr3 = IntPtr.Zero;
			try
			{
				intPtr3 = Dsp.REV_Create((int)type, intPtr2);
			}
			catch (Exception ex)
			{
				Debug.LogWarning("Failed to load Rev plugin: " + ex.ToString());
			}
			return new Dsp(intPtr3, intPtr);
		}

		// Token: 0x04000D93 RID: 3475
		private const string DLL_NAME = "rev";

		// Token: 0x04000D94 RID: 3476
		private static int _refCount;

		// Token: 0x04000D95 RID: 3477
		private IntPtr _raw;

		// Token: 0x04000D96 RID: 3478
		private IntPtr _data;
	}
}
