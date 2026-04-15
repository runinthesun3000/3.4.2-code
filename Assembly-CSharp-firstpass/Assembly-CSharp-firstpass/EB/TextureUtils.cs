using System;
using UnityEngine;

namespace EB
{
	// Token: 0x020000A8 RID: 168
	public static class TextureUtils
	{
		// Token: 0x06000536 RID: 1334 RVA: 0x00025964 File Offset: 0x00023B64
		public static Texture2D GetFader(Color color)
		{
			Texture2D texture2D = new Texture2D(1, 1);
			texture2D.SetPixel(0, 0, color);
			texture2D.Apply();
			global::UnityEngine.Object.DontDestroyOnLoad(texture2D);
			return texture2D;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00025990 File Offset: 0x00023B90
		public static Texture2D FromRenderTexture(RenderTexture rt, bool mipMaps = false, bool readable = true)
		{
			Texture2D texture2D = new Texture2D(rt.width, rt.height, TextureFormat.ARGB32, mipMaps);
			return TextureUtils.FromRenderTexture(rt, texture2D, mipMaps, readable);
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x000259BC File Offset: 0x00023BBC
		public static Texture2D FromRenderTexture(RenderTexture rt, Texture2D texture, bool mipMaps = false, bool readable = true)
		{
			RenderTexture active = RenderTexture.active;
			RenderTexture.active = rt;
			texture.ReadPixels(new Rect(0f, 0f, (float)rt.width, (float)rt.height), 0, 0);
			RenderTexture.active = active;
			texture.Apply(mipMaps, !readable);
			return texture;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00025A0C File Offset: 0x00023C0C
		public static byte[] ToPNG(RenderTexture rt)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToPNG(texture2D);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00008512 File Offset: 0x00006712
		public static byte[] ToPNG(Texture2D texture)
		{
			return texture.EncodeToPNG();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x00025A30 File Offset: 0x00023C30
		public static byte[] ToJPG(RenderTexture rt, float quality)
		{
			Texture2D texture2D = TextureUtils.FromRenderTexture(rt, false, true);
			byte[] array = TextureUtils.ToJPG(texture2D, quality);
			global::UnityEngine.Object.Destroy(texture2D);
			return array;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x00025A58 File Offset: 0x00023C58
		public static byte[] ToJPG(Texture2D texture, float quality)
		{
			JPGEncoder jpgencoder = new JPGEncoder(texture, quality);
			return jpgencoder.GetBytes();
		}
	}
}
