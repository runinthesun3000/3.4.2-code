using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020003CD RID: 973
public class UIButtonTextureOnClick : MonoBehaviour
{
	// Token: 0x14000017 RID: 23
	// (add) Token: 0x060019D6 RID: 6614 RVA: 0x00011554 File Offset: 0x0000F754
	// (remove) Token: 0x060019D7 RID: 6615 RVA: 0x0001157F File Offset: 0x0000F77F
	public event UIButtonTextureOnClick.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				global::UnityEngine.Debug.Log("Adding a button event handler");
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x060019D8 RID: 6616 RVA: 0x000AC280 File Offset: 0x000AA480
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (objectExactMatch != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(objectExactMatch);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(objectExactMatch);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, false);
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to TextureOnClick " + base.name, new object[] { this });
		}
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x0001158D File Offset: 0x0000F78D
	private void ButtonPress(GameObject go, bool isPressed)
	{
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, isPressed);
		}
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x000AC33C File Offset: 0x000AA53C
	private void ButtonClick(GameObject go)
	{
		AudioEmitter component = base.GetComponent<AudioEmitter>();
		if (component != null)
		{
			component.Play();
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonClick)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			UIButtonTextureOnClick.buttonEventHandler buttonEventHandler = (UIButtonTextureOnClick.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x04001C47 RID: 7239
	public GameObject TextureOnClick;

	// Token: 0x04001C48 RID: 7240
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x020003CE RID: 974
	// (Invoke) Token: 0x060019DC RID: 6620
	public delegate void buttonEventHandler(GameObject go);
}
