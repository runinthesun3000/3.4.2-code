using System;
using UnityEngine;

// Token: 0x0200026C RID: 620
[RequireComponent(typeof(UISlider))]
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x06000FBA RID: 4026 RVA: 0x0000F207 File Offset: 0x0000D407
	private void Awake()
	{
		this.mSlider = base.GetComponent<UISlider>();
		this.mSlider.sliderValue = NGUITools.soundVolume;
		this.mSlider.eventReceiver = base.gameObject;
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0000F236 File Offset: 0x0000D436
	private void OnSliderChange(float val)
	{
		NGUITools.soundVolume = val;
	}

	// Token: 0x04000B13 RID: 2835
	private UISlider mSlider;
}
