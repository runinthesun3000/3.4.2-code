using System;
using UnityEngine;

// Token: 0x0200021D RID: 541
[AddComponentMenu("NGUI/Examples/Item Attachment Point")]
public class InvAttachmentPoint : MonoBehaviour
{
	// Token: 0x06000E44 RID: 3652 RVA: 0x00041A34 File Offset: 0x0003FC34
	public GameObject Attach(GameObject prefab)
	{
		if (this.mPrefab != prefab)
		{
			this.mPrefab = prefab;
			if (this.mChild != null)
			{
				global::UnityEngine.Object.Destroy(this.mChild);
			}
			if (this.mPrefab != null)
			{
				Transform transform = base.transform;
				this.mChild = global::UnityEngine.Object.Instantiate(this.mPrefab, transform.position, transform.rotation) as GameObject;
				Transform transform2 = this.mChild.transform;
				transform2.parent = transform;
				transform2.localPosition = Vector3.zero;
				transform2.localRotation = Quaternion.identity;
				transform2.localScale = Vector3.one;
			}
		}
		return this.mChild;
	}

	// Token: 0x04000966 RID: 2406
	public InvBaseItem.Slot slot;

	// Token: 0x04000967 RID: 2407
	private GameObject mPrefab;

	// Token: 0x04000968 RID: 2408
	private GameObject mChild;
}
