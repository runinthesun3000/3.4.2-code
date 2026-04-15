using System;
using UnityEngine;

// Token: 0x02000038 RID: 56
public class CarCameraController : MonoBehaviour
{
	// Token: 0x0600018E RID: 398 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x0600018F RID: 399 RVA: 0x00019054 File Offset: 0x00017254
	private void Update()
	{
		if (this._locator_camera_drift_left == null)
		{
			return;
		}
		base.transform.position = this._locator_camera_drift_left.transform.position;
		base.transform.rotation = this._locator_camera_drift_left.transform.rotation;
	}

	// Token: 0x06000190 RID: 400 RVA: 0x000033A1 File Offset: 0x000015A1
	private void OnPlayerReady(GameObject player)
	{
		this._locator_camera_drift_left = player;
	}

	// Token: 0x0400017C RID: 380
	public GameObject _locator_camera_drift_left;
}
