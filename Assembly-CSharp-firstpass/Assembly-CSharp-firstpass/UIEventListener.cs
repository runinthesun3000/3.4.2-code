using System;
using UnityEngine;

// Token: 0x02000285 RID: 645
[AddComponentMenu("NGUI/Internal/Event Listener")]
public class UIEventListener : MonoBehaviour
{
	// Token: 0x06001084 RID: 4228 RVA: 0x0000F97C File Offset: 0x0000DB7C
	private void OnSubmit()
	{
		if (this.onSubmit != null)
		{
			this.onSubmit(base.gameObject);
		}
	}

	// Token: 0x06001085 RID: 4229 RVA: 0x0000F99A File Offset: 0x0000DB9A
	private void OnClick()
	{
		if (this.onClick != null)
		{
			this.onClick(base.gameObject);
		}
	}

	// Token: 0x06001086 RID: 4230 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
	private void OnDoubleClick()
	{
		if (this.onDoubleClick != null)
		{
			this.onDoubleClick(base.gameObject);
		}
	}

	// Token: 0x06001087 RID: 4231 RVA: 0x0000F9D6 File Offset: 0x0000DBD6
	private void OnHover(bool isOver)
	{
		if (this.onHover != null)
		{
			this.onHover(base.gameObject, isOver);
		}
	}

	// Token: 0x06001088 RID: 4232 RVA: 0x0000F9F5 File Offset: 0x0000DBF5
	private void OnPress(bool isPressed)
	{
		if (this.onPress != null)
		{
			this.onPress(base.gameObject, isPressed);
		}
	}

	// Token: 0x06001089 RID: 4233 RVA: 0x0000FA14 File Offset: 0x0000DC14
	private void OnSelect(bool selected)
	{
		if (this.onSelect != null)
		{
			this.onSelect(base.gameObject, selected);
		}
	}

	// Token: 0x0600108A RID: 4234 RVA: 0x0000FA33 File Offset: 0x0000DC33
	private void OnScroll(float delta)
	{
		if (this.onScroll != null)
		{
			this.onScroll(base.gameObject, delta);
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x0000FA52 File Offset: 0x0000DC52
	private void OnDrag(Vector2 delta)
	{
		if (this.onDrag != null)
		{
			this.onDrag(base.gameObject, delta);
		}
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0000FA71 File Offset: 0x0000DC71
	private void OnDrop(GameObject go)
	{
		if (this.onDrop != null)
		{
			this.onDrop(base.gameObject, go);
		}
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0000FA90 File Offset: 0x0000DC90
	private void OnInput(string text)
	{
		if (this.onInput != null)
		{
			this.onInput(base.gameObject, text);
		}
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0000FAAF File Offset: 0x0000DCAF
	private void OnKey(KeyCode key)
	{
		if (this.onKey != null)
		{
			this.onKey(base.gameObject, key);
		}
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x0004D214 File Offset: 0x0004B414
	public static UIEventListener Get(GameObject go)
	{
		UIEventListener uieventListener = go.GetComponent<UIEventListener>();
		if (uieventListener == null)
		{
			uieventListener = go.AddComponent<UIEventListener>();
		}
		return uieventListener;
	}

	// Token: 0x04000B95 RID: 2965
	public object parameter;

	// Token: 0x04000B96 RID: 2966
	public UIEventListener.VoidDelegate onSubmit;

	// Token: 0x04000B97 RID: 2967
	public UIEventListener.VoidDelegate onClick;

	// Token: 0x04000B98 RID: 2968
	public UIEventListener.VoidDelegate onDoubleClick;

	// Token: 0x04000B99 RID: 2969
	public UIEventListener.BoolDelegate onHover;

	// Token: 0x04000B9A RID: 2970
	public UIEventListener.BoolDelegate onPress;

	// Token: 0x04000B9B RID: 2971
	public UIEventListener.BoolDelegate onSelect;

	// Token: 0x04000B9C RID: 2972
	public UIEventListener.FloatDelegate onScroll;

	// Token: 0x04000B9D RID: 2973
	public UIEventListener.VectorDelegate onDrag;

	// Token: 0x04000B9E RID: 2974
	public UIEventListener.ObjectDelegate onDrop;

	// Token: 0x04000B9F RID: 2975
	public UIEventListener.StringDelegate onInput;

	// Token: 0x04000BA0 RID: 2976
	public UIEventListener.KeyCodeDelegate onKey;

	// Token: 0x02000286 RID: 646
	// (Invoke) Token: 0x06001091 RID: 4241
	public delegate void VoidDelegate(GameObject go);

	// Token: 0x02000287 RID: 647
	// (Invoke) Token: 0x06001095 RID: 4245
	public delegate void BoolDelegate(GameObject go, bool state);

	// Token: 0x02000288 RID: 648
	// (Invoke) Token: 0x06001099 RID: 4249
	public delegate void FloatDelegate(GameObject go, float delta);

	// Token: 0x02000289 RID: 649
	// (Invoke) Token: 0x0600109D RID: 4253
	public delegate void VectorDelegate(GameObject go, Vector2 delta);

	// Token: 0x0200028A RID: 650
	// (Invoke) Token: 0x060010A1 RID: 4257
	public delegate void StringDelegate(GameObject go, string text);

	// Token: 0x0200028B RID: 651
	// (Invoke) Token: 0x060010A5 RID: 4261
	public delegate void ObjectDelegate(GameObject go, GameObject draggedObject);

	// Token: 0x0200028C RID: 652
	// (Invoke) Token: 0x060010A9 RID: 4265
	public delegate void KeyCodeDelegate(GameObject go, KeyCode key);
}
