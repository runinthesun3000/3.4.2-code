using System;
using UnityEngine;

// Token: 0x0200008E RID: 142
[ExecuteInEditMode]
public class SceneViewCameraFollower : MonoBehaviour
{
	// Token: 0x0200008F RID: 143
	[Serializable]
	public class SceneViewFollower
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x000277A4 File Offset: 0x000259A4
		private SceneViewFollower()
		{
			this.enable = false;
			this.positionOffset = Vector3.zero;
			this.enableFixedRotation = false;
			this.fixedRotation = Vector3.zero;
			this.size = 5f;
			this.orthographic = true;
			this.sceneViewIndex = 0;
		}

		// Token: 0x04000441 RID: 1089
		public bool enable;

		// Token: 0x04000442 RID: 1090
		public Vector3 positionOffset;

		// Token: 0x04000443 RID: 1091
		public bool enableFixedRotation;

		// Token: 0x04000444 RID: 1092
		public Vector3 fixedRotation;

		// Token: 0x04000445 RID: 1093
		public Transform targetTransform;

		// Token: 0x04000446 RID: 1094
		public float size;

		// Token: 0x04000447 RID: 1095
		public bool orthographic;

		// Token: 0x04000448 RID: 1096
		public int sceneViewIndex;
	}
}
