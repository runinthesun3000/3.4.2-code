using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020003AA RID: 938
public class AnimateText : MonoBehaviour
{
	// Token: 0x170003E5 RID: 997
	// (get) Token: 0x060018EF RID: 6383 RVA: 0x00010A5E File Offset: 0x0000EC5E
	// (set) Token: 0x060018F0 RID: 6384 RVA: 0x00010A66 File Offset: 0x0000EC66
	public global::EB.Action<UILabel> OnAnimationFinishedDelegate
	{
		get
		{
			return this._onAnimationFinishedDelegate;
		}
		set
		{
			this._onAnimationFinishedDelegate = value;
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x000A88C8 File Offset: 0x000A6AC8
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, null, null, stringId, formatting, duration, delay, del, emitter);
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x000A88EC File Offset: 0x000A6AEC
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		return AnimateText.Do(label, startValue, endValue, prefix, suffix, null, formatting, duration, delay, del, emitter);
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x000A8910 File Offset: 0x000A6B10
	public static AnimateText.TextAnimation Do(UILabel label, float startValue, float endValue, string prefix, string suffix, string stringId, AnimateText.Formatting formatting, float duration, float delay, global::EB.Action<UILabel> del = null, AudioEmitter emitter = null)
	{
		if (AnimateText._animateTextGameObject == null)
		{
			AnimateText._animateTextGameObject = new GameObject("TextAnimation");
			AnimateText._animateTextGameObject.AddComponent<AnimateText>();
		}
		AnimateText.TextAnimation textAnimation = new AnimateText.TextAnimation();
		textAnimation.label = label;
		textAnimation.startValue = startValue;
		textAnimation.currentValue = startValue;
		textAnimation.endValue = endValue;
		textAnimation.startTime = global::UnityEngine.Time.time + delay;
		textAnimation.endTime = textAnimation.startTime + duration;
		textAnimation.OnAnimationFinishedDelegate = del;
		textAnimation.suffix = suffix;
		textAnimation.formatting = formatting;
		textAnimation.emitter = emitter;
		textAnimation.stringId = stringId;
		if (prefix != null)
		{
			textAnimation.prefix = prefix;
		}
		else
		{
			textAnimation.prefix = string.Empty;
		}
		if (suffix != null)
		{
			textAnimation.suffix = suffix;
		}
		else
		{
			textAnimation.suffix = string.Empty;
		}
		AnimateText.animationList.Add(textAnimation);
		return textAnimation;
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x000A89F8 File Offset: 0x000A6BF8
	private void Update()
	{
		foreach (object obj in AnimateText.animationList)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			if (textAnimation != null)
			{
				if (textAnimation.label == null)
				{
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.endTime)
				{
					textAnimation.currentValue = textAnimation.endValue;
					AnimateText.UpdateLabel(textAnimation);
					AnimateText.animationList.Remove(textAnimation);
					textAnimation.OnFinish();
					if (textAnimation.emitter != null)
					{
						textAnimation.emitter.Stop();
					}
					break;
				}
				if (global::UnityEngine.Time.time > textAnimation.startTime)
				{
					textAnimation.OnAnimationUpdate();
					float num = (global::UnityEngine.Time.time - textAnimation.startTime) / (textAnimation.endTime - textAnimation.startTime);
					textAnimation.currentValue = textAnimation.startValue * (1f - num) + textAnimation.endValue * num;
					AnimateText.UpdateLabel(textAnimation);
					if (textAnimation.emitter != null && !textAnimation.emitter.GetIsPlaying())
					{
						textAnimation.emitter.m_AudioEvent.m_Loop = true;
						textAnimation.emitter.Play();
					}
				}
			}
		}
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x000A8B74 File Offset: 0x000A6D74
	private static void UpdateLabel(AnimateText.TextAnimation theAnim)
	{
		switch (theAnim.formatting)
		{
		case AnimateText.Formatting.Int:
			theAnim.label.text = theAnim.prefix + Localizer.FormatNumber(theAnim.currentValue, true) + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsOneDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.0") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsTwoDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.00") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.SecondsThreeDecimal:
			theAnim.label.text = theAnim.prefix + theAnim.currentValue.ToString("0.000") + theAnim.suffix;
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		case AnimateText.Formatting.MinutesOneDecimal:
		{
			int num = (int)(theAnim.currentValue / 60f);
			float num2 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num.ToString("0"),
				":",
				num2.ToString("00.0"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesTwoDecimal:
		{
			int num3 = (int)(theAnim.currentValue / 60f);
			float num4 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num3.ToString("0"),
				":",
				num4.ToString("00.00"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.MinutesThreeDecimal:
		{
			int num5 = (int)(theAnim.currentValue / 60f);
			float num6 = theAnim.currentValue % 60f;
			theAnim.label.text = string.Concat(new string[]
			{
				theAnim.prefix,
				num5.ToString("0"),
				":",
				num6.ToString("00.000"),
				theAnim.suffix
			});
			theAnim.label.text = ((!string.IsNullOrEmpty(theAnim.stringId)) ? Localizer.Format(theAnim.stringId, new object[] { theAnim.label.text }) : theAnim.label.text);
			if (theAnim.currentValue == 0f && theAnim.startValue == 0f && theAnim.endValue == 0f)
			{
				theAnim.label.text = "--";
			}
			return;
		}
		case AnimateText.Formatting.CustomFormat:
			theAnim.label.text = string.Format(theAnim.prefix, theAnim.currentValue);
			return;
		}
		global::EB.Debug.LogError("Unsupported format: {0}", new object[] { theAnim.formatting });
	}

	// Token: 0x04001B33 RID: 6963
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001B34 RID: 6964
	private static GameObject _animateTextGameObject;

	// Token: 0x04001B35 RID: 6965
	private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

	// Token: 0x020003AB RID: 939
	public enum Formatting
	{
		// Token: 0x04001B37 RID: 6967
		Int,
		// Token: 0x04001B38 RID: 6968
		OneDecimal,
		// Token: 0x04001B39 RID: 6969
		TwoDecimal,
		// Token: 0x04001B3A RID: 6970
		ThreeDecimal,
		// Token: 0x04001B3B RID: 6971
		SecondsOneDecimal,
		// Token: 0x04001B3C RID: 6972
		SecondsTwoDecimal,
		// Token: 0x04001B3D RID: 6973
		SecondsThreeDecimal,
		// Token: 0x04001B3E RID: 6974
		MinutesOneDecimal,
		// Token: 0x04001B3F RID: 6975
		MinutesTwoDecimal,
		// Token: 0x04001B40 RID: 6976
		MinutesThreeDecimal,
		// Token: 0x04001B41 RID: 6977
		CustomFormat
	}

	// Token: 0x020003AC RID: 940
	public class TextAnimation
	{
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060018F7 RID: 6391 RVA: 0x00010A6F File Offset: 0x0000EC6F
		// (set) Token: 0x060018F8 RID: 6392 RVA: 0x00010A77 File Offset: 0x0000EC77
		public global::EB.Action<UILabel> OnAnimationFinishedDelegate
		{
			get
			{
				return this._onAnimationFinishedDelegate;
			}
			set
			{
				this._onAnimationFinishedDelegate = value;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060018F9 RID: 6393 RVA: 0x00010A80 File Offset: 0x0000EC80
		// (set) Token: 0x060018FA RID: 6394 RVA: 0x00010A88 File Offset: 0x0000EC88
		public global::EB.Action<UILabel> OnAnimationStartedDelegate
		{
			get
			{
				return this._onAnimationStartedDelegate;
			}
			set
			{
				this._onAnimationStartedDelegate = value;
			}
		}

		// Token: 0x060018FB RID: 6395 RVA: 0x00010A91 File Offset: 0x0000EC91
		public void End()
		{
			this.currentValue = this.endValue;
			AnimateText.UpdateLabel(this);
			AnimateText.animationList.Remove(this);
			this.OnFinish();
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x00010AB6 File Offset: 0x0000ECB6
		public void OnFinish()
		{
			if (this.OnAnimationFinishedDelegate != null)
			{
				this.OnAnimationFinishedDelegate(this.label);
			}
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x00010AD4 File Offset: 0x0000ECD4
		public void OnAnimationUpdate()
		{
			if (!this.animationStarted)
			{
				this.animationStarted = true;
				if (this.OnAnimationStartedDelegate != null)
				{
					this.OnAnimationStartedDelegate(this.label);
				}
			}
		}

		// Token: 0x04001B42 RID: 6978
		public UILabel label;

		// Token: 0x04001B43 RID: 6979
		public float startValue;

		// Token: 0x04001B44 RID: 6980
		public float currentValue;

		// Token: 0x04001B45 RID: 6981
		public float endValue;

		// Token: 0x04001B46 RID: 6982
		public float startTime;

		// Token: 0x04001B47 RID: 6983
		public float currentTime;

		// Token: 0x04001B48 RID: 6984
		public float endTime;

		// Token: 0x04001B49 RID: 6985
		public string prefix;

		// Token: 0x04001B4A RID: 6986
		public string suffix;

		// Token: 0x04001B4B RID: 6987
		public string stringId;

		// Token: 0x04001B4C RID: 6988
		public AnimateText.Formatting formatting;

		// Token: 0x04001B4D RID: 6989
		private bool animationStarted;

		// Token: 0x04001B4E RID: 6990
		private global::EB.Action<UILabel> _onAnimationFinishedDelegate;

		// Token: 0x04001B4F RID: 6991
		private global::EB.Action<UILabel> _onAnimationStartedDelegate;

		// Token: 0x04001B50 RID: 6992
		public AudioEmitter emitter;
	}
}
