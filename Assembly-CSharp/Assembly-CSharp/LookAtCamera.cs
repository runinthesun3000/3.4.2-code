using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class LookAtCamera : MonoBehaviour
{
	// Token: 0x060001A5 RID: 421 RVA: 0x00003475 File Offset: 0x00001675
	private void Start()
	{
		base.StartCoroutine("Initialize");
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x000193DC File Offset: 0x000175DC
	private IEnumerator Initialize()
	{
		while (!this._initialized)
		{
			this.SetCamera();
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x000193F8 File Offset: 0x000175F8
	private void SetCamera()
	{
		if (GameObject.Find("Director Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Director Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
		}
		else if (GameObject.Find("Main Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Main Camera").camera;
			this._initialized = true;
		}
		else if (GameObject.Find("MainCamera") != null)
		{
			this._cameraToLookAt = GameObject.Find("MainCamera").camera;
			this._initialized = true;
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x000194A4 File Offset: 0x000176A4
	private void Update()
	{
		if (this._initialized && this._cameraToLookAt != null)
		{
			if (this._cameraToLookAt.gameObject.active)
			{
				base.transform.LookAt(this._cameraToLookAt.transform);
			}
		}
		else
		{
			this._initialized = false;
			this.SetCamera();
		}
	}

	// Token: 0x040001A7 RID: 423
	private Camera _cameraToLookAt;

	// Token: 0x040001A8 RID: 424
	private bool _initialized;
}
