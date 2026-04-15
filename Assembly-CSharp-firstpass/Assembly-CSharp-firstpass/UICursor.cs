using System;
using UnityEngine;

// Token: 0x02000218 RID: 536
[AddComponentMenu("NGUI/Examples/UI Cursor")]
[RequireComponent(typeof(UISprite))]
public class UICursor : MonoBehaviour
{
	// Token: 0x06000E29 RID: 3625 RVA: 0x0000DCAB File Offset: 0x0000BEAB
	private void Awake()
	{
		UICursor.mInstance = this;
	}

	// Token: 0x06000E2A RID: 3626 RVA: 0x0000DCB3 File Offset: 0x0000BEB3
	private void OnDestroy()
	{
		UICursor.mInstance = null;
	}

	// Token: 0x06000E2B RID: 3627 RVA: 0x000412A8 File Offset: 0x0003F4A8
	private void Start()
	{
		this.mTrans = base.transform;
		this.mSprite = base.GetComponentInChildren<UISprite>();
		this.mAtlas = this.mSprite.atlas;
		this.mSpriteName = this.mSprite.spriteName;
		this.mSprite.depth = 100;
		if (this.uiCamera == null)
		{
			this.uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
	}

	// Token: 0x06000E2C RID: 3628 RVA: 0x00041324 File Offset: 0x0003F524
	private void Update()
	{
		if (this.mSprite.atlas != null)
		{
			Vector3 mousePosition = Input.mousePosition;
			if (this.uiCamera != null)
			{
				mousePosition.x = Mathf.Clamp01(mousePosition.x / (float)Screen.width);
				mousePosition.y = Mathf.Clamp01(mousePosition.y / (float)Screen.height);
				this.mTrans.position = this.uiCamera.ViewportToWorldPoint(mousePosition);
				if (this.uiCamera.isOrthoGraphic)
				{
					this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(this.mTrans.localPosition, this.mTrans.localScale);
				}
			}
			else
			{
				mousePosition.x -= (float)Screen.width * 0.5f;
				mousePosition.y -= (float)Screen.height * 0.5f;
				this.mTrans.localPosition = NGUIMath.ApplyHalfPixelOffset(mousePosition, this.mTrans.localScale);
			}
		}
	}

	// Token: 0x06000E2D RID: 3629 RVA: 0x0000DCBB File Offset: 0x0000BEBB
	public static void Clear()
	{
		UICursor.Set(UICursor.mInstance.mAtlas, UICursor.mInstance.mSpriteName);
	}

	// Token: 0x06000E2E RID: 3630 RVA: 0x00041434 File Offset: 0x0003F634
	public static void Set(UIAtlas atlas, string sprite)
	{
		if (UICursor.mInstance != null)
		{
			UICursor.mInstance.mSprite.atlas = atlas;
			UICursor.mInstance.mSprite.spriteName = sprite;
			UICursor.mInstance.mSprite.MakePixelPerfect();
			UICursor.mInstance.Update();
		}
	}

	// Token: 0x0400094B RID: 2379
	private static UICursor mInstance;

	// Token: 0x0400094C RID: 2380
	public Camera uiCamera;

	// Token: 0x0400094D RID: 2381
	private Transform mTrans;

	// Token: 0x0400094E RID: 2382
	private UISprite mSprite;

	// Token: 0x0400094F RID: 2383
	private UIAtlas mAtlas;

	// Token: 0x04000950 RID: 2384
	private string mSpriteName;
}
