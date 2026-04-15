using System;
using UnityEngine;

// Token: 0x02000242 RID: 578
[AddComponentMenu("NGUI/Interaction/Button Message")]
public class UIButtonMessage : MonoBehaviour
{
	// Token: 0x06000EC4 RID: 3780 RVA: 0x0000E485 File Offset: 0x0000C685
	private void Start()
	{
		this.mStarted = true;
	}

	// Token: 0x06000EC5 RID: 3781 RVA: 0x0000E48E File Offset: 0x0000C68E
	private void OnEnable()
	{
		if (this.mStarted && this.mHighlighted)
		{
			this.OnHover(UICamera.IsHighlighted(base.gameObject));
		}
	}

	// Token: 0x06000EC6 RID: 3782 RVA: 0x0000E4B7 File Offset: 0x0000C6B7
	private void OnHover(bool isOver)
	{
		if (base.enabled)
		{
			if ((isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOver) || (!isOver && this.trigger == UIButtonMessage.Trigger.OnMouseOut))
			{
				this.Send();
			}
			this.mHighlighted = isOver;
		}
	}

	// Token: 0x06000EC7 RID: 3783 RVA: 0x0000E4F5 File Offset: 0x0000C6F5
	private void OnPress(bool isPressed)
	{
		if (base.enabled && ((isPressed && this.trigger == UIButtonMessage.Trigger.OnPress) || (!isPressed && this.trigger == UIButtonMessage.Trigger.OnRelease)))
		{
			this.Send();
		}
	}

	// Token: 0x06000EC8 RID: 3784 RVA: 0x0000E52C File Offset: 0x0000C72C
	private void OnClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000EC9 RID: 3785 RVA: 0x0000E54A File Offset: 0x0000C74A
	private void OnDoubleClick()
	{
		if (base.enabled && this.trigger == UIButtonMessage.Trigger.OnDoubleClick)
		{
			this.Send();
		}
	}

	// Token: 0x06000ECA RID: 3786 RVA: 0x00043C58 File Offset: 0x00041E58
	private void Send()
	{
		if (string.IsNullOrEmpty(this.functionName))
		{
			return;
		}
		if (this.target == null)
		{
			this.target = base.gameObject;
		}
		if (this.includeChildren)
		{
			Transform[] componentsInChildren = this.target.GetComponentsInChildren<Transform>();
			int i = 0;
			int num = componentsInChildren.Length;
			while (i < num)
			{
				Transform transform = componentsInChildren[i];
				transform.gameObject.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
				i++;
			}
		}
		else
		{
			this.target.SendMessage(this.functionName, base.gameObject, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000A01 RID: 2561
	public GameObject target;

	// Token: 0x04000A02 RID: 2562
	public string functionName;

	// Token: 0x04000A03 RID: 2563
	public UIButtonMessage.Trigger trigger;

	// Token: 0x04000A04 RID: 2564
	public bool includeChildren;

	// Token: 0x04000A05 RID: 2565
	private bool mStarted;

	// Token: 0x04000A06 RID: 2566
	private bool mHighlighted;

	// Token: 0x02000243 RID: 579
	public enum Trigger
	{
		// Token: 0x04000A08 RID: 2568
		OnClick,
		// Token: 0x04000A09 RID: 2569
		OnMouseOver,
		// Token: 0x04000A0A RID: 2570
		OnMouseOut,
		// Token: 0x04000A0B RID: 2571
		OnPress,
		// Token: 0x04000A0C RID: 2572
		OnRelease,
		// Token: 0x04000A0D RID: 2573
		OnDoubleClick
	}
}
