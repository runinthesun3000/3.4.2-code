using System;
using UnityEngine;

// Token: 0x02000250 RID: 592
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Camera")]
public class UIDragCamera : IgnoreTimeScale
{
	// Token: 0x06000F11 RID: 3857 RVA: 0x00044D70 File Offset: 0x00042F70
	private void Awake()
	{
		if (this.target != null)
		{
			if (this.draggableCamera == null)
			{
				this.draggableCamera = this.target.GetComponent<UIDraggableCamera>();
				if (this.draggableCamera == null)
				{
					this.draggableCamera = this.target.gameObject.AddComponent<UIDraggableCamera>();
				}
			}
			this.target = null;
		}
		else if (this.draggableCamera == null)
		{
			this.draggableCamera = NGUITools.FindInParents<UIDraggableCamera>(base.gameObject);
		}
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x0000E962 File Offset: 0x0000CB62
	private void OnPress(bool isPressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Press(isPressed);
		}
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x0000E99C File Offset: 0x0000CB9C
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Drag(delta);
		}
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x0000E9D6 File Offset: 0x0000CBD6
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggableCamera != null)
		{
			this.draggableCamera.Scroll(delta);
		}
	}

	// Token: 0x04000A5D RID: 2653
	public UIDraggableCamera draggableCamera;

	// Token: 0x04000A5E RID: 2654
	[SerializeField]
	[HideInInspector]
	private Component target;
}
