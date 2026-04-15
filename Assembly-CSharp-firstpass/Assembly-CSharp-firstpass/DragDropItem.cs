using System;
using UnityEngine;

// Token: 0x0200022C RID: 556
[AddComponentMenu("NGUI/Examples/Drag & Drop Item")]
public class DragDropItem : MonoBehaviour
{
	// Token: 0x06000E75 RID: 3701 RVA: 0x000426D8 File Offset: 0x000408D8
	private void UpdateTable()
	{
		UITable uitable = NGUITools.FindInParents<UITable>(base.gameObject);
		if (uitable != null)
		{
			uitable.repositionNow = true;
		}
	}

	// Token: 0x06000E76 RID: 3702 RVA: 0x00042704 File Offset: 0x00040904
	private void Drop()
	{
		Collider collider = UICamera.lastHit.collider;
		DragDropContainer dragDropContainer = ((!(collider != null)) ? null : collider.gameObject.GetComponent<DragDropContainer>());
		if (dragDropContainer != null)
		{
			this.mTrans.parent = dragDropContainer.transform;
			Vector3 localPosition = this.mTrans.localPosition;
			localPosition.z = 0f;
			this.mTrans.localPosition = localPosition;
		}
		else
		{
			this.mTrans.parent = this.mParent;
		}
		this.UpdateTable();
		base.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x06000E77 RID: 3703 RVA: 0x0000E047 File Offset: 0x0000C247
	private void Awake()
	{
		this.mTrans = base.transform;
	}

	// Token: 0x06000E78 RID: 3704 RVA: 0x000427A4 File Offset: 0x000409A4
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && UICamera.currentTouchID > -2)
		{
			if (!this.mIsDragging)
			{
				this.mIsDragging = true;
				this.mParent = this.mTrans.parent;
				this.mTrans.parent = DragDropRoot.root;
				Vector3 localPosition = this.mTrans.localPosition;
				localPosition.z = 0f;
				this.mTrans.localPosition = localPosition;
				this.mTrans.BroadcastMessage("CheckParent", SendMessageOptions.DontRequireReceiver);
			}
			else
			{
				this.mTrans.localPosition += delta;
			}
		}
	}

	// Token: 0x06000E79 RID: 3705 RVA: 0x00042854 File Offset: 0x00040A54
	private void OnPress(bool isPressed)
	{
		if (base.enabled)
		{
			this.mIsDragging = false;
			Collider collider = base.collider;
			if (collider != null)
			{
				collider.enabled = !isPressed;
			}
			if (!isPressed)
			{
				this.Drop();
			}
		}
	}

	// Token: 0x040009B4 RID: 2484
	public GameObject prefab;

	// Token: 0x040009B5 RID: 2485
	private Transform mTrans;

	// Token: 0x040009B6 RID: 2486
	private bool mIsDragging;

	// Token: 0x040009B7 RID: 2487
	private Transform mParent;
}
