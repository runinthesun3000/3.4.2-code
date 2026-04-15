using System;
using UnityEngine;

// Token: 0x0200027F RID: 639
public static class NGUIMath
{
	// Token: 0x0600101E RID: 4126 RVA: 0x0000F57E File Offset: 0x0000D77E
	public static float Lerp(float from, float to, float factor)
	{
		return from * (1f - factor) + to * factor;
	}

	// Token: 0x0600101F RID: 4127 RVA: 0x0000F58D File Offset: 0x0000D78D
	public static int ClampIndex(int val, int max)
	{
		return (val >= 0) ? ((val >= max) ? (max - 1) : val) : 0;
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x0000F5AC File Offset: 0x0000D7AC
	public static int RepeatIndex(int val, int max)
	{
		if (max < 1)
		{
			return 0;
		}
		while (val < 0)
		{
			val += max;
		}
		while (val >= max)
		{
			val -= max;
		}
		return val;
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x0000F5DA File Offset: 0x0000D7DA
	public static float WrapAngle(float angle)
	{
		while (angle > 180f)
		{
			angle -= 360f;
		}
		while (angle < -180f)
		{
			angle += 360f;
		}
		return angle;
	}

	// Token: 0x06001022 RID: 4130 RVA: 0x0000F60F File Offset: 0x0000D80F
	public static float Wrap01(float val)
	{
		return val - (float)Mathf.FloorToInt(val);
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x0004AC30 File Offset: 0x00048E30
	public static int HexToDecimal(char ch)
	{
		switch (ch)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		default:
			switch (ch)
			{
			case 'a':
				break;
			case 'b':
				return 11;
			case 'c':
				return 12;
			case 'd':
				return 13;
			case 'e':
				return 14;
			case 'f':
				return 15;
			default:
				return 15;
			}
			break;
		case 'A':
			break;
		case 'B':
			return 11;
		case 'C':
			return 12;
		case 'D':
			return 13;
		case 'E':
			return 14;
		case 'F':
			return 15;
		}
		return 10;
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x0000F61A File Offset: 0x0000D81A
	public static char DecimalToHexChar(int num)
	{
		if (num > 15)
		{
			return 'F';
		}
		if (num < 10)
		{
			return (char)(48 + num);
		}
		return (char)(65 + num - 10);
	}

	// Token: 0x06001025 RID: 4133 RVA: 0x0000F63D File Offset: 0x0000D83D
	public static string DecimalToHex(int num)
	{
		num &= 16777215;
		return num.ToString("X6");
	}

	// Token: 0x06001026 RID: 4134 RVA: 0x0004ACF4 File Offset: 0x00048EF4
	public static int ColorToInt(Color c)
	{
		int num = 0;
		num |= Mathf.RoundToInt(c.r * 255f) << 24;
		num |= Mathf.RoundToInt(c.g * 255f) << 16;
		num |= Mathf.RoundToInt(c.b * 255f) << 8;
		return num | Mathf.RoundToInt(c.a * 255f);
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x0004AD60 File Offset: 0x00048F60
	public static Color IntToColor(int val)
	{
		float num = 0.003921569f;
		Color black = Color.black;
		black.r = num * (float)((val >> 24) & 255);
		black.g = num * (float)((val >> 16) & 255);
		black.b = num * (float)((val >> 8) & 255);
		black.a = num * (float)(val & 255);
		return black;
	}

	// Token: 0x06001028 RID: 4136 RVA: 0x0004ADC8 File Offset: 0x00048FC8
	public static string IntToBinary(int val, int bits)
	{
		string text = string.Empty;
		int i = bits;
		while (i > 0)
		{
			if (i == 8 || i == 16 || i == 24)
			{
				text += " ";
			}
			text += (((val & (1 << --i)) == 0) ? '0' : '1');
		}
		return text;
	}

	// Token: 0x06001029 RID: 4137 RVA: 0x0000F654 File Offset: 0x0000D854
	public static Color HexToColor(uint val)
	{
		return NGUIMath.IntToColor((int)val);
	}

	// Token: 0x0600102A RID: 4138 RVA: 0x0004AE38 File Offset: 0x00049038
	public static Rect ConvertToTexCoords(Rect rect, int width, int height)
	{
		Rect rect2 = rect;
		if ((float)width != 0f && (float)height != 0f)
		{
			rect2.xMin = rect.xMin / (float)width;
			rect2.xMax = rect.xMax / (float)width;
			rect2.yMin = 1f - rect.yMax / (float)height;
			rect2.yMax = 1f - rect.yMin / (float)height;
		}
		return rect2;
	}

	// Token: 0x0600102B RID: 4139 RVA: 0x0004AEB0 File Offset: 0x000490B0
	public static Rect ConvertToPixels(Rect rect, int width, int height, bool round)
	{
		Rect rect2 = rect;
		if (round)
		{
			rect2.xMin = (float)Mathf.RoundToInt(rect.xMin * (float)width);
			rect2.xMax = (float)Mathf.RoundToInt(rect.xMax * (float)width);
			rect2.yMin = (float)Mathf.RoundToInt((1f - rect.yMax) * (float)height);
			rect2.yMax = (float)Mathf.RoundToInt((1f - rect.yMin) * (float)height);
		}
		else
		{
			rect2.xMin = rect.xMin * (float)width;
			rect2.xMax = rect.xMax * (float)width;
			rect2.yMin = (1f - rect.yMax) * (float)height;
			rect2.yMax = (1f - rect.yMin) * (float)height;
		}
		return rect2;
	}

	// Token: 0x0600102C RID: 4140 RVA: 0x0004AF84 File Offset: 0x00049184
	public static Rect MakePixelPerfect(Rect rect)
	{
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return rect;
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x0004AFE4 File Offset: 0x000491E4
	public static Rect MakePixelPerfect(Rect rect, int width, int height)
	{
		rect = NGUIMath.ConvertToPixels(rect, width, height, true);
		rect.xMin = (float)Mathf.RoundToInt(rect.xMin);
		rect.yMin = (float)Mathf.RoundToInt(rect.yMin);
		rect.xMax = (float)Mathf.RoundToInt(rect.xMax);
		rect.yMax = (float)Mathf.RoundToInt(rect.yMax);
		return NGUIMath.ConvertToTexCoords(rect, width, height);
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x0004B054 File Offset: 0x00049254
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			pos.x -= 0.5f;
			pos.y += 0.5f;
		}
		return pos;
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x0004B0A8 File Offset: 0x000492A8
	public static Vector3 ApplyHalfPixelOffset(Vector3 pos, Vector3 scale)
	{
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			if (Mathf.RoundToInt(scale.x) == Mathf.RoundToInt(scale.x * 0.5f) * 2)
			{
				pos.x -= 0.5f;
			}
			if (Mathf.RoundToInt(scale.y) == Mathf.RoundToInt(scale.y * 0.5f) * 2)
			{
				pos.y += 0.5f;
			}
		}
		return pos;
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x0004B144 File Offset: 0x00049344
	public static Vector2 ConstrainRect(Vector2 minRect, Vector2 maxRect, Vector2 minArea, Vector2 maxArea)
	{
		Vector2 zero = Vector2.zero;
		float num = maxRect.x - minRect.x;
		float num2 = maxRect.y - minRect.y;
		float num3 = maxArea.x - minArea.x;
		float num4 = maxArea.y - minArea.y;
		if (num > num3)
		{
			float num5 = num - num3;
			minArea.x -= num5;
			maxArea.x += num5;
		}
		if (num2 > num4)
		{
			float num6 = num2 - num4;
			minArea.y -= num6;
			maxArea.y += num6;
		}
		if (minRect.x < minArea.x)
		{
			zero.x += minArea.x - minRect.x;
		}
		if (maxRect.x > maxArea.x)
		{
			zero.x -= maxRect.x - maxArea.x;
		}
		if (minRect.y < minArea.y)
		{
			zero.y += minArea.y - minRect.y;
		}
		if (maxRect.y > maxArea.y)
		{
			zero.y -= maxRect.y - maxArea.y;
		}
		return zero;
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x0004B2B4 File Offset: 0x000494B4
	public static Bounds CalculateAbsoluteWidgetBounds(Transform trans)
	{
		UIWidget[] componentsInChildren = trans.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(trans.position, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Transform cachedTransform = uiwidget.cachedTransform;
			Vector3 vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 - vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 - vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = cachedTransform.TransformPoint(new Vector3(num2 + vector3.x, num3 + vector3.y, 0f));
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x0004B478 File Offset: 0x00049678
	public static Bounds CalculateRelativeWidgetBounds(Transform root, Transform child)
	{
		UIWidget[] componentsInChildren = child.GetComponentsInChildren<UIWidget>();
		if (componentsInChildren.Length == 0)
		{
			return new Bounds(Vector3.zero, Vector3.zero);
		}
		Vector3 vector = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		Vector3 vector2 = new Vector3(float.MinValue, float.MinValue, float.MinValue);
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			UIWidget uiwidget = componentsInChildren[i];
			Vector2 vector3 = uiwidget.relativeSize;
			Vector2 pivotOffset = uiwidget.pivotOffset;
			Transform cachedTransform = uiwidget.cachedTransform;
			float num2 = (pivotOffset.x + 0.5f) * vector3.x;
			float num3 = (pivotOffset.y - 0.5f) * vector3.y;
			vector3 *= 0.5f;
			Vector3 vector4 = new Vector3(num2 - vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 - vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 - vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			vector4 = new Vector3(num2 + vector3.x, num3 + vector3.y, 0f);
			vector4 = cachedTransform.TransformPoint(vector4);
			vector4 = worldToLocalMatrix.MultiplyPoint3x4(vector4);
			vector2 = Vector3.Max(vector4, vector2);
			vector = Vector3.Min(vector4, vector);
			i++;
		}
		Bounds bounds = new Bounds(vector, Vector3.zero);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x0004B688 File Offset: 0x00049888
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISlicedSprite sprite)
	{
		Matrix4x4 worldToLocalMatrix = root.worldToLocalMatrix;
		Vector2 vector = sprite.relativeSize;
		Vector2 pivotOffset = sprite.pivotOffset;
		Transform cachedTransform = sprite.cachedTransform;
		float num = (pivotOffset.x + 0.5f) * vector.x;
		float num2 = (pivotOffset.y - 0.5f) * vector.y;
		vector *= 0.5f;
		float x = cachedTransform.localScale.x;
		float y = cachedTransform.localScale.y;
		Vector4 border = sprite.border;
		if (x != 0f)
		{
			border.x /= x;
			border.z /= x;
		}
		if (y != 0f)
		{
			border.y /= y;
			border.w /= y;
		}
		float num3 = num - vector.x + border.x;
		float num4 = num + vector.x - border.z;
		float num5 = num2 - vector.y + border.y;
		float num6 = num2 + vector.y - border.w;
		Vector3 vector2 = new Vector3(num3, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		Bounds bounds = new Bounds(vector2, Vector3.zero);
		vector2 = new Vector3(num3, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num6, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		vector2 = new Vector3(num4, num5, 0f);
		vector2 = cachedTransform.TransformPoint(vector2);
		vector2 = worldToLocalMatrix.MultiplyPoint3x4(vector2);
		bounds.Encapsulate(vector2);
		return bounds;
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x0000F65C File Offset: 0x0000D85C
	public static Bounds CalculateRelativeInnerBounds(Transform root, UISprite sprite)
	{
		if (sprite is UISlicedSprite)
		{
			return NGUIMath.CalculateRelativeInnerBounds(root, sprite as UISlicedSprite);
		}
		return NGUIMath.CalculateRelativeWidgetBounds(root, sprite.cachedTransform);
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x0000F682 File Offset: 0x0000D882
	public static Bounds CalculateRelativeWidgetBounds(Transform trans)
	{
		return NGUIMath.CalculateRelativeWidgetBounds(trans, trans);
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x0004B87C File Offset: 0x00049A7C
	public static Vector3 SpringDampen(ref Vector3 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x0004B8F8 File Offset: 0x00049AF8
	public static Vector2 SpringDampen(ref Vector2 velocity, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		float num = 1f - strength * 0.001f;
		int num2 = Mathf.RoundToInt(deltaTime * 1000f);
		Vector2 vector = Vector2.zero;
		for (int i = 0; i < num2; i++)
		{
			vector += velocity * 0.06f;
			velocity *= num;
		}
		return vector;
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x0004B974 File Offset: 0x00049B74
	public static float SpringLerp(float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			num2 = Mathf.Lerp(num2, 1f, deltaTime);
		}
		return num2;
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x0004B9D0 File Offset: 0x00049BD0
	public static float SpringLerp(float from, float to, float strength, float deltaTime)
	{
		if (deltaTime > 1f)
		{
			deltaTime = 1f;
		}
		int num = Mathf.RoundToInt(deltaTime * 1000f);
		deltaTime = 0.001f * strength;
		for (int i = 0; i < num; i++)
		{
			from = Mathf.Lerp(from, to, deltaTime);
		}
		return from;
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x0000F68B File Offset: 0x0000D88B
	public static Vector2 SpringLerp(Vector2 from, Vector2 to, float strength, float deltaTime)
	{
		return Vector2.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x0000F69B File Offset: 0x0000D89B
	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime)
	{
		return Vector3.Lerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x0000F6AB File Offset: 0x0000D8AB
	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime)
	{
		return Quaternion.Slerp(from, to, NGUIMath.SpringLerp(strength, deltaTime));
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0004BA24 File Offset: 0x00049C24
	public static float RotateTowards(float from, float to, float maxAngle)
	{
		float num = NGUIMath.WrapAngle(to - from);
		if (Mathf.Abs(num) > maxAngle)
		{
			num = maxAngle * Mathf.Sign(num);
		}
		return from + num;
	}
}
