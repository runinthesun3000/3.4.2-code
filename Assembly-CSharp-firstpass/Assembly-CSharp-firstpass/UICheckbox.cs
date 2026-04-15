using System;
using AnimationOrTween;
using UnityEngine;

// Token: 0x0200024C RID: 588
[AddComponentMenu("NGUI/Interaction/Checkbox")]
public class UICheckbox : MonoBehaviour
{
	// Token: 0x170001FA RID: 506
	// (get) Token: 0x06000EFF RID: 3839 RVA: 0x0000E8AE File Offset: 0x0000CAAE
	// (set) Token: 0x06000F00 RID: 3840 RVA: 0x0000E8B6 File Offset: 0x0000CAB6
	public bool isChecked
	{
		get
		{
			return this.mChecked;
		}
		set
		{
			if (this.radioButtonRoot == null || value || this.optionCanBeNone || !this.mStarted)
			{
				this.Set(value);
			}
		}
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x00044A24 File Offset: 0x00042C24
	private void Awake()
	{
		this.mTrans = base.transform;
		if (this.checkSprite != null)
		{
			this.checkSprite.alpha = ((!this.startsChecked) ? 0f : 1f);
		}
		if (this.option)
		{
			this.option = false;
			if (this.radioButtonRoot == null)
			{
				this.radioButtonRoot = this.mTrans.parent;
			}
		}
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x00044AA8 File Offset: 0x00042CA8
	private void Start()
	{
		if (this.eventReceiver == null)
		{
			this.eventReceiver = base.gameObject;
		}
		this.mChecked = !this.startsChecked;
		this.mStarted = true;
		this.Set(this.startsChecked);
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0000E8EC File Offset: 0x0000CAEC
	private void OnClick()
	{
		if (base.enabled)
		{
			this.isChecked = !this.isChecked;
		}
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00044AF4 File Offset: 0x00042CF4
	private void Set(bool state)
	{
		if (!this.mStarted)
		{
			this.mChecked = state;
			this.startsChecked = state;
			if (this.checkSprite != null)
			{
				this.checkSprite.alpha = ((!state) ? 0f : 1f);
			}
		}
		else if (this.mChecked != state)
		{
			if (this.radioButtonRoot != null && state)
			{
				UICheckbox[] componentsInChildren = this.radioButtonRoot.GetComponentsInChildren<UICheckbox>(true);
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UICheckbox uicheckbox = componentsInChildren[i];
					if (uicheckbox != this && uicheckbox.radioButtonRoot == this.radioButtonRoot)
					{
						uicheckbox.Set(false);
					}
					i++;
				}
			}
			this.mChecked = state;
			if (this.checkSprite != null)
			{
				TweenAlpha.Begin(this.checkSprite.gameObject, 0.15f, (!this.mChecked) ? 0f : 1f);
			}
			UICheckbox.current = this;
			if (this.onStateChange != null)
			{
				this.onStateChange(this.mChecked);
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName))
			{
				this.eventReceiver.SendMessage(this.functionName, this.mChecked, SendMessageOptions.DontRequireReceiver);
			}
			UICheckbox.current = null;
			if (this.checkAnimation != null)
			{
				ActiveAnimation.Play(this.checkAnimation, (!state) ? Direction.Reverse : Direction.Forward);
			}
		}
	}

	// Token: 0x04000A4B RID: 2635
	public static UICheckbox current;

	// Token: 0x04000A4C RID: 2636
	public UISprite checkSprite;

	// Token: 0x04000A4D RID: 2637
	public Animation checkAnimation;

	// Token: 0x04000A4E RID: 2638
	public bool startsChecked = true;

	// Token: 0x04000A4F RID: 2639
	public Transform radioButtonRoot;

	// Token: 0x04000A50 RID: 2640
	public bool optionCanBeNone;

	// Token: 0x04000A51 RID: 2641
	public GameObject eventReceiver;

	// Token: 0x04000A52 RID: 2642
	public string functionName = "OnActivate";

	// Token: 0x04000A53 RID: 2643
	public UICheckbox.OnStateChange onStateChange;

	// Token: 0x04000A54 RID: 2644
	[SerializeField]
	[HideInInspector]
	private bool option;

	// Token: 0x04000A55 RID: 2645
	private bool mChecked = true;

	// Token: 0x04000A56 RID: 2646
	private bool mStarted;

	// Token: 0x04000A57 RID: 2647
	private Transform mTrans;

	// Token: 0x0200024D RID: 589
	// (Invoke) Token: 0x06000F06 RID: 3846
	public delegate void OnStateChange(bool state);
}
