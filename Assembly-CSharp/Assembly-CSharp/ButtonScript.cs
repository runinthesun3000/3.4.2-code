using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020003A5 RID: 933
public class ButtonScript : MonoBehaviour
{
	// Token: 0x1400000E RID: 14
	// (add) Token: 0x060018D0 RID: 6352 RVA: 0x000108FE File Offset: 0x0000EAFE
	// (remove) Token: 0x060018D1 RID: 6353 RVA: 0x0001091F File Offset: 0x0000EB1F
	public event ButtonScript.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x000A7E48 File Offset: 0x000A6048
	private void Awake()
	{
		this._isEnabled = true;
		this.background = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (this.background != null && this.background.GetComponent<UISlicedSprite>())
		{
			this.enabledColor = this.background.GetComponent<UISlicedSprite>().color;
		}
		this.outline = Util.GetObjectExactMatch(base.gameObject, "Outline");
		if (this.outline != null)
		{
			this.originalOutlinePosition = this.outline.transform.localPosition;
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Label");
		if (objectExactMatch != null)
		{
			this.label = objectExactMatch.GetComponent<UILabel>();
			this.originalLabelPosition = this.label.transform.localPosition;
			this.originalLabelScale = this.label.transform.localScale;
			this.SetText(this.label.text);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Glow");
		if (objectExactMatch2 != null)
		{
			this.glow = objectExactMatch2.GetComponent<UISlicedSprite>();
		}
		if (this.glow != null)
		{
			this.glow.alpha = 0f;
		}
		this.icon = Util.GetObjectExactMatch(base.gameObject, "Icon");
		if (!string.IsNullOrEmpty(this.FXPrefab))
		{
			this.glare = (GameObject)global::UnityEngine.Object.Instantiate(Resources.Load("NewUI/" + this.FXPrefab, typeof(GameObject)));
			this.glare.transform.parent = base.gameObject.transform;
			this.glare.transform.localPosition = new Vector3(0f, 0f, this.background.transform.localPosition.z - 2f);
			this.glare.transform.localRotation = Quaternion.identity;
			this.glare.transform.localScale = new Vector3(1f, 1f, 1f);
		}
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x000A8084 File Offset: 0x000A6284
	public void SetEnabled(bool isEnabled)
	{
		this._isEnabled = isEnabled;
		Color color = ((!isEnabled) ? this.disabledColor : this.enabledColor);
		if (this.background != null)
		{
			this.background.GetComponent<UISlicedSprite>().color = color;
			this.background.GetComponent<UISprite>().alpha = 1f;
		}
		if (this.glow != null)
		{
			this.glow.color = color;
			this.glow.alpha = 0f;
		}
		if (this.label != null)
		{
			this.label.color = ((!isEnabled) ? this.disabledLabelColor : this.enabledLabelColor);
		}
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x0001092D File Offset: 0x0000EB2D
	public void SetText(string s)
	{
		if (this.label != null)
		{
			UIUtils.AssignTextAndResize(this.label, s, this.originalLabelScale);
		}
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x00010952 File Offset: 0x0000EB52
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.glare);
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x000A8148 File Offset: 0x000A6348
	private void Start()
	{
		if (this.background != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.background);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(this.background);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else if (this.icon != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.icon);
			uieventListener3.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener3.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener4 = UIEventListener.Get(this.icon);
			uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to ButtonScript " + base.name, new object[] { this });
		}
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x000A8250 File Offset: 0x000A6450
	private void ButtonPress(GameObject go, bool isPressed)
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		if (isPressed)
		{
			num = this.xFlipOnClick;
			num2 = this.yFlipOnClick;
			num3 = -1f;
			num4 = 1f;
			this.glowActive = true;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component = this.background.GetComponent<UISlicedSprite>();
				if (component)
				{
					this.cachedUnClickColor = component.color;
					this.background.GetComponent<UISlicedSprite>().color = this.clickColor;
				}
			}
		}
		else
		{
			this.glowActive = false;
			if (this.background != null && this._isEnabled && this.enableColorSwapOnClick)
			{
				UISlicedSprite component2 = this.background.GetComponent<UISlicedSprite>();
				if (component2)
				{
					component2.color = this.cachedUnClickColor;
				}
			}
		}
		Quaternion quaternion = Quaternion.Euler(new Vector3(num, num2, 0f));
		if (this.background != null)
		{
			this.background.transform.localRotation = quaternion;
		}
		if (this.label != null)
		{
			this.label.gameObject.transform.localPosition = this.originalLabelPosition + new Vector3(num3, num4, 0f);
		}
		if (this.outline != null)
		{
			this.outline.gameObject.transform.localPosition = this.originalOutlinePosition + new Vector3(num3, num4, 0f);
		}
		if (this.icon != null)
		{
			this.icon.gameObject.transform.localPosition = this.originalIconPosition + new Vector3(num3, num4, 0f);
		}
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x000A8448 File Offset: 0x000A6648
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
			ButtonScript.buttonEventHandler buttonEventHandler = (ButtonScript.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x000A8528 File Offset: 0x000A6728
	private void Update()
	{
		if (this.glowActive)
		{
			this.glowAlpha += global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		else
		{
			this.glowAlpha -= global::UnityEngine.Time.deltaTime * this.glowSpeed;
		}
		this.glowAlpha = Mathf.Clamp(this.glowAlpha, 0f, 1f);
		if (this.glow != null)
		{
			this.glow.alpha = this.glowAlpha;
		}
	}

	// Token: 0x04001B08 RID: 6920
	private GameObject background;

	// Token: 0x04001B09 RID: 6921
	private GameObject outline;

	// Token: 0x04001B0A RID: 6922
	private UILabel label;

	// Token: 0x04001B0B RID: 6923
	private UISlicedSprite glow;

	// Token: 0x04001B0C RID: 6924
	private GameObject icon;

	// Token: 0x04001B0D RID: 6925
	public string FXPrefab;

	// Token: 0x04001B0E RID: 6926
	private Color enabledColor = new Color(0f, 0.996078432f, 0.854901969f);

	// Token: 0x04001B0F RID: 6927
	private Color disabledColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x04001B10 RID: 6928
	private Color enabledLabelColor = new Color(1f, 1f, 1f);

	// Token: 0x04001B11 RID: 6929
	private Color disabledLabelColor = new Color(0.784313738f, 0.784313738f, 0.784313738f);

	// Token: 0x04001B12 RID: 6930
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x04001B13 RID: 6931
	private Vector3 originalLabelPosition;

	// Token: 0x04001B14 RID: 6932
	private Vector3 originalLabelScale;

	// Token: 0x04001B15 RID: 6933
	private Vector3 originalOutlinePosition;

	// Token: 0x04001B16 RID: 6934
	private Vector3 originalIconPosition;

	// Token: 0x04001B17 RID: 6935
	private GameObject glare;

	// Token: 0x04001B18 RID: 6936
	private float glowAlpha;

	// Token: 0x04001B19 RID: 6937
	private float glowSpeed = 4f;

	// Token: 0x04001B1A RID: 6938
	private bool glowActive;

	// Token: 0x04001B1B RID: 6939
	private bool assigned;

	// Token: 0x04001B1C RID: 6940
	public float xFlipOnClick = 180f;

	// Token: 0x04001B1D RID: 6941
	public float yFlipOnClick = 180f;

	// Token: 0x04001B1E RID: 6942
	public Color clickColor = new Color(1f, 1f, 1f);

	// Token: 0x04001B1F RID: 6943
	private Color cachedUnClickColor;

	// Token: 0x04001B20 RID: 6944
	public bool enableColorSwapOnClick;

	// Token: 0x04001B21 RID: 6945
	private bool _isEnabled;

	// Token: 0x020003A6 RID: 934
	// (Invoke) Token: 0x060018DB RID: 6363
	public delegate void buttonEventHandler(GameObject go);
}
