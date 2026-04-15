using System;
using UnityEngine;

// Token: 0x0200025C RID: 604
[AddComponentMenu("NGUI/UI/Image Button")]
[ExecuteInEditMode]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x06000F58 RID: 3928 RVA: 0x0000EE2F File Offset: 0x0000D02F
	private void OnEnable()
	{
		if (this.target != null)
		{
			this.target.spriteName = ((!UICamera.IsHighlighted(base.gameObject)) ? this.normalSprite : this.hoverSprite);
		}
	}

	// Token: 0x06000F59 RID: 3929 RVA: 0x0000EE6E File Offset: 0x0000D06E
	private void Start()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
	}

	// Token: 0x06000F5A RID: 3930 RVA: 0x00046C5C File Offset: 0x00044E5C
	private void OnHover(bool isOver)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!isOver) ? this.normalSprite : this.hoverSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x06000F5B RID: 3931 RVA: 0x00046CB4 File Offset: 0x00044EB4
	private void OnPress(bool pressed)
	{
		if (base.enabled && this.target != null)
		{
			this.target.spriteName = ((!pressed) ? this.normalSprite : this.pressedSprite);
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x04000AB9 RID: 2745
	public UISprite target;

	// Token: 0x04000ABA RID: 2746
	public string normalSprite;

	// Token: 0x04000ABB RID: 2747
	public string hoverSprite;

	// Token: 0x04000ABC RID: 2748
	public string pressedSprite;
}
