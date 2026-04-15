using System;
using UnityEngine;

// Token: 0x02000367 RID: 871
public class TachometerColorChanger : MonoBehaviour
{
	// Token: 0x0600170A RID: 5898 RVA: 0x0009C568 File Offset: 0x0009A768
	private void Start()
	{
		if (base.gameObject.GetComponent<UISprite>() != null)
		{
			this.sprite = base.gameObject.GetComponent<UISprite>();
			this.OriginalSpriteName = this.sprite.spriteName;
		}
		if (base.gameObject.GetComponent<UILabel>() != null)
		{
			this.label = base.gameObject.GetComponent<UILabel>();
			this.OriginalColor = this.label.color;
		}
	}

	// Token: 0x0600170B RID: 5899 RVA: 0x0009C5E8 File Offset: 0x0009A7E8
	public void UpdateTint(Color newColor, float angleMin, float angleMax)
	{
		if (this.Angle >= angleMin && this.Angle <= angleMax)
		{
			if (this.sprite != null)
			{
				if (newColor == Color.green)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "green_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "green_pin_long";
					}
				}
				else if (newColor == Color.red)
				{
					if (this.OriginalSpriteName == "blue_pin")
					{
						this.sprite.spriteName = "red_pin";
					}
					else if (this.OriginalSpriteName == "blue_pin_long")
					{
						this.sprite.spriteName = "red_pin_long";
					}
				}
			}
			if (this.label != null)
			{
				if (newColor == Color.green)
				{
					this.label.color = this.GreenColor;
				}
				else if (newColor == Color.red)
				{
					this.label.color = this.RedColor;
				}
			}
		}
		else
		{
			if (this.sprite != null && this.sprite.spriteName != this.OriginalSpriteName)
			{
				this.sprite.spriteName = this.OriginalSpriteName;
			}
			if (this.label != null && this.label.color != this.OriginalColor)
			{
				this.label.color = this.OriginalColor;
			}
		}
	}

	// Token: 0x040018E8 RID: 6376
	private UISprite sprite;

	// Token: 0x040018E9 RID: 6377
	private UILabel label;

	// Token: 0x040018EA RID: 6378
	public float Angle;

	// Token: 0x040018EB RID: 6379
	public Color OriginalColor = Color.white;

	// Token: 0x040018EC RID: 6380
	public string OriginalSpriteName;

	// Token: 0x040018ED RID: 6381
	private Color RedColor = new Color(0.784313738f, 0.196078435f, 0.196078435f, 1f);

	// Token: 0x040018EE RID: 6382
	private Color GreenColor = new Color(0.498039216f, 0.870588243f, 0.164705887f, 1f);
}
