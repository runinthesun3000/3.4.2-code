using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200038C RID: 908
	public static class UIUtils
	{
		// Token: 0x06001826 RID: 6182 RVA: 0x000A2F74 File Offset: 0x000A1174
		public static void ApplyTints(GameObject container, string identifier, Color tint)
		{
			foreach (GameObject gameObject in Util.GetObjects(container, identifier))
			{
				UIWidget component = gameObject.GetComponent<UIWidget>();
				if (component != null)
				{
					component.color = tint;
				}
			}
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x000A2FBC File Offset: 0x000A11BC
		public static void SetAllAlphaValues(GameObject container, float alpha)
		{
			foreach (UIWidget uiwidget in Util.FindAllComponents<UIWidget>(container))
			{
				Color color = uiwidget.color;
				color.a = alpha;
				uiwidget.color = color;
			}
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x000103DB File Offset: 0x0000E5DB
		public static void AssignTextAndResize(UILabel l, string text, Vector3 defaultSize)
		{
			if (l == null)
			{
				return;
			}
			l.transform.localScale = defaultSize;
			l.text = text;
			UIUtils.ResizeLabelForText(l);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x000A3000 File Offset: 0x000A1200
		public static void TruncateWithEllipsis(UILabel l, string s)
		{
			if (l == null)
			{
				return;
			}
			if (l.lineWidth <= 0 || l.maxLineCount != 1)
			{
				Debug.LogWarning("UILabel on game object '" + UIUtils.GetFullName(l.gameObject) + "' is not valid for TruncateWithEllipsis call.", new object[0]);
				return;
			}
			string text = s;
			for (;;)
			{
				l.text = text;
				Vector2 labelTextSize = UIUtils.GetLabelTextSize(l, false);
				if ((float)l.lineWidth >= labelTextSize.x)
				{
					break;
				}
				int length = text.Length;
				if (text.EndsWith("..."))
				{
					text = text.Substring(0, length - 4);
				}
				else
				{
					text = text.Substring(0, length - 1);
				}
				text += "...";
			}
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x000A30CC File Offset: 0x000A12CC
		public static void ResizeLabelForText(UILabel l)
		{
			if (l == null)
			{
				return;
			}
			if (l.lineWidth <= 0 || l.maxLineCount != 1)
			{
				Debug.LogWarning("UILabel on game object '" + UIUtils.GetFullName(l.gameObject) + "' is not valid for resizing.", new object[0]);
				return;
			}
			Vector3 localScale = l.transform.localScale;
			float num = 1f;
			float num2 = 1f;
			if (!Mathf.Approximately(localScale.x, localScale.y))
			{
				float num3 = Mathf.Max(localScale.x, localScale.y);
				num = localScale.x / num3;
				num2 = localScale.y / num3;
			}
			for (;;)
			{
				Vector2 labelTextSize = UIUtils.GetLabelTextSize(l, false);
				if ((float)l.lineWidth >= labelTextSize.x)
				{
					break;
				}
				localScale.x -= num;
				localScale.y -= num2;
				l.transform.localScale = localScale;
			}
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x000A31D4 File Offset: 0x000A13D4
		public static void SetLabelContents(GameObject obj, object labelText)
		{
			if (obj != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(obj);
				if (uilabel != null)
				{
					string text = string.Empty;
					if (labelText != null)
					{
						text = labelText.ToString();
						if (text.StartsWith("ID_"))
						{
							text = Localizer.GetString(text);
							if (uilabel.font.onlyUppercase)
							{
								text = text.ToUpper();
							}
						}
					}
					uilabel.text = text;
				}
			}
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x000A3248 File Offset: 0x000A1448
		public static void SetLabelContents(GameObject container, string labelName, object labelText)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			UIUtils.SetLabelContents(objectExactMatch, labelText);
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x000A3264 File Offset: 0x000A1464
		public static string GetLabelContents(GameObject container, string labelName)
		{
			string text = string.Empty;
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			if (objectExactMatch != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
				if (uilabel != null)
				{
					text = uilabel.text;
				}
			}
			return text;
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x000A32A8 File Offset: 0x000A14A8
		public static void SetWidgetColor(GameObject obj, Color col)
		{
			if (obj != null)
			{
				UIWidget uiwidget = Util.FindComponent<UIWidget>(obj);
				if (uiwidget != null)
				{
					uiwidget.color = col;
				}
			}
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x000A32DC File Offset: 0x000A14DC
		public static void SetWidgetColor(GameObject container, string labelName, Color col)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			UIUtils.SetWidgetColor(objectExactMatch, col);
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x000A32F8 File Offset: 0x000A14F8
		public static Vector2 GetLabelTextSize(UILabel label, bool allowWrapping = true)
		{
			Vector2 zero = Vector2.zero;
			if (label != null)
			{
				string text = label.text;
				Vector3 localScale = label.cachedTransform.localScale;
				if (allowWrapping)
				{
					text = label.font.WrapText(label.text, (float)label.lineWidth / localScale.x, label.maxLineCount, label.supportEncoding, label.symbolStyle);
				}
				Vector2 vector = label.font.CalculatePrintedSize(text, label.supportEncoding, label.symbolStyle);
				zero.x = vector.x * localScale.x;
				zero.y = vector.y * localScale.y;
			}
			return zero;
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x000A33AC File Offset: 0x000A15AC
		public static Vector2 GetProcessedLabelTextSize(UILabel label)
		{
			Vector2 zero = Vector2.zero;
			if (label != null)
			{
				string text = label.text;
				string processedText = label.processedText;
				if (!text.Contains("\n") && processedText.Contains("\n"))
				{
					text = processedText.Substring(0, processedText.IndexOf("\n"));
				}
				Vector3 vector = label.font.CalculatePrintedSize(text, label.supportEncoding, label.symbolStyle);
				int size = label.font.size;
				float x = label.transform.localScale.x;
				float num = 1f / (float)size;
				num *= (float)size / x;
				zero.x = vector.x / num;
				zero.y = vector.y / num;
			}
			return zero;
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x000A3488 File Offset: 0x000A1688
		public static string GetFullName(GameObject obj)
		{
			if (obj == null)
			{
				return "<null>";
			}
			string text = obj.name;
			while (obj != null)
			{
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					obj = parent.gameObject;
					text = obj.name + "/" + text;
				}
				else
				{
					obj = null;
				}
			}
			return text;
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x000A34FC File Offset: 0x000A16FC
		public static void SetTexture(GameObject container, Texture2D uiTexture, bool resizeContainerToFit = true)
		{
			UITexture uitexture = Util.FindComponent<UITexture>(container);
			if (uitexture == null)
			{
				Debug.LogWarning("SetTexture: Nowhere to put texture!", new object[] { container });
				return;
			}
			if (uiTexture != null)
			{
				uitexture.mainTexture = uiTexture;
			}
			if (resizeContainerToFit)
			{
				Vector3 vector = new Vector3((float)uitexture.mainTexture.width, (float)uitexture.mainTexture.height, 0f);
				uitexture.transform.localScale = vector;
			}
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x000A357C File Offset: 0x000A177C
		public static Vector2 GetLabelTextSize(GameObject container, string labelName)
		{
			Vector2 vector = Vector2.zero;
			GameObject objectExactMatch = Util.GetObjectExactMatch(container, labelName);
			if (objectExactMatch != null)
			{
				UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch);
				vector = UIUtils.GetLabelTextSize(uilabel, true);
			}
			return vector;
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x000A35B4 File Offset: 0x000A17B4
		public static void CenterSpriteAndLabel(GameObject button, string iconName, string labelName)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(button, iconName);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(button, labelName);
			float x = UIUtils.GetProcessedLabelTextSize(objectExactMatch2.GetComponent<UILabel>()).x;
			float x2 = objectExactMatch.transform.localScale.x;
			float num = objectExactMatch2.transform.localPosition.x - objectExactMatch.transform.localPosition.x - x2;
			float num2 = x2 + num + x;
			Vector3 localPosition = objectExactMatch.transform.localPosition;
			localPosition.x = -(num2 / 2f);
			objectExactMatch.transform.localPosition = localPosition;
			Vector3 localPosition2 = objectExactMatch2.transform.localPosition;
			localPosition2.x = localPosition.x + x2 + num;
			objectExactMatch2.transform.localPosition = localPosition2;
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x000A3688 File Offset: 0x000A1888
		public static T GetOrAssign<T>(ref T result, GameObject container, string childName = "") where T : Component
		{
			if (result != null)
			{
				return result;
			}
			if (childName != string.Empty)
			{
				container = Util.GetObjectExactMatch(container, childName);
			}
			result = Util.FindComponent<T>(container);
			return result;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x000A36E0 File Offset: 0x000A18E0
		public static char TextValidatorForName(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 12)
			{
				return '\0';
			}
			if (!"`~@#%^*()_-+={[}]|\\\t;:'\",<.>/¡™¢∞§¶•≠œ∑†¥ππ“‘«åß∂ƒ©\u02d9∆\u02da¬…æΩ≈√∫\uf2dcµ≤≥÷⁄‹›ﬁﬂ‡°·‚—±Œ„\u00b4‰ˇ\u00a8ˆ∏”’»\u02dd\u00b8\u02db◊\u02dc\u00af\u02d8¿₨₣₤₠₳• ".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x000A3718 File Offset: 0x000A1918
		public static char TextValidatorForEmail(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 45)
			{
				return '\0';
			}
			if ("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			if ("!#$%&'*+-/=?^_`{|}~\"(),:;<>@[\\]. ".Contains(nextChar.ToString()))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x000A3768 File Offset: 0x000A1968
		public static char TextValidatorForPassword(string prevStr, char nextChar)
		{
			if (prevStr.Length >= 25)
			{
				return '\0';
			}
			if (char.IsLetterOrDigit(nextChar) || char.IsPunctuation(nextChar) || char.IsWhiteSpace(nextChar))
			{
				return nextChar;
			}
			return '\0';
		}

		// Token: 0x04001A63 RID: 6755
		private const string validRegularTextChars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890";

		// Token: 0x04001A64 RID: 6756
		private const string invalidNameTextChars = "`~@#%^*()_-+={[}]|\\\t;:'\",<.>/¡™¢∞§¶•≠œ∑†¥ππ“‘«åß∂ƒ©\u02d9∆\u02da¬…æΩ≈√∫\uf2dcµ≤≥÷⁄‹›ﬁﬂ‡°·‚—±Œ„\u00b4‰ˇ\u00a8ˆ∏”’»\u02dd\u00b8\u02db◊\u02dc\u00af\u02d8¿₨₣₤₠₳• ";
	}
}
