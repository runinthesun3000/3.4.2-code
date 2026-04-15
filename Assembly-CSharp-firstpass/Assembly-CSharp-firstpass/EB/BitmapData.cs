using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000081 RID: 129
	internal class BitmapData
	{
		// Token: 0x0600045B RID: 1115 RVA: 0x000211E8 File Offset: 0x0001F3E8
		public BitmapData(Texture2D texture, float scale)
		{
			this._text = texture;
			this.height = Mathf.RoundToInt((float)texture.height * scale);
			this.width = Mathf.RoundToInt((float)texture.width * scale);
			this._invWidth = 1f / (float)this.width;
			this._invHeight = 1f / (float)this.height;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00021250 File Offset: 0x0001F450
		public Color getPixelColor(int x, int y)
		{
			float num = Mathf.Clamp01((float)x * this._invWidth);
			float num2 = Mathf.Clamp01((float)y * this._invHeight);
			return this._text.GetPixelBilinear(num, num2);
		}

		// Token: 0x040002C9 RID: 713
		public int width;

		// Token: 0x040002CA RID: 714
		public int height;

		// Token: 0x040002CB RID: 715
		private Texture2D _text;

		// Token: 0x040002CC RID: 716
		private float _scale;

		// Token: 0x040002CD RID: 717
		private float _invWidth;

		// Token: 0x040002CE RID: 718
		private float _invHeight;
	}
}
