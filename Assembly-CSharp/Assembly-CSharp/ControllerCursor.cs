using System;
using EB;
using UnityEngine;

// Token: 0x02000284 RID: 644
public class ControllerCursor : MonoBehaviour
{
	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06001027 RID: 4135 RVA: 0x0000C311 File Offset: 0x0000A511
	// (set) Token: 0x06001028 RID: 4136 RVA: 0x0000C318 File Offset: 0x0000A518
	public static ControllerCursor Instance { get; private set; }

	// Token: 0x06001029 RID: 4137 RVA: 0x0000C320 File Offset: 0x0000A520
	private void Awake()
	{
		ControllerCursor.Instance = this;
		UICamera.onCustomInput = new UICamera.OnCustomInput(this.CustomInput);
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x00067F20 File Offset: 0x00066120
	private void Start()
	{
		this._cursorPos = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
		this._pointer = base.GetComponentInChildren<UITexture>();
		if (this._uiCamera == null)
		{
			this._uiCamera = NGUITools.FindCameraForLayer(base.gameObject.layer);
		}
		this._bEnable = true;
		this._Enable(false, true);
		EBGamepad.Instance.OnControllerConnectionChanged += this.HandleOnControllerConnectionChanged;
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x0000C339 File Offset: 0x0000A539
	private void HandleOnControllerConnectionChanged()
	{
		global::EB.Debug.LogWarning("Got connection change!", new object[0]);
		if (EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.NONE || EBGamepad.Instance.GamepadType == EBGamepad.GAMEPAD_TYPE.KEYBOARD)
		{
			this._Enable(false, true);
		}
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x00067FA8 File Offset: 0x000661A8
	private void CustomInput()
	{
		if (!this._bEnable || !EBGamepad.Instance)
		{
			return;
		}
		if (!this._bPosLock)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			if (gamepadType != EBGamepad.GAMEPAD_TYPE.GAMEPAD)
			{
				if (gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
				{
					if (this._useLeftStick)
					{
						Vector2 vector = EBGamepad.Instance.LeftStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta = vector;
					}
					if (this._useRightStick)
					{
						Vector2 vector = EBGamepad.Instance.RightStick();
						vector.x *= vector.x * vector.x;
						vector.y *= vector.y * vector.y;
						this._delta += vector;
					}
				}
			}
			else
			{
				this._delta = EBGamepad.Instance.DPad();
			}
		}
		this._cursorPos += this._delta * this._pointerSpeed * (float)Screen.height / 640f;
		this._cursorPos.x = Mathf.Clamp(this._cursorPos.x, 0f, (float)Screen.width);
		this._cursorPos.y = Mathf.Clamp(this._cursorPos.y, 0f, (float)Screen.height);
		RaycastHit raycastHit = default(RaycastHit);
		if (!(UICamera.selectedObject != null) || !(UICamera.selectedObject.GetComponent<UIInput>() != null))
		{
			if (UICamera.Raycast(this._cursorPos, out raycastHit))
			{
				GameObject gameObject = raycastHit.collider.gameObject;
				bool flag = gameObject.GetComponent<UIDragPanelContents>();
				this._scrolly = flag;
				if (gameObject.GetComponent<UIInput>() == null)
				{
					if (EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
					{
						UICamera.Notify(gameObject, "OnPress", true);
						UICamera.Notify(gameObject, "OnClick", null);
					}
					else if (flag)
					{
						UICamera.currentTouch = UICamera.GetTouch(1);
						UICamera.currentTouch.pos = this._cursorPos;
						UICamera.hoveredObject = ((!UICamera.Raycast(UICamera.currentTouch.pos, out UICamera.lastHit)) ? null : UICamera.lastHit.collider.gameObject);
						UICamera.currentTouch.current = gameObject;
						if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							this._cursorDownAt = this._cursorPos;
							UICamera.Notify(gameObject, "OnPress", true);
						}
						if (EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y))
						{
							UICamera.Notify(gameObject, "OnDrag", this._delta * 10f);
						}
					}
				}
				else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
				{
					UICamera.selectedObject = gameObject;
				}
			}
			else
			{
				UICamera.selectedObject = null;
			}
		}
		else if (EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A))
		{
			UICamera.selectedObject = null;
		}
		if (this._pointer != null)
		{
			Vector3 zero = Vector3.zero;
			if (this._uiCamera != null)
			{
				zero.x = Mathf.Clamp01(this._cursorPos.x / (float)Screen.width);
				zero.y = Mathf.Clamp01(this._cursorPos.y / (float)Screen.height);
				base.transform.position = this._uiCamera.ViewportToWorldPoint(zero);
				Vector3 vector2 = new Vector3(0f, 0f, this._zBias);
				base.transform.localPosition += vector2;
			}
		}
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x0000C372 File Offset: 0x0000A572
	public static void LockToPos(Vector2 worldPos)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._LockToPos(worldPos);
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x0000C393 File Offset: 0x0000A593
	public static void UnlockPos()
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._UnlockPos();
		}
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x000683B4 File Offset: 0x000665B4
	private void _LockToPos(Vector3 worldPos)
	{
		Vector3 vector = this._uiCamera.WorldToScreenPoint(worldPos);
		this._cursorPos.x = vector.x;
		this._cursorPos.y = vector.y;
		this._bPosLock = true;
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x0000C3AE File Offset: 0x0000A5AE
	private void _UnlockPos()
	{
		this._bPosLock = false;
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x000683FC File Offset: 0x000665FC
	private void _Enable(bool enable, bool hide)
	{
		if ((!enable || (EBGamepad.Instance && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE && EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.KEYBOARD)) && this._bEnable != enable)
		{
			if (hide || !enable)
			{
				this._Hide(true);
			}
			else
			{
				this._Hide(false);
			}
			this._bEnable = enable;
		}
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x0000C3B7 File Offset: 0x0000A5B7
	private void _Hide(bool hide)
	{
		if (this._pointer != null)
		{
			this._pointer.enabled = !hide;
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x0000C3D9 File Offset: 0x0000A5D9
	public static void Enable(bool enable, bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Enable(enable, hide);
		}
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x0000C3F6 File Offset: 0x0000A5F6
	public static void Hide(bool hide)
	{
		if (ControllerCursor.Instance)
		{
			ControllerCursor.Instance._Hide(hide);
		}
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06001035 RID: 4149 RVA: 0x0000C412 File Offset: 0x0000A612
	public static Vector2 CursorPosition
	{
		get
		{
			if (ControllerCursor.Instance)
			{
				return ControllerCursor.Instance._cursorPos;
			}
			return new Vector2(float.MaxValue, float.MaxValue);
		}
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x0000C43D File Offset: 0x0000A63D
	private void OnDestroy()
	{
		if (EBGamepad.Instance)
		{
			EBGamepad.Instance.OnControllerConnectionChanged -= this.HandleOnControllerConnectionChanged;
		}
	}

	// Token: 0x04001126 RID: 4390
	public Camera _uiCamera;

	// Token: 0x04001127 RID: 4391
	public float _zBias;

	// Token: 0x04001128 RID: 4392
	public bool _useLeftStick = true;

	// Token: 0x04001129 RID: 4393
	public bool _useRightStick = true;

	// Token: 0x0400112A RID: 4394
	public float _pointerSpeed = 10f;

	// Token: 0x0400112B RID: 4395
	private Vector2 _cursorPos;

	// Token: 0x0400112C RID: 4396
	private Vector2 _cursorDownAt;

	// Token: 0x0400112D RID: 4397
	private Vector2 _delta;

	// Token: 0x0400112E RID: 4398
	private Texture2D _cursorTex;

	// Token: 0x0400112F RID: 4399
	private UITexture _pointer;

	// Token: 0x04001130 RID: 4400
	private bool _bEnable;

	// Token: 0x04001131 RID: 4401
	private bool _bPosLock;

	// Token: 0x04001132 RID: 4402
	private bool _scrolly;
}
