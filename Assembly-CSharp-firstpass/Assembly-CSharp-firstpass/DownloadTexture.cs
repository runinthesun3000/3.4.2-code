using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000229 RID: 553
[RequireComponent(typeof(UITexture))]
public class DownloadTexture : MonoBehaviour
{
	// Token: 0x06000E6B RID: 3691 RVA: 0x00042580 File Offset: 0x00040780
	private IEnumerator Start()
	{
		WWW www = new WWW(this.url);
		yield return www;
		this.mTex = www.texture;
		if (this.mTex != null)
		{
			UITexture ut = base.GetComponent<UITexture>();
			if (ut.material == null)
			{
				this.mMat = new Material(Shader.Find("Unlit/Transparent Colored"));
			}
			else
			{
				this.mMat = new Material(ut.material);
			}
			ut.material = this.mMat;
			this.mMat.mainTexture = this.mTex;
			ut.MakePixelPerfect();
		}
		www.Dispose();
		yield break;
	}

	// Token: 0x06000E6C RID: 3692 RVA: 0x0000DFFC File Offset: 0x0000C1FC
	private void OnDestroy()
	{
		if (this.mMat != null)
		{
			global::UnityEngine.Object.Destroy(this.mMat);
		}
		if (this.mTex != null)
		{
			global::UnityEngine.Object.Destroy(this.mTex);
		}
	}

	// Token: 0x040009AC RID: 2476
	public string url = "http://www.tasharen.com/misc/logo.png";

	// Token: 0x040009AD RID: 2477
	private Material mMat;

	// Token: 0x040009AE RID: 2478
	private Texture2D mTex;
}
