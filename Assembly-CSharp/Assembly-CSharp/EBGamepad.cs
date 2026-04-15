using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class EBGamepad : MonoBehaviour
{
	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000678 RID: 1656 RVA: 0x000073D4 File Offset: 0x000055D4
	// (remove) Token: 0x06000679 RID: 1657 RVA: 0x000073ED File Offset: 0x000055ED
	public event EBGamepad.ControllerConnectionHandler OnControllerConnectionChanged;

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x0600067A RID: 1658 RVA: 0x00007406 File Offset: 0x00005606
	// (set) Token: 0x0600067B RID: 1659 RVA: 0x0000740D File Offset: 0x0000560D
	public static EBGamepad Instance { get; private set; }

	// Token: 0x0600067C RID: 1660 RVA: 0x000308D0 File Offset: 0x0002EAD0
	protected virtual void Awake()
	{
		EBGamepad.Instance = this;
		for (int i = 0; i < 3; i++)
		{
			this.mEBGamepadData.Add(default(EBGamepad.EBGamepadSnapShotData));
		}
		this.SetupGamepad();
		if (this.mGamepadType != EBGamepad.GAMEPAD_TYPE.NONE)
		{
			Screen.sleepTimeout = -1;
		}
	}

	// Token: 0x0600067D RID: 1661 RVA: 0x00030920 File Offset: 0x0002EB20
	private void Update()
	{
		if (this.GamepadNumberChanged())
		{
			this._gamepadCount = this.DetermineGamepad();
			if (this.OnControllerConnectionChanged != null)
			{
				this.OnControllerConnectionChanged();
			}
		}
		this.mCurrentSnapshotIndex = (this.mCurrentSnapshotIndex + 1) % 3;
		this._knownPadMappings[this._readPadIdx]._readPadFn();
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x00030988 File Offset: 0x0002EB88
	private void OnGUI()
	{
		if (!this.ShowDebugInfo)
		{
			return;
		}
		string text = string.Empty;
		GUI.Box(new Rect(100f, 80f, 300f, 600f), "Gamepad Controls");
		text = text + "buttonA: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		text = text + "\nbuttonB: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		text = text + "\nbuttonX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		text = text + "\nbuttonY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		text = text + "\ndpadX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X);
		text = text + "\ndpadY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y);
		text = text + "\nleftShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER);
		text = text + "\nrightShoulder: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		text = text + "\npaused: " + this.mEBGamepadData[this.mCurrentSnapshotIndex].pause;
		text = text + "\ntype: " + this.mGamepadType;
		text += "\n---------------extended gamepad----------------";
		text = text + "\nleftThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X);
		text = text + "\nleftThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y);
		text = text + "\nrightThumbstickX: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X);
		text = text + "\nrightThumbstickY: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y);
		text = text + "\nleftTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER);
		text = text + "\nrightTrigger: " + this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER);
		GUI.color = Color.green;
		GUI.Label(new Rect(100f, 100f, 2000f, 600f), text);
		GUI.color = Color.white;
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x0600067F RID: 1663 RVA: 0x00007415 File Offset: 0x00005615
	public EBGamepad.GAMEPAD_TYPE GamepadType
	{
		get
		{
			return this.mGamepadType;
		}
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0000741D File Offset: 0x0000561D
	public void ToggleKeyboardGamepadType(bool enable)
	{
		this.mGamepadType = ((!enable) ? EBGamepad.GAMEPAD_TYPE.NONE : EBGamepad.GAMEPAD_TYPE.KEYBOARD);
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x00030BA0 File Offset: 0x0002EDA0
	public bool ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonDown(button);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKey(keyCode);
			}
			return Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow);
		default:
			return false;
		}
	}

	// Token: 0x06000682 RID: 1666 RVA: 0x00030C48 File Offset: 0x0002EE48
	public bool ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 1) != 0f && this.GetGamepadButtonValue(button, 0) == 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyUp(KeyCode.LeftArrow) || Input.GetKeyUp(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyUp(keyCode);
			}
			global::UnityEngine.Debug.LogError("RETURNING " + (Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow)));
			return Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.DownArrow);
		default:
			return false;
		}
	}

	// Token: 0x06000683 RID: 1667 RVA: 0x00030D3C File Offset: 0x0002EF3C
	public bool ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 2) == 0f && this.GetGamepadButtonValue(button, 1) == 0f && Mathf.Abs(this.GetGamepadButtonValue(button, 0)) != 0f;
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				KeyCode keyCode = this.GamepadKeyboardMap[button];
				KeyCode keyCode2 = keyCode;
				return keyCode2 != KeyCode.None && Input.GetKeyDown(keyCode);
			}
			return Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow);
		default:
			return false;
		}
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x00030E1C File Offset: 0x0002F01C
	public float ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		switch (this.mGamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return this.GetGamepadButtonValue(button, 0);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			if (button == EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X)
			{
				return ((!Input.GetKey(KeyCode.LeftArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.RightArrow)) ? 0f : 1f);
			}
			if (button != EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y)
			{
				return (!this.ButtonDown(button)) ? 0f : 1f;
			}
			return ((!Input.GetKey(KeyCode.DownArrow)) ? 0f : (-1f)) + ((!Input.GetKey(KeyCode.UpArrow)) ? 0f : 1f);
		default:
			return 0f;
		}
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x00030F04 File Offset: 0x0002F104
	public Vector2 LeftStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y));
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x00030F40 File Offset: 0x0002F140
	public Vector2 RightStick()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y));
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x00030F7C File Offset: 0x0002F17C
	public Vector2 DPad()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = this.GamepadType;
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.GAMEPAD && gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		return new Vector2(this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), this.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x00030FBC File Offset: 0x0002F1BC
	public float GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON button, int framePast = 0)
	{
		int num = (3 + this.mCurrentSnapshotIndex - framePast) % 3;
		switch (button)
		{
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X:
			return this.mEBGamepadData[num].dpadX;
		case EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y:
			return this.mEBGamepadData[num].dpadY;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A:
			return this.mEBGamepadData[num].buttonA;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B:
			return this.mEBGamepadData[num].buttonB;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X:
			return this.mEBGamepadData[num].buttonX;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y:
			return this.mEBGamepadData[num].buttonY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER:
			return this.mEBGamepadData[num].leftShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER:
			return this.mEBGamepadData[num].rightShoulder;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X:
			return this.mEBGamepadData[num].leftThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].leftThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X:
			return this.mEBGamepadData[num].rightThumbstickX;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y:
			return this.mEBGamepadData[num].rightThumbstickY;
		case EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER:
			return this.mEBGamepadData[num].leftTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER:
			return this.mEBGamepadData[num].rightTrigger;
		case EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE:
			return this.mEBGamepadData[num].pause;
		default:
			return 0f;
		}
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x00007432 File Offset: 0x00005632
	public bool GetGamepadButtonDown(EBGamepad.EB_GAMEPAD_BUTTON button)
	{
		return Mathf.Abs(this.GetGamepadButtonValue(button, 0)) > 0f;
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x00002A75 File Offset: 0x00000C75
	private void ReadNullPad()
	{
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0003116C File Offset: 0x0002F36C
	private void ReadAndroid()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = Input.GetAxis("5th axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("6th axis");
		ebgamepadSnapShotData.leftTrigger = Input.GetAxis("7th axis");
		ebgamepadSnapShotData.rightTrigger = Input.GetAxis("8th axis");
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x000312FC File Offset: 0x0002F4FC
	private void Read360()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 18")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 19")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 16")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 17")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
			ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 8")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("5th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		}
		else if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 2")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 3")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
			ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 1")) ? 0f : 1f);
			ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
			ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
			ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("4th axis");
			ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("5th axis");
			ebgamepadSnapShotData.dpadX = Input.GetAxis("6th axis");
			ebgamepadSnapShotData.dpadY = Input.GetAxis("7th axis");
			ebgamepadSnapShotData.leftTrigger = Input.GetAxis("9th axis");
			ebgamepadSnapShotData.rightTrigger = Input.GetAxis("10th axis");
			ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 4")) ? 0f : 1f);
			ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 5")) ? 0f : 1f);
			ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 7")) ? 0f : 1f);
		}
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x000316C8 File Offset: 0x0002F8C8
	private void ReadiOSExtendedGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.leftThumbstickX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.leftThumbstickY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.rightThumbstickX = Input.GetAxis("3rd axis");
		ebgamepadSnapShotData.rightThumbstickY = -Input.GetAxis("4th axis");
		ebgamepadSnapShotData.dpadX = ((!Input.GetButton("joystick button 7")) ? ((!Input.GetButton("joystick button 5")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.dpadY = ((!Input.GetButton("joystick button 6")) ? ((!Input.GetButton("joystick button 4")) ? 0f : 1f) : (-1f));
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x00031900 File Offset: 0x0002FB00
	private void ReadiOSBasicGamepad()
	{
		EBGamepad.EBGamepadSnapShotData ebgamepadSnapShotData = default(EBGamepad.EBGamepadSnapShotData);
		ebgamepadSnapShotData.buttonX = ((!Input.GetButton("joystick button 15")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonY = ((!Input.GetButton("joystick button 12")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonA = ((!Input.GetButton("joystick button 14")) ? 0f : 1f);
		ebgamepadSnapShotData.buttonB = ((!Input.GetButton("joystick button 13")) ? 0f : 1f);
		ebgamepadSnapShotData.dpadX = Input.GetAxis("X axis");
		ebgamepadSnapShotData.dpadY = -Input.GetAxis("Y axis");
		ebgamepadSnapShotData.leftTrigger = ((!Input.GetButton("joystick button 10")) ? 0f : 1f);
		ebgamepadSnapShotData.rightTrigger = ((!Input.GetButton("joystick button 11")) ? 0f : 1f);
		ebgamepadSnapShotData.leftShoulder = ((!Input.GetButton("joystick button 8")) ? 0f : 1f);
		ebgamepadSnapShotData.rightShoulder = ((!Input.GetButton("joystick button 9")) ? 0f : 1f);
		ebgamepadSnapShotData.pause = ((!Input.GetButton("joystick button 0")) ? 0f : 1f);
		this.mEBGamepadData[this.mCurrentSnapshotIndex] = ebgamepadSnapShotData;
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x00031A98 File Offset: 0x0002FC98
	private int KnownPad(string padName)
	{
		return this._knownPadMappings.FindIndex((EBGamepad.PadMapping p) => padName.Contains(p._identification));
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x00031ACC File Offset: 0x0002FCCC
	private void SetupGamepad()
	{
		this._readPadIdx = 0;
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "null",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadNullPad)
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "NVIDIA Corporation NVIDIA Controller v01",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "360",
			_readPadFn = new EBGamepad.ReadControllerFn(this.Read360),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "extended",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSExtendedGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "basic",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadiOSBasicGamepad),
			_eType = EBGamepad.GAMEPAD_TYPE.GAMEPAD
		});
		this._knownPadMappings.Add(new EBGamepad.PadMapping
		{
			_identification = "Broadcom Bluetooth HID",
			_readPadFn = new EBGamepad.ReadControllerFn(this.ReadAndroid),
			_eType = EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD
		});
		this._gamepadCount = this.DetermineGamepad();
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x00031C48 File Offset: 0x0002FE48
	private bool GamepadNumberChanged()
	{
		string[] joystickNames = Input.GetJoystickNames();
		return joystickNames.Length != this._gamepadCount;
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x00031C6C File Offset: 0x0002FE6C
	private int DetermineGamepad()
	{
		this.mGamepadType = EBGamepad.GAMEPAD_TYPE.NONE;
		string[] joystickNames = Input.GetJoystickNames();
		if (joystickNames.Length > 0)
		{
			int num = this.KnownPad(joystickNames[0]);
			if (num != -1)
			{
				this._readPadIdx = num;
				global::EB.Debug.Log(string.Format("Known pad is {0}  ", num), new object[0]);
				this.mGamepadType = this._knownPadMappings[this._readPadIdx]._eType;
			}
		}
		return joystickNames.Length;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x00007448 File Offset: 0x00005648
	public static EBGamepad.GAMEPAD_TYPE TheGamepadType()
	{
		if (EBGamepad.Instance)
		{
			return EBGamepad.Instance.GamepadType;
		}
		return EBGamepad.GAMEPAD_TYPE.NONE;
	}

	// Token: 0x040006D3 RID: 1747
	private const float XBOX_CONTROLLER_DEAD_ZONE = 0.2f;

	// Token: 0x040006D4 RID: 1748
	private const int SNAPSHOT_BUFFER_SIZE = 3;

	// Token: 0x040006D5 RID: 1749
	public readonly Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode> GamepadKeyboardMap = new Dictionary<EBGamepad.EB_GAMEPAD_BUTTON, KeyCode>
	{
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A,
			KeyCode.S
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B,
			KeyCode.D
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X,
			KeyCode.A
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y,
			KeyCode.W
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER,
			KeyCode.K
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER,
			KeyCode.L
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_X,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_THUMBSTICK_Y,
			KeyCode.None
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER,
			KeyCode.I
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER,
			KeyCode.O
		},
		{
			EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE,
			KeyCode.P
		}
	};

	// Token: 0x040006D6 RID: 1750
	protected List<EBGamepad.EBGamepadSnapShotData> mEBGamepadData = new List<EBGamepad.EBGamepadSnapShotData>(3);

	// Token: 0x040006D7 RID: 1751
	protected int mCurrentSnapshotIndex;

	// Token: 0x040006D8 RID: 1752
	protected EBGamepad.GAMEPAD_TYPE mGamepadType;

	// Token: 0x040006D9 RID: 1753
	public bool SimulateExtendedGamepad;

	// Token: 0x040006DA RID: 1754
	public bool ShowDebugInfo;

	// Token: 0x040006DB RID: 1755
	private int _readPadIdx;

	// Token: 0x040006DC RID: 1756
	private List<EBGamepad.PadMapping> _knownPadMappings = new List<EBGamepad.PadMapping>();

	// Token: 0x040006DD RID: 1757
	private int _gamepadCount;

	// Token: 0x02000151 RID: 337
	public enum GAMEPAD_TYPE
	{
		// Token: 0x040006E1 RID: 1761
		NONE,
		// Token: 0x040006E2 RID: 1762
		GAMEPAD,
		// Token: 0x040006E3 RID: 1763
		EXTENDED_GAMEPAD,
		// Token: 0x040006E4 RID: 1764
		KEYBOARD
	}

	// Token: 0x02000152 RID: 338
	public enum EB_GAMEPAD_BUTTON
	{
		// Token: 0x040006E6 RID: 1766
		DPAD_X,
		// Token: 0x040006E7 RID: 1767
		DPAD_Y,
		// Token: 0x040006E8 RID: 1768
		BUTTON_A,
		// Token: 0x040006E9 RID: 1769
		BUTTON_B,
		// Token: 0x040006EA RID: 1770
		BUTTON_X,
		// Token: 0x040006EB RID: 1771
		BUTTON_Y,
		// Token: 0x040006EC RID: 1772
		LEFT_SHOULDER,
		// Token: 0x040006ED RID: 1773
		RIGHT_SHOULDER,
		// Token: 0x040006EE RID: 1774
		LEFT_THUMBSTICK_X,
		// Token: 0x040006EF RID: 1775
		LEFT_THUMBSTICK_Y,
		// Token: 0x040006F0 RID: 1776
		RIGHT_THUMBSTICK_X,
		// Token: 0x040006F1 RID: 1777
		RIGHT_THUMBSTICK_Y,
		// Token: 0x040006F2 RID: 1778
		LEFT_TRIGGER,
		// Token: 0x040006F3 RID: 1779
		RIGHT_TRIGGER,
		// Token: 0x040006F4 RID: 1780
		BUTTON_PAUSE
	}

	// Token: 0x02000153 RID: 339
	public struct EBGamepadSnapShotData
	{
		// Token: 0x040006F5 RID: 1781
		public float dpadX;

		// Token: 0x040006F6 RID: 1782
		public float dpadY;

		// Token: 0x040006F7 RID: 1783
		public float buttonA;

		// Token: 0x040006F8 RID: 1784
		public float buttonB;

		// Token: 0x040006F9 RID: 1785
		public float buttonX;

		// Token: 0x040006FA RID: 1786
		public float buttonY;

		// Token: 0x040006FB RID: 1787
		public float leftShoulder;

		// Token: 0x040006FC RID: 1788
		public float rightShoulder;

		// Token: 0x040006FD RID: 1789
		public float pause;

		// Token: 0x040006FE RID: 1790
		public float gamepadType;

		// Token: 0x040006FF RID: 1791
		public float leftThumbstickX;

		// Token: 0x04000700 RID: 1792
		public float leftThumbstickY;

		// Token: 0x04000701 RID: 1793
		public float rightThumbstickX;

		// Token: 0x04000702 RID: 1794
		public float rightThumbstickY;

		// Token: 0x04000703 RID: 1795
		public float leftTrigger;

		// Token: 0x04000704 RID: 1796
		public float rightTrigger;
	}

	// Token: 0x02000154 RID: 340
	private struct PadMapping
	{
		// Token: 0x04000705 RID: 1797
		public string _identification;

		// Token: 0x04000706 RID: 1798
		public EBGamepad.ReadControllerFn _readPadFn;

		// Token: 0x04000707 RID: 1799
		public EBGamepad.GAMEPAD_TYPE _eType;
	}

	// Token: 0x02000155 RID: 341
	// (Invoke) Token: 0x06000695 RID: 1685
	public delegate void ControllerConnectionHandler();

	// Token: 0x02000156 RID: 342
	// (Invoke) Token: 0x06000699 RID: 1689
	private delegate void ReadControllerFn();
}
