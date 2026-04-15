using System;
using UnityEngine;

// Token: 0x02000259 RID: 601
[AddComponentMenu("NGUI/Interaction/Forward Events")]
public class UIForwardEvents : MonoBehaviour
{
	// Token: 0x06000F48 RID: 3912 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
	private void OnHover(bool isOver)
	{
		if (this.onHover && this.target != null)
		{
			this.target.SendMessage("OnHover", isOver, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x0000EC0D File Offset: 0x0000CE0D
	private void OnPress(bool pressed)
	{
		if (this.onPress && this.target != null)
		{
			this.target.SendMessage("OnPress", pressed, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x0000EC42 File Offset: 0x0000CE42
	private void OnClick()
	{
		if (this.onClick && this.target != null)
		{
			this.target.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x0000EC71 File Offset: 0x0000CE71
	private void OnDoubleClick()
	{
		if (this.onDoubleClick && this.target != null)
		{
			this.target.SendMessage("OnDoubleClick", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
	private void OnSelect(bool selected)
	{
		if (this.onSelect && this.target != null)
		{
			this.target.SendMessage("OnSelect", selected, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x0000ECD5 File Offset: 0x0000CED5
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag && this.target != null)
		{
			this.target.SendMessage("OnDrag", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x0000ED0A File Offset: 0x0000CF0A
	private void OnDrop(GameObject go)
	{
		if (this.onDrop && this.target != null)
		{
			this.target.SendMessage("OnDrop", go, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x0000ED3A File Offset: 0x0000CF3A
	private void OnInput(string text)
	{
		if (this.onInput && this.target != null)
		{
			this.target.SendMessage("OnInput", text, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x0000ED6A File Offset: 0x0000CF6A
	private void OnSubmit()
	{
		if (this.onSubmit && this.target != null)
		{
			this.target.SendMessage("OnSubmit", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x0000ED99 File Offset: 0x0000CF99
	private void OnScroll(float delta)
	{
		if (this.onScroll && this.target != null)
		{
			this.target.SendMessage("OnScroll", delta, SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x04000AA3 RID: 2723
	public GameObject target;

	// Token: 0x04000AA4 RID: 2724
	public bool onHover;

	// Token: 0x04000AA5 RID: 2725
	public bool onPress;

	// Token: 0x04000AA6 RID: 2726
	public bool onClick;

	// Token: 0x04000AA7 RID: 2727
	public bool onDoubleClick;

	// Token: 0x04000AA8 RID: 2728
	public bool onSelect;

	// Token: 0x04000AA9 RID: 2729
	public bool onDrag;

	// Token: 0x04000AAA RID: 2730
	public bool onDrop;

	// Token: 0x04000AAB RID: 2731
	public bool onInput;

	// Token: 0x04000AAC RID: 2732
	public bool onSubmit;

	// Token: 0x04000AAD RID: 2733
	public bool onScroll;
}
