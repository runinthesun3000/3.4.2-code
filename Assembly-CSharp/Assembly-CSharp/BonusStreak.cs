using System;
using UnityEngine;

// Token: 0x020002E3 RID: 739
public class BonusStreak : MonoBehaviour
{
	// Token: 0x06001320 RID: 4896 RVA: 0x0007D2D0 File Offset: 0x0007B4D0
	public void Init(string text, BonusStreak.TEXT_SIZE textSize, BonusStreak.TEXT_COLOR textColor)
	{
		UILabel component = base.gameObject.GetComponent<UILabel>();
		component.text = text;
		if (textColor == BonusStreak.TEXT_COLOR.BRIGHT)
		{
			component.color = this._brightColor;
		}
		else
		{
			component.color = this._darkColor;
		}
		if (textSize == BonusStreak.TEXT_SIZE.SMALL)
		{
			base.gameObject.transform.localScale = this._scaleSmall;
		}
		else
		{
			base.gameObject.transform.localScale = this._scaleBig;
		}
	}

	// Token: 0x04001478 RID: 5240
	public Color _darkColor = Color.white;

	// Token: 0x04001479 RID: 5241
	public Color _brightColor = Color.white;

	// Token: 0x0400147A RID: 5242
	public Vector3 _scaleBig = default(Vector3);

	// Token: 0x0400147B RID: 5243
	public Vector3 _scaleSmall = default(Vector3);

	// Token: 0x020002E4 RID: 740
	public enum TEXT_SIZE
	{
		// Token: 0x0400147D RID: 5245
		SMALL,
		// Token: 0x0400147E RID: 5246
		LARGE
	}

	// Token: 0x020002E5 RID: 741
	public enum TEXT_COLOR
	{
		// Token: 0x04001480 RID: 5248
		DARK,
		// Token: 0x04001481 RID: 5249
		BRIGHT
	}
}
