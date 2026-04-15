using System;
using UnityEngine;

// Token: 0x020002CD RID: 717
[AddComponentMenu("NGUI/UI/Sprite (Tiled)")]
[ExecuteInEditMode]
public class UITiledSprite : UISlicedSprite
{
	// Token: 0x170002A9 RID: 681
	// (get) Token: 0x06001291 RID: 4753 RVA: 0x00010FDE File Offset: 0x0000F1DE
	public override Vector4 border
	{
		get
		{
			return Vector4.zero;
		}
	}

	// Token: 0x06001292 RID: 4754 RVA: 0x00059630 File Offset: 0x00057830
	public override void MakePixelPerfect()
	{
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)Mathf.RoundToInt(localPosition.x);
		localPosition.y = (float)Mathf.RoundToInt(localPosition.y);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		base.cachedTransform.localPosition = localPosition;
		Vector3 localScale = base.cachedTransform.localScale;
		localScale.x = (float)Mathf.RoundToInt(localScale.x);
		localScale.y = (float)Mathf.RoundToInt(localScale.y);
		localScale.z = 1f;
		base.cachedTransform.localScale = localScale;
	}

	// Token: 0x06001293 RID: 4755 RVA: 0x000596E0 File Offset: 0x000578E0
	public override void OnFill(BetterList<Vector3> verts, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		Texture mainTexture = this.material.mainTexture;
		if (mainTexture == null)
		{
			return;
		}
		Rect rect = this.mInner;
		if (base.atlas.coordinates == UIAtlas.Coordinates.TexCoords)
		{
			rect = NGUIMath.ConvertToPixels(rect, mainTexture.width, mainTexture.height, true);
		}
		Vector2 vector = base.cachedTransform.localScale;
		float pixelSize = base.atlas.pixelSize;
		float num = Mathf.Abs(rect.width / vector.x) * pixelSize;
		float num2 = Mathf.Abs(rect.height / vector.y) * pixelSize;
		if (num < 0.01f || num2 < 0.01f)
		{
			Debug.LogWarning("The tiled sprite (" + NGUITools.GetHierarchy(base.gameObject) + ") is too small.\nConsider using a bigger one.");
			num = 0.01f;
			num2 = 0.01f;
		}
		Vector2 vector2 = new Vector2(rect.xMin / (float)mainTexture.width, rect.yMin / (float)mainTexture.height);
		Vector2 vector3 = new Vector2(rect.xMax / (float)mainTexture.width, rect.yMax / (float)mainTexture.height);
		Vector2 vector4 = vector3;
		Color color = base.color;
		color.a *= this.mPanel.alpha;
		Color32 color2 = ((!base.atlas.premultipliedAlpha) ? color : NGUITools.ApplyPMA(color));
		for (float num3 = 0f; num3 < 1f; num3 += num2)
		{
			float num4 = 0f;
			vector4.x = vector3.x;
			float num5 = num3 + num2;
			if (num5 > 1f)
			{
				vector4.y = vector2.y + (vector3.y - vector2.y) * (1f - num3) / (num5 - num3);
				num5 = 1f;
			}
			while (num4 < 1f)
			{
				float num6 = num4 + num;
				if (num6 > 1f)
				{
					vector4.x = vector2.x + (vector3.x - vector2.x) * (1f - num4) / (num6 - num4);
					num6 = 1f;
				}
				verts.Add(new Vector3(num6, -num3, 0f));
				verts.Add(new Vector3(num6, -num5, 0f));
				verts.Add(new Vector3(num4, -num5, 0f));
				verts.Add(new Vector3(num4, -num3, 0f));
				uvs.Add(new Vector2(vector4.x, 1f - vector2.y));
				uvs.Add(new Vector2(vector4.x, 1f - vector4.y));
				uvs.Add(new Vector2(vector2.x, 1f - vector4.y));
				uvs.Add(new Vector2(vector2.x, 1f - vector2.y));
				cols.Add(color2);
				cols.Add(color2);
				cols.Add(color2);
				cols.Add(color2);
				num4 += num;
			}
		}
	}
}
