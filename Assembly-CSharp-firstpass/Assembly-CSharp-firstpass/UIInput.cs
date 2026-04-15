using System;
using UnityEngine;

// Token: 0x020002B6 RID: 694
[AddComponentMenu("NGUI/UI/Input (Basic)")]
public class UIInput : MonoBehaviour
{
	// Token: 0x17000273 RID: 627
	// (get) Token: 0x060011C9 RID: 4553 RVA: 0x000109DA File Offset: 0x0000EBDA
	// (set) Token: 0x060011CA RID: 4554 RVA: 0x000540D8 File Offset: 0x000522D8
	public string text
	{
		get
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			return this.mText;
		}
		set
		{
			if (this.mDoInit)
			{
				this.Init();
			}
			this.mText = value;
			if (this.label != null)
			{
				if (string.IsNullOrEmpty(value))
				{
					value = this.mDefaultText;
				}
				this.label.supportEncoding = false;
				this.label.text = ((!this.selected) ? value : (value + this.caratChar));
				this.label.showLastPasswordChar = this.selected;
				this.label.color = ((!this.selected && !(value != this.mDefaultText)) ? this.mDefaultColor : this.activeColor);
			}
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x060011CB RID: 4555 RVA: 0x000109F3 File Offset: 0x0000EBF3
	// (set) Token: 0x060011CC RID: 4556 RVA: 0x00010A05 File Offset: 0x0000EC05
	public bool selected
	{
		get
		{
			return UICamera.selectedObject == base.gameObject;
		}
		set
		{
			if (!value && UICamera.selectedObject == base.gameObject)
			{
				UICamera.selectedObject = null;
			}
			else if (value)
			{
				UICamera.selectedObject = base.gameObject;
			}
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x060011CD RID: 4557 RVA: 0x00010A3E File Offset: 0x0000EC3E
	// (set) Token: 0x060011CE RID: 4558 RVA: 0x00010A46 File Offset: 0x0000EC46
	public string defaultText
	{
		get
		{
			return this.mDefaultText;
		}
		set
		{
			if (this.label.text == this.mDefaultText)
			{
				this.label.text = value;
			}
			this.mDefaultText = value;
		}
	}

	// Token: 0x060011CF RID: 4559 RVA: 0x000541A0 File Offset: 0x000523A0
	protected void Init()
	{
		if (this.mDoInit)
		{
			this.mDoInit = false;
			if (this.label == null)
			{
				this.label = base.GetComponentInChildren<UILabel>();
			}
			if (this.label != null)
			{
				if (this.useLabelTextAtStart)
				{
					this.mText = this.label.text;
				}
				this.mDefaultText = this.label.text;
				this.mDefaultColor = this.label.color;
				this.label.supportEncoding = false;
				this.mPivot = this.label.pivot;
				this.mPosition = this.label.cachedTransform.localPosition.x;
			}
			else
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00010A76 File Offset: 0x0000EC76
	private void OnEnable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(true);
		}
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x00010A8F File Offset: 0x0000EC8F
	private void OnDisable()
	{
		if (UICamera.IsHighlighted(base.gameObject))
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x00054274 File Offset: 0x00052474
	private void OnSelect(bool isSelected)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.label != null && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (isSelected)
			{
				this.mText = ((!(this.label.text == this.mDefaultText)) ? this.label.text : string.Empty);
				this.label.color = this.activeColor;
				if (this.isPassword)
				{
					this.label.password = true;
				}
				if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
				{
					if (this.isPassword)
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, TouchScreenKeyboardType.Default, false, false, true);
					}
					else
					{
						this.mKeyboard = TouchScreenKeyboard.Open(this.mText, (TouchScreenKeyboardType)this.type, this.autoCorrect);
					}
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				else
				{
					Input.imeCompositionMode = IMECompositionMode.On;
					Transform cachedTransform = this.label.cachedTransform;
					Vector3 vector = this.label.pivotOffset;
					vector.y += this.label.relativeSize.y;
					vector = cachedTransform.TransformPoint(vector);
					Input.compositionCursorPos = UICamera.currentCamera.WorldToScreenPoint(vector);
				}
				this.UpdateLabel();
			}
			else
			{
				if (this.mKeyboard != null)
				{
					this.mKeyboard.active = false;
					if (this.onKeyboardDisplay != null)
					{
						this.onKeyboardDisplay(isSelected);
					}
				}
				if (string.IsNullOrEmpty(this.mText))
				{
					this.label.text = this.mDefaultText;
					this.label.color = this.mDefaultColor;
					if (this.isPassword)
					{
						this.label.password = false;
					}
				}
				else
				{
					this.label.text = this.mText;
				}
				this.label.showLastPasswordChar = false;
				Input.imeCompositionMode = IMECompositionMode.Off;
				this.RestoreLabel();
			}
		}
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x000544A8 File Offset: 0x000526A8
	private void Update()
	{
		if (this.mKeyboard != null)
		{
			string text = this.mKeyboard.text;
			if (this.mText != text)
			{
				this.mText = string.Empty;
				foreach (char c in text)
				{
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
					}
				}
				if (this.mText != text)
				{
					this.mKeyboard.text = this.mText;
				}
				if (this.maxChars > 0 && this.mKeyboard.text.Length > this.maxChars)
				{
					this.mKeyboard.text = this.mKeyboard.text.Substring(0, this.maxChars);
				}
				this.UpdateLabel();
			}
			if (this.mKeyboard.done)
			{
				this.mKeyboard = null;
				UIInput.current = this;
				if (this.onSubmit != null)
				{
					this.onSubmit(this.mText);
				}
				if (this.eventReceiver == null)
				{
					this.eventReceiver = base.gameObject;
				}
				this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
				UIInput.current = null;
				this.selected = false;
				if (this.onKeyboardDisplay != null)
				{
					this.onKeyboardDisplay(false);
				}
			}
		}
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x00054648 File Offset: 0x00052848
	private void OnInput(string input)
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.selected && base.enabled && NGUITools.GetActive(base.gameObject))
		{
			if (Application.platform == RuntimePlatform.Android)
			{
				return;
			}
			if (Application.platform == RuntimePlatform.IPhonePlayer)
			{
				return;
			}
			int i = 0;
			int length = input.Length;
			while (i < length)
			{
				char c = input[i];
				if (c == '\b')
				{
					if (this.mText.Length > 0)
					{
						this.mText = this.mText.Substring(0, this.mText.Length - 1);
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				else if (c == '\r' || c == '\n')
				{
					if ((UICamera.current.submitKey0 == KeyCode.Return || UICamera.current.submitKey1 == KeyCode.Return) && (!this.label.multiLine || (!Input.GetKey(KeyCode.LeftControl) && !Input.GetKey(KeyCode.RightControl))))
					{
						UIInput.current = this;
						if (this.onSubmit != null)
						{
							this.onSubmit(this.mText);
						}
						if (this.eventReceiver == null)
						{
							this.eventReceiver = base.gameObject;
						}
						this.eventReceiver.SendMessage(this.functionName, this.mText, SendMessageOptions.DontRequireReceiver);
						UIInput.current = null;
						this.selected = false;
						return;
					}
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						if (c == '\n' || c == '\r')
						{
							if (this.label.multiLine)
							{
								this.mText += "\n";
							}
						}
						else
						{
							this.mText += c;
						}
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				else if (c >= ' ')
				{
					if (this.validator != null)
					{
						c = this.validator(this.mText, c);
					}
					if (c != '\0')
					{
						this.mText += c;
						base.SendMessage("OnInputChanged", this, SendMessageOptions.DontRequireReceiver);
					}
				}
				i++;
			}
			this.UpdateLabel();
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x000548BC File Offset: 0x00052ABC
	private void UpdateLabel()
	{
		if (this.mDoInit)
		{
			this.Init();
		}
		if (this.maxChars > 0 && this.mText.Length > this.maxChars)
		{
			this.mText = this.mText.Substring(0, this.maxChars);
		}
		if (this.label.font != null)
		{
			string text;
			if (this.isPassword && this.selected)
			{
				text = string.Empty;
				int i = 0;
				int length = this.mText.Length;
				while (i < length)
				{
					text += "*";
					i++;
				}
				text = text + Input.compositionString + this.caratChar;
			}
			else
			{
				text = ((!this.selected) ? this.mText : (this.mText + Input.compositionString + this.caratChar));
			}
			this.label.supportEncoding = false;
			if (this.label.multiLine)
			{
				text = this.label.font.WrapText(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, 0, false, UIFontBase.SymbolStyle.None);
			}
			else
			{
				string endOfLineThatFits = this.label.font.GetEndOfLineThatFits(text, (float)this.label.lineWidth / this.label.cachedTransform.localScale.x, false, UIFontBase.SymbolStyle.None);
				if (endOfLineThatFits != text)
				{
					text = endOfLineThatFits;
					Vector3 localPosition = this.label.cachedTransform.localPosition;
					localPosition.x = this.mPosition + (float)this.label.lineWidth;
					this.label.cachedTransform.localPosition = localPosition;
					if (this.mPivot == UIWidget.Pivot.Left)
					{
						this.label.pivot = UIWidget.Pivot.Right;
					}
					else if (this.mPivot == UIWidget.Pivot.TopLeft)
					{
						this.label.pivot = UIWidget.Pivot.TopRight;
					}
					else if (this.mPivot == UIWidget.Pivot.BottomLeft)
					{
						this.label.pivot = UIWidget.Pivot.BottomRight;
					}
				}
				else
				{
					this.RestoreLabel();
				}
			}
			this.label.text = text;
			this.label.showLastPasswordChar = this.selected;
		}
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x00054B10 File Offset: 0x00052D10
	private void RestoreLabel()
	{
		if (this.label != null)
		{
			this.label.pivot = this.mPivot;
			Vector3 localPosition = this.label.cachedTransform.localPosition;
			localPosition.x = this.mPosition;
			this.label.cachedTransform.localPosition = localPosition;
		}
	}

	// Token: 0x04000CB0 RID: 3248
	public static UIInput current;

	// Token: 0x04000CB1 RID: 3249
	public UILabel label;

	// Token: 0x04000CB2 RID: 3250
	public int maxChars;

	// Token: 0x04000CB3 RID: 3251
	public string caratChar = "|";

	// Token: 0x04000CB4 RID: 3252
	public UIInput.Validator validator;

	// Token: 0x04000CB5 RID: 3253
	public UIInput.KeyboardType type;

	// Token: 0x04000CB6 RID: 3254
	public bool isPassword;

	// Token: 0x04000CB7 RID: 3255
	public bool autoCorrect;

	// Token: 0x04000CB8 RID: 3256
	public bool useLabelTextAtStart;

	// Token: 0x04000CB9 RID: 3257
	public Color activeColor = Color.white;

	// Token: 0x04000CBA RID: 3258
	public GameObject eventReceiver;

	// Token: 0x04000CBB RID: 3259
	public string functionName = "OnSubmit";

	// Token: 0x04000CBC RID: 3260
	public UIInput.OnSubmit onSubmit;

	// Token: 0x04000CBD RID: 3261
	public UIInput.OnKeyboardDisplay onKeyboardDisplay;

	// Token: 0x04000CBE RID: 3262
	private string mText = string.Empty;

	// Token: 0x04000CBF RID: 3263
	private string mDefaultText = string.Empty;

	// Token: 0x04000CC0 RID: 3264
	private Color mDefaultColor = Color.white;

	// Token: 0x04000CC1 RID: 3265
	private UIWidget.Pivot mPivot = UIWidget.Pivot.Left;

	// Token: 0x04000CC2 RID: 3266
	private float mPosition;

	// Token: 0x04000CC3 RID: 3267
	private TouchScreenKeyboard mKeyboard;

	// Token: 0x04000CC4 RID: 3268
	private bool mDoInit = true;

	// Token: 0x020002B7 RID: 695
	public enum KeyboardType
	{
		// Token: 0x04000CC6 RID: 3270
		Default,
		// Token: 0x04000CC7 RID: 3271
		ASCIICapable,
		// Token: 0x04000CC8 RID: 3272
		NumbersAndPunctuation,
		// Token: 0x04000CC9 RID: 3273
		URL,
		// Token: 0x04000CCA RID: 3274
		NumberPad,
		// Token: 0x04000CCB RID: 3275
		PhonePad,
		// Token: 0x04000CCC RID: 3276
		NamePhonePad,
		// Token: 0x04000CCD RID: 3277
		EmailAddress
	}

	// Token: 0x020002B8 RID: 696
	// (Invoke) Token: 0x060011D8 RID: 4568
	public delegate char Validator(string currentText, char nextChar);

	// Token: 0x020002B9 RID: 697
	// (Invoke) Token: 0x060011DC RID: 4572
	public delegate void OnSubmit(string inputString);

	// Token: 0x020002BA RID: 698
	// (Invoke) Token: 0x060011E0 RID: 4576
	public delegate void OnKeyboardDisplay(bool shown);
}
