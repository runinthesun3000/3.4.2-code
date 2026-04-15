using System;
using UnityEngine;

// Token: 0x0200022E RID: 558
[AddComponentMenu("NGUI/Examples/Drag & Drop Surface")]
public class DragDropSurface : MonoBehaviour
{
	// Token: 0x06000E7D RID: 3709 RVA: 0x0004289C File Offset: 0x00040A9C
	private void OnDrop(GameObject go)
	{
		DragDropItem component = go.GetComponent<DragDropItem>();
		if (component != null)
		{
			GameObject gameObject = NGUITools.AddChild(base.gameObject, component.prefab);
			Transform transform = gameObject.transform;
			transform.position = UICamera.lastHit.point;
			if (this.rotatePlacedObject)
			{
				transform.rotation = Quaternion.LookRotation(UICamera.lastHit.normal) * Quaternion.Euler(90f, 0f, 0f);
			}
			global::UnityEngine.Object.Destroy(go);
		}
	}

	// Token: 0x040009B9 RID: 2489
	public bool rotatePlacedObject;
}
