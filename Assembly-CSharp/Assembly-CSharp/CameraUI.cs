using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000277 RID: 631
public class CameraUI : MonoBehaviour
{
	// Token: 0x06000FBA RID: 4026 RVA: 0x00065A98 File Offset: 0x00063C98
	private void Start()
	{
		if (!Tuning.Instance.EnableFacebookPhotoShare)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonShare");
			objectExactMatch.collider.enabled = false;
			UIWidget[] componentsInChildren = objectExactMatch.GetComponentsInChildren<UIWidget>();
			foreach (UIWidget uiwidget in componentsInChildren)
			{
				uiwidget.alpha = 0.2f;
			}
		}
	}

	// Token: 0x06000FBB RID: 4027 RVA: 0x0000BF85 File Offset: 0x0000A185
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}

	// Token: 0x06000FBC RID: 4028 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
	private void OnShare()
	{
		if (!this._busy)
		{
			this._busy = true;
			base.StartCoroutine(this.DoShare());
		}
	}

	// Token: 0x06000FBD RID: 4029 RVA: 0x00065B04 File Offset: 0x00063D04
	private IEnumerator DoShare()
	{
		Camera cam = GameObject.Find("Main Camera").camera;
		if (cam != null)
		{
			GameObject shareCam = new GameObject("Share camera", new Type[] { typeof(Camera) });
			shareCam.camera.CopyFrom(cam);
			Texture2D carTexture = global::TextureUtils.TakeScreenshot(shareCam.camera, 512, 384);
			global::UnityEngine.Object.Destroy(shareCam);
			yield return base.StartCoroutine(PhotoManager.Instance.GenerateCompositeImage(carTexture, delegate(Texture2D tex)
			{
				PhotoManager.Instance.StorePhoto("sharing", tex);
				ScreenManager.Instance.OpenScreen("PhotoShareUI", false);
				this._busy = false;
			}));
		}
		yield break;
	}

	// Token: 0x040010EA RID: 4330
	private bool _busy;
}
