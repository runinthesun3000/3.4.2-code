using System;
using UnityEngine;

// Token: 0x020002CF RID: 719
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Viewport Camera")]
public class UIViewport : MonoBehaviour
{
	// Token: 0x0600129D RID: 4765 RVA: 0x00011255 File Offset: 0x0000F455
	private void Start()
	{
		this.mCam = base.camera;
		if (this.sourceCamera == null)
		{
			this.sourceCamera = Camera.main;
		}
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x00059FDC File Offset: 0x000581DC
	private void LateUpdate()
	{
		if (this.topLeft != null && this.bottomRight != null)
		{
			Vector3 vector = this.sourceCamera.WorldToScreenPoint(this.topLeft.position);
			Vector3 vector2 = this.sourceCamera.WorldToScreenPoint(this.bottomRight.position);
			Rect rect = new Rect(vector.x / (float)Screen.width, vector2.y / (float)Screen.height, (vector2.x - vector.x) / (float)Screen.width, (vector.y - vector2.y) / (float)Screen.height);
			float num = this.fullSize * rect.height;
			if (rect != this.mCam.rect)
			{
				this.mCam.rect = rect;
			}
			if (this.mCam.orthographicSize != num)
			{
				this.mCam.orthographicSize = num;
			}
		}
	}

	// Token: 0x04000D67 RID: 3431
	public Camera sourceCamera;

	// Token: 0x04000D68 RID: 3432
	public Transform topLeft;

	// Token: 0x04000D69 RID: 3433
	public Transform bottomRight;

	// Token: 0x04000D6A RID: 3434
	public float fullSize = 1f;

	// Token: 0x04000D6B RID: 3435
	private Camera mCam;
}
