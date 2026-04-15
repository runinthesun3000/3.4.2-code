using System;
using UnityEngine;

// Token: 0x02000158 RID: 344
public class FastGamepad
{
	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600069F RID: 1695 RVA: 0x00007479 File Offset: 0x00005679
	public static FastGamepad Instance
	{
		get
		{
			if (FastGamepad._instance == null)
			{
				FastGamepad._instance = new FastGamepad();
			}
			return FastGamepad._instance;
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x00031CE4 File Offset: 0x0002FEE4
	public static bool ActivateButtonPressed()
	{
		if (FastGamepad.Instance != null)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x00031D28 File Offset: 0x0002FF28
	public static bool ActivateButtonDown()
	{
		if (FastGamepad.Instance != null)
		{
			EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
			return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		}
		return false;
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x00031D6C File Offset: 0x0002FF6C
	public bool ShiftUpPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) > 0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		default:
			return false;
		}
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x00031E00 File Offset: 0x00030000
	public bool ShiftDownPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) || (EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 2) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 1) == 0f && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y, 0) < -0.001f);
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		default:
			return false;
		}
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x00031E94 File Offset: 0x00030094
	public bool LaunchPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonPressed(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_A);
		default:
			return false;
		}
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x00031ED4 File Offset: 0x000300D4
	public bool DriftPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		default:
			return false;
		}
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00031F14 File Offset: 0x00030114
	public bool DriftReleased()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
		default:
			return false;
		}
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x00031F54 File Offset: 0x00030154
	public bool NitrousPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
		default:
			return false;
		}
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x00031F94 File Offset: 0x00030194
	public bool DoubleNitrousPressed()
	{
		switch (EBGamepad.Instance.GamepadType)
		{
		case EBGamepad.GAMEPAD_TYPE.GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD:
		case EBGamepad.GAMEPAD_TYPE.KEYBOARD:
			return EBGamepad.Instance.ButtonReleased(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_B);
		default:
			return false;
		}
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00031FD4 File Offset: 0x000301D4
	public float GetCarRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER);
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return 0f;
		}
		return Mathf.Clamp(-EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_SHOULDER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_SHOULDER) + -EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_TRIGGER) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.RIGHT_TRIGGER), -1f, 1f);
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x00032060 File Offset: 0x00030260
	public Vector2 GetCameraRotation()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		if (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD)
		{
			return new Vector2(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y));
		}
		if (gamepadType != EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD)
		{
			return Vector2.zero;
		}
		float num = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_X) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_X), -1f, 1f);
		float num2 = Mathf.Clamp(EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.LEFT_THUMBSTICK_Y) + EBGamepad.Instance.ButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.DPAD_Y), -1f, 1f);
		return new Vector2(num, num2);
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x00032104 File Offset: 0x00030304
	public bool ZoomInPressed()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_X);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0003213C File Offset: 0x0003033C
	public bool ZoomOutPressed()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.ButtonDown(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_Y);
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x00032174 File Offset: 0x00030374
	public bool Paused()
	{
		EBGamepad.GAMEPAD_TYPE gamepadType = EBGamepad.Instance.GamepadType;
		return (gamepadType == EBGamepad.GAMEPAD_TYPE.GAMEPAD || gamepadType == EBGamepad.GAMEPAD_TYPE.EXTENDED_GAMEPAD) && EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 1) != EBGamepad.Instance.GetGamepadButtonValue(EBGamepad.EB_GAMEPAD_BUTTON.BUTTON_PAUSE, 0);
	}

	// Token: 0x04000709 RID: 1801
	private static FastGamepad _instance;
}
