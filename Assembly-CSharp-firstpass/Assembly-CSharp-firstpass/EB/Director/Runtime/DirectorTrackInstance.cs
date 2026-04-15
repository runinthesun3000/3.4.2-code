using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C5 RID: 197
	public class DirectorTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005E7 RID: 1511 RVA: 0x00028BA4 File Offset: 0x00026DA4
		private CameraData GetCamera(int id)
		{
			Camera camera;
			if (this._cameraMap.TryGetValue(id, out camera))
			{
				return new CameraData(camera);
			}
			return new CameraData(this._camera);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00028BD8 File Offset: 0x00026DD8
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			CameraData camera = this.GetCamera((int)from.ByteValue);
			CameraData camera2 = this.GetCamera((int)to.ByteValue);
			CameraData.Lerp(camera, camera2, blend).Apply(this._camera);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00028C18 File Offset: 0x00026E18
		public override void SaveState()
		{
			this._camera = new GameObject("director_camera for " + this._parent.name, new Type[] { typeof(Camera) }).GetComponent<Camera>();
			global::UnityEngine.Object.DontDestroyOnLoad(this._camera.gameObject);
			this._main = Camera.mainCamera;
			float num = (float)Screen.width / (float)Screen.height;
			if (!Application.isPlaying)
			{
				num = 1.33333337f;
			}
			if (this._main != null)
			{
				if (this._main.cullingMask != 0)
				{
					DirectorTrackInstance._mainCullingMask = this._main.cullingMask;
				}
				this._camera.cullingMask = DirectorTrackInstance._mainCullingMask;
				this._camera.depth = 0f;
				this._camera.clearFlags = this._main.clearFlags;
				this._camera.backgroundColor = this._main.backgroundColor;
				this._camera.layerCullDistances = this._main.layerCullDistances;
				this._camera.depthTextureMode = this._main.depthTextureMode;
				this._camera.renderingPath = this._main.renderingPath;
				this._main.enabled = false;
				this._main.tag = string.Empty;
				this._cameraMap[0] = this._main;
				Debug.Log("MainCamera:" + this._main.name, new object[0]);
			}
			else
			{
				Debug.LogWarning("NO MAIN CAMERA!", new object[0]);
			}
			this._camera.aspect = num;
			this._camera.tag = "MainCamera";
			foreach (GroupInstance groupInstance in this._parent.Instances)
			{
				if (groupInstance._group.type == GroupType.Camera)
				{
					GameObject target = groupInstance._target;
					if (target != null)
					{
						Camera camera = target.camera;
						if (camera != null)
						{
							this._cameraMap[groupInstance._group.id] = camera;
							camera.ResetProjectionMatrix();
							camera.ResetWorldToCameraMatrix();
							camera.ResetAspect();
							camera.aspect = num;
						}
					}
				}
			}
			this._parent.DirectorCamera = this._camera.gameObject;
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00028EA4 File Offset: 0x000270A4
		public override void RestoreState()
		{
			if (this._camera != null)
			{
				global::UnityEngine.Object.DestroyImmediate(this._camera.gameObject);
			}
			if (this._main != null)
			{
				this._main.enabled = true;
				this._main.tag = "MainCamera";
				this._main.ResetAspect();
				this._main.ResetProjectionMatrix();
				this._main.ResetWorldToCameraMatrix();
			}
			this._parent.DirectorCamera = null;
		}

		// Token: 0x040003F3 RID: 1011
		private Camera _camera;

		// Token: 0x040003F4 RID: 1012
		private Camera _main;

		// Token: 0x040003F5 RID: 1013
		private Dictionary<int, Camera> _cameraMap = new Dictionary<int, Camera>();

		// Token: 0x040003F6 RID: 1014
		private static int _mainCullingMask;
	}
}
