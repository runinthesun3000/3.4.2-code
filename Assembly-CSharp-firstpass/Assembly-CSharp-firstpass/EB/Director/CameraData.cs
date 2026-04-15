using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000B8 RID: 184
	public struct CameraData
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x000277B4 File Offset: 0x000259B4
		public CameraData(Camera cam)
		{
			this.position = cam.transform.position;
			this.rotation = cam.transform.rotation;
			this.orthographic = cam.orthographic;
			this.orthographicSize = cam.orthographicSize;
			if (cam.orthographic)
			{
				this.projection = cam.projectionMatrix;
			}
			else
			{
				this.projection = Matrix4x4.Perspective(cam.fov, cam.aspect, cam.near, cam.far);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0002783C File Offset: 0x00025A3C
		public static Matrix4x4 Lerp(Matrix4x4 a, Matrix4x4 b, float t)
		{
			Matrix4x4 matrix4x = default(Matrix4x4);
			matrix4x.SetRow(0, Vector4.Lerp(a.GetRow(0), b.GetRow(0), t));
			matrix4x.SetRow(1, Vector4.Lerp(a.GetRow(1), b.GetRow(1), t));
			matrix4x.SetRow(2, Vector4.Lerp(a.GetRow(2), b.GetRow(2), t));
			matrix4x.SetRow(3, Vector4.Lerp(a.GetRow(3), b.GetRow(3), t));
			return matrix4x;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000278CC File Offset: 0x00025ACC
		public static CameraData Lerp(CameraData from, CameraData to, float t)
		{
			CameraData cameraData;
			cameraData.projection = CameraData.Lerp(from.projection, to.projection, t);
			cameraData.position = Vector3.Lerp(from.position, to.position, t);
			cameraData.rotation = Quaternion.Lerp(from.rotation, to.rotation, t);
			cameraData.orthographic = to.orthographic;
			cameraData.orthographicSize = Mathf.Lerp(from.orthographicSize, to.orthographicSize, t);
			return cameraData;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00027954 File Offset: 0x00025B54
		public void Apply(Camera camera)
		{
			camera.orthographic = this.orthographic;
			camera.orthographicSize = this.orthographicSize;
			camera.projectionMatrix = this.projection;
			camera.transform.position = this.position;
			camera.transform.rotation = this.rotation;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000279A8 File Offset: 0x00025BA8
		public static implicit operator CameraData(Camera cam)
		{
			CameraData cameraData = new CameraData(cam);
			return cameraData;
		}

		// Token: 0x040003C5 RID: 965
		public Matrix4x4 projection;

		// Token: 0x040003C6 RID: 966
		public Vector3 position;

		// Token: 0x040003C7 RID: 967
		public Quaternion rotation;

		// Token: 0x040003C8 RID: 968
		public bool orthographic;

		// Token: 0x040003C9 RID: 969
		public float orthographicSize;
	}
}
