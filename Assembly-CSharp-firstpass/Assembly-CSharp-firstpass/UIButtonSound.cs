using System;
using UnityEngine;

// Token: 0x02000248 RID: 584
[AddComponentMenu("NGUI/Interaction/Button Sound")]
public class UIButtonSound : MonoBehaviour
{
	// Token: 0x06000EEB RID: 3819 RVA: 0x00044330 File Offset: 0x00042530
	private void OnHover(bool isOver)
	{
		if (base.enabled && ((isOver && this.trigger == UIButtonSound.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonSound.Trigger.OnMouseOut)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06000EEC RID: 3820 RVA: 0x00044384 File Offset: 0x00042584
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonSound.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonSound.Trigger.OnRelease)))
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x06000EED RID: 3821 RVA: 0x0000E79C File Offset: 0x0000C99C
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonSound.Trigger.OnClick)
		{
			NGUITools.PlaySound(this.audioClip, this.volume, this.pitch);
		}
	}

	// Token: 0x04000A30 RID: 2608
	public AudioClip audioClip;

	// Token: 0x04000A31 RID: 2609
	public UIButtonSound.Trigger trigger;

	// Token: 0x04000A32 RID: 2610
	public float volume = 1f;

	// Token: 0x04000A33 RID: 2611
	public float pitch = 1f;

	// Token: 0x02000249 RID: 585
	public enum Trigger
	{
		// Token: 0x04000A35 RID: 2613
		OnClick,
		// Token: 0x04000A36 RID: 2614
		OnMouseOver,
		// Token: 0x04000A37 RID: 2615
		OnMouseOut,
		// Token: 0x04000A38 RID: 2616
		OnPress,
		// Token: 0x04000A39 RID: 2617
		OnRelease
	}
}
