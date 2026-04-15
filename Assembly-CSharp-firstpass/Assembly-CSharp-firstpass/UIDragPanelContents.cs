using System;
using UnityEngine;

// Token: 0x02000253 RID: 595
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Drag Panel Contents")]
public class UIDragPanelContents : MonoBehaviour
{
	// Token: 0x06000F1C RID: 3868 RVA: 0x000453B4 File Offset: 0x000435B4
	private void Awake()
	{
		if (this.panel != null)
		{
			if (this.draggablePanel == null)
			{
				this.draggablePanel = this.panel.GetComponent<UIDraggablePanel>();
				if (this.draggablePanel == null)
				{
					this.draggablePanel = this.panel.gameObject.AddComponent<UIDraggablePanel>();
				}
			}
			this.panel = null;
		}
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x0000EA40 File Offset: 0x0000CC40
	private void Start()
	{
		if (this.draggablePanel == null)
		{
			this.draggablePanel = NGUITools.FindInParents<UIDraggablePanel>(base.gameObject);
		}
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x0000EA64 File Offset: 0x0000CC64
	private void OnPress(bool pressed)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Press(pressed);
		}
	}

	// Token: 0x06000F1F RID: 3871 RVA: 0x0000EA9E File Offset: 0x0000CC9E
	private void OnDrag(Vector2 delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Drag(delta);
		}
	}

	// Token: 0x06000F20 RID: 3872 RVA: 0x0000EAD8 File Offset: 0x0000CCD8
	private void OnScroll(float delta)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.draggablePanel != null)
		{
			this.draggablePanel.Scroll(delta);
		}
	}

	// Token: 0x04000A70 RID: 2672
	public UIDraggablePanel draggablePanel;

	// Token: 0x04000A71 RID: 2673
	[SerializeField]
	[HideInInspector]
	private UIPanel panel;
}
