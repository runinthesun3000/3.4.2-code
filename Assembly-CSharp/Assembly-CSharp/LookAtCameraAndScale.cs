using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class LookAtCameraAndScale : MonoBehaviour
{
	// Token: 0x060001B0 RID: 432 RVA: 0x00003475 File Offset: 0x00001675
	private void Start()
	{
		base.StartCoroutine("Initialize");
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x00019580 File Offset: 0x00017780
	private IEnumerator Initialize()
	{
		while (!this._initialized)
		{
			this.SetMainCamera();
			this._origScale = base.transform.localScale;
			this._startingDistance = Vector3.Magnitude(this._cameraToLookAt.transform.position - base.transform.position);
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0001959C File Offset: 0x0001779C
	private void SetMainCamera()
	{
		if (GameObject.Find("Main Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Main Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x000195F0 File Offset: 0x000177F0
	private void SetDirectorCamera()
	{
		if (GameObject.Find("Director Camera") != null)
		{
			this._cameraToLookAt = GameObject.Find("Director Camera").GetComponentInChildren<Camera>();
			this._initialized = true;
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x060001B4 RID: 436 RVA: 0x00019644 File Offset: 0x00017844
	private void Update()
	{
		if (this._initialized && this._cameraToLookAt != null)
		{
			if (this._cameraToLookAt.enabled)
			{
				if (this._cameraToLookAt.gameObject.active)
				{
					base.transform.LookAt(Vector3.Lerp(this._lastLookAtPosition, this._cameraToLookAt.transform.position, Time.deltaTime * 5f));
					float num = Mathf.Pow(Vector3.Magnitude(this._cameraToLookAt.transform.position - base.transform.position) / this._startingDistance, this._scaleFactor);
					base.transform.localScale = this._origScale * num;
				}
				if (this._cameraToLookAt.name == "Main Camera")
				{
					base.transform.localEulerAngles = new Vector3(base.transform.localEulerAngles.x, 90f, base.transform.localEulerAngles.z);
				}
				else
				{
					base.transform.eulerAngles = new Vector3(base.transform.eulerAngles.x, 180f + this._cameraToLookAt.transform.eulerAngles.y, base.transform.eulerAngles.z);
				}
			}
			else
			{
				this.SetDirectorCamera();
			}
			this._lastLookAtPosition = this._cameraToLookAt.transform.position;
		}
	}

	// Token: 0x040001AC RID: 428
	private float _scaleFactor = 1.2f;

	// Token: 0x040001AD RID: 429
	private Camera _cameraToLookAt;

	// Token: 0x040001AE RID: 430
	private bool _initialized;

	// Token: 0x040001AF RID: 431
	private float _startingDistance;

	// Token: 0x040001B0 RID: 432
	private Vector3 _origScale;

	// Token: 0x040001B1 RID: 433
	private Vector3 _lastLookAtPosition;
}
