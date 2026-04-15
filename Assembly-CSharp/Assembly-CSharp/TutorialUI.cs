using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000383 RID: 899
public class TutorialUI : MonoBehaviour
{
	// Token: 0x060017DC RID: 6108 RVA: 0x000A13A4 File Offset: 0x0009F5A4
	private void Awake()
	{
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.BG, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "BlackBG")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PERFECT_RPM_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Perfect_RPM_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PERFECT_SHIFT_RPM_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Perfect_Shift_RPM_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Message")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.GEAR_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Gear_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.NOS_ARROW, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "NOS_Arrow")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Prompt_Message")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Welcome")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "Tutorial_Instruction")));
		this._tutorialElementList.Add(TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG, new TutorialUI.TutorialElement(Util.GetObjectExactMatch(base.gameObject, "BlockerBG")));
		this._messageLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Dialogue_MSG").GetComponent<UILabel>();
		this._promptLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._gameObject, "text").GetComponent<UILabel>();
		this._nameLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Name").GetComponent<UILabel>();
		this._portraitTexture = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Portrait_Image").GetComponent<UITexture>();
		this._promptObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._gameObject, "Prompt_Message");
		this._dialogueObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Dialogue");
		this._portraitObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Portrait");
		this._stripObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "bg_strip");
		this._messageBgObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "bg_front");
		this._flareObject = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "flare_texture");
		this._msgTapLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject, "Label_Tap");
		this._welcomeDialogueObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Dialogue");
		this._welcomeBgObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "bg_front");
		this._welcomeFlareObj = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "flare_texture");
		this._welcomeLabel1 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_01");
		this._welcomeLabel2 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_02");
		this._welcomeLabel3 = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_03");
		this._welcomeTapLabel = Util.GetObjectExactMatch(this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject, "Label_Tap");
		this._origBgScale = this._messageBgObject.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.2f, this._origBgScale.z);
		this._emitter = base.GetComponent<AudioEmitter>();
		this._animateInMsgComplete = false;
		this.HideAll();
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x000101A1 File Offset: 0x0000E3A1
	private void Start()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("DisableInput");
		}
		AudioControl.Pause(true);
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x000A1808 File Offset: 0x0009FA08
	public void SetMessage(string stringId)
	{
		if (stringId.Equals(string.Empty))
		{
			return;
		}
		string[] array = stringId.Split(new char[] { '&' });
		this._messageList.Clear();
		foreach (string text in array)
		{
			this._messageList.Add(text);
		}
		if (stringId == "ID_UI_TUTORIAL_MESSAGE_INTRODUCTION|how_to_launch")
		{
			Util.GetObjectExactMatch(base.gameObject, "Label_Launch").GetComponent<UILabel>().enabled = true;
		}
		else
		{
			Util.GetObjectExactMatch(base.gameObject, "Label_Launch").GetComponent<UILabel>().enabled = false;
		}
		this.DisplayNextMessage();
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x000A18BC File Offset: 0x0009FABC
	private void OnClick()
	{
		TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.BG];
		TutorialUI.TutorialElement tutorialElement2 = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG];
		if (tutorialElement._active || tutorialElement2._active)
		{
			this.DisplayNextItem();
		}
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x000A1904 File Offset: 0x0009FB04
	private bool DisplayNextMessage()
	{
		TypewriterEffect[] componentsInChildren = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject.GetComponentsInChildren<TypewriterEffect>();
		if (componentsInChildren != null && componentsInChildren.Length > 0)
		{
			foreach (TypewriterEffect typewriterEffect in componentsInChildren)
			{
				typewriterEffect.Complete();
			}
			return true;
		}
		TypewriterEffect[] componentsInChildren2 = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._gameObject.GetComponentsInChildren<TypewriterEffect>();
		if (componentsInChildren2 != null && componentsInChildren2.Length > 0)
		{
			foreach (TypewriterEffect typewriterEffect2 in componentsInChildren2)
			{
				typewriterEffect2.Complete();
			}
			return true;
		}
		if (this._messageList.Count == 0)
		{
			return false;
		}
		string[] array3 = this._messageList[0].Split(new char[] { '|' });
		string text = Localizer.Format(array3[0], new object[] { Hub.Instance.LoginManager.LocalUser.Name });
		if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active || this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._active)
		{
			GameObject gameObject = ((!this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active) ? this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._gameObject : this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject);
			this._dialogueObject = Util.GetObjectExactMatch(gameObject, "Dialogue");
			this._portraitObject = Util.GetObjectExactMatch(gameObject, "Portrait");
			this._stripObject = Util.GetObjectExactMatch(gameObject, "bg_strip");
			this._messageBgObject = Util.GetObjectExactMatch(gameObject, "bg_front");
			this._flareObject = Util.GetObjectExactMatch(gameObject, "flare_texture");
			this._msgTapLabel = Util.GetObjectExactMatch(gameObject, "Label_Tap");
			this._messageLabel = Util.GetObjectExactMatch(gameObject, "Dialogue_MSG").GetComponent<UILabel>();
			this._nameLabel = Util.GetObjectExactMatch(gameObject, "Name").GetComponent<UILabel>();
			this._portraitTexture = Util.GetObjectExactMatch(gameObject, "Portrait_Image").GetComponent<UITexture>();
			this._messageLabel.text = text;
			if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active)
			{
				float y = this._messageLabel.relativeSize.y;
				int num = 6;
				if (y > (float)num)
				{
					float num2 = y - (float)num;
					float num3 = 300f + num2 * 30f;
					float num4 = -30f * num2;
					this._origBgScale = new Vector3(1368f, num3, 0f);
					this._messageBgObject.transform.localPosition = new Vector3(0f, num4, 1f);
				}
			}
		}
		else if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.PROMPT]._active)
		{
			this._promptLabel.text = text;
		}
		if (array3.Length > 1)
		{
			string text2 = array3[1];
			string text3;
			bool @string = Localizer.GetString("ID_UI_TUTORIAL_INSTRUCTION_TITLE_" + text2.ToUpper(), out text3);
			this._portraitTextureName = "ui_portraits/story_actorpopup_small_" + text2;
			this._nameLabel.text = ((!@string) ? text2.Replace("_", " ").ToUpper() : text3);
			this.LoadPortraitTexture();
		}
		else
		{
			this._nameLabel.text = string.Empty;
			NGUITools.SetActive(this._portraitObject, false);
		}
		this._messageList.RemoveAt(0);
		this._animateInMsgComplete = false;
		if (this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._active)
		{
			base.StartCoroutine(this.AnimateInWelcome(0f));
		}
		else
		{
			base.StartCoroutine(this.AnimateInMsg(0f));
		}
		return true;
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x000A1CFC File Offset: 0x0009FEFC
	public void ToggleTutorialElement(TutorialManager.TUTORIAL_UI_ELEMENTS elementType, Vector3 offset, string parentName, bool enable)
	{
		if (elementType == TutorialManager.TUTORIAL_UI_ELEMENTS.None)
		{
			return;
		}
		TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[elementType];
		NGUITools.SetActive(tutorialElement._gameObject, enable);
		tutorialElement._active = enable;
		Vector3 vector = offset;
		if (!string.IsNullOrEmpty(parentName))
		{
			GameObject gameObject = GameObject.Find(parentName);
			if (gameObject != null)
			{
				vector += gameObject.transform.localPosition;
			}
		}
		tutorialElement._gameObject.transform.localPosition = vector;
		this._tutorialElementList[elementType] = tutorialElement;
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x000A1D88 File Offset: 0x0009FF88
	private void HideAll()
	{
		for (int i = 0; i < 0; i++)
		{
			TutorialUI.TutorialElement tutorialElement = this._tutorialElementList[(TutorialManager.TUTORIAL_UI_ELEMENTS)i];
			NGUITools.SetActive(tutorialElement._gameObject, false);
			tutorialElement._active = false;
			this._tutorialElementList[(TutorialManager.TUTORIAL_UI_ELEMENTS)i] = tutorialElement;
		}
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x000A1DD8 File Offset: 0x0009FFD8
	private void DisplayNextItem()
	{
		if ((this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._active || this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.INSTRUCTION]._active) && (!this._animateInMsgComplete || this.DisplayNextMessage()))
		{
			return;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTutorialScreenTouchedToClose", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x000101C8 File Offset: 0x0000E3C8
	private void LoadPortraitTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._portraitTextureName, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x000101E7 File Offset: 0x0000E3E7
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._portraitTextureName);
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x000101F9 File Offset: 0x0000E3F9
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._portraitTexture.mainTexture = texture;
		}
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x00010213 File Offset: 0x0000E413
	private void OnDestroy()
	{
		if (Camera.mainCamera != null)
		{
			Camera.mainCamera.SendMessage("EnableInput");
		}
		this.ReleaseTexture();
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x000A1E4C File Offset: 0x000A004C
	private IEnumerator AnimateInWelcome(float delay)
	{
		global::EB.Debug.LogWarning("AnimateInWelcome", new object[0]);
		this._emitter.Play(this._whooshIn);
		NGUITools.SetActive(this._welcomeBgObj, false);
		NGUITools.SetActive(this._welcomeDialogueObj, false);
		NGUITools.SetActive(this._welcomeFlareObj, false);
		NGUITools.SetActive(this._welcomeLabel1, false);
		NGUITools.SetActive(this._welcomeLabel2, false);
		NGUITools.SetActive(this._welcomeLabel3, false);
		NGUITools.SetActive(this._welcomeTapLabel, false);
		yield return new WaitForSeconds(0.2f + delay);
		GameObject tutorialObj = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.WELCOME]._gameObject;
		if (tutorialObj != null)
		{
			UIAnchor uiAnchor = tutorialObj.GetComponent<UIAnchor>();
			if (uiAnchor != null && uiAnchor.enabled)
			{
				uiAnchor.enabled = false;
			}
		}
		this._welcomeBgObj.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._welcomeBgObj, true);
		this._bgOrigPosition = this._welcomeBgObj.transform.localPosition;
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnSlideWelcomeBg);
		AnimatePosition.Do(this._welcomeBgObj, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, SafeAction.Wrap<EZAnimation>(this, cb));
		yield break;
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x000A1E78 File Offset: 0x000A0078
	private IEnumerator AnimateInMsg(float delay)
	{
		global::EB.Debug.LogWarning("AnimateInMsg", new object[0]);
		this._emitter.Play(this._standardIn);
		NGUITools.SetActive(this._dialogueObject, false);
		NGUITools.SetActive(this._portraitObject, false);
		NGUITools.SetActive(this._stripObject, false);
		NGUITools.SetActive(this._messageBgObject, false);
		NGUITools.SetActive(this._flareObject, false);
		NGUITools.SetActive(this._msgTapLabel, false);
		yield return new WaitForSeconds(0.2f + delay);
		GameObject tutorialObj = this._tutorialElementList[TutorialManager.TUTORIAL_UI_ELEMENTS.MESSAGE]._gameObject;
		if (tutorialObj != null)
		{
			UIAnchor uiAnchor = tutorialObj.GetComponent<UIAnchor>();
			if (uiAnchor != null && uiAnchor.enabled)
			{
				uiAnchor.enabled = false;
			}
		}
		this._messageBgObject.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._messageBgObject, true);
		this._bgOrigPosition = this._messageBgObject.transform.localPosition;
		global::EB.Action<EZAnimation> cb = new global::EB.Action<EZAnimation>(this.OnSlideBg);
		AnimatePosition.Do(this._messageBgObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, SafeAction.Wrap<EZAnimation>(this, cb));
		yield break;
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x000A1EA4 File Offset: 0x000A00A4
	private void OnSlideWelcomeBg(EZAnimation anim)
	{
		global::EB.Debug.Log("Slide WelcomeBG!", new object[0]);
		if (this._welcomeFlareObj != null)
		{
			NGUITools.SetActive(this._welcomeFlareObj, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeFlare);
			AnimateScale.Do(this._welcomeFlareObj, EZAnimation.ANIM_MODE.To, new Vector3(this._welcomeFlareObj.transform.localScale.x * 100f, 0f, this._welcomeFlareObj.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
			LerpAlphaAnimation component = this._welcomeFlareObj.GetComponent<LerpAlphaAnimation>();
			component.animationDuration = this._flareDuration;
			component.BeginAnimation();
		}
		if (this._emitter != null)
		{
			this._emitter.Play(this._whooshIn);
		}
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x000A1F9C File Offset: 0x000A019C
	private void OnSlideBg(EZAnimation anim)
	{
		global::EB.Debug.Log("SlideBG!", new object[0]);
		if (this._flareObject != null)
		{
			NGUITools.SetActive(this._flareObject, true);
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnFlare);
			AnimateScale.Do(this._flareObject, EZAnimation.ANIM_MODE.To, new Vector3(this._flareObject.transform.localScale.x * 100f, 0f, this._flareObject.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
			LerpAlphaAnimation component = this._flareObject.GetComponent<LerpAlphaAnimation>();
			component.animationDuration = this._flareDuration;
			component.BeginAnimation();
		}
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x000A2070 File Offset: 0x000A0270
	private void OnWelcomeFlare(EZAnimation anim)
	{
		if (this._welcomeBgObj != null)
		{
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnScaleWelcomeBg);
			AnimateScale.Do(this._welcomeBgObj, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x000A20D4 File Offset: 0x000A02D4
	private void OnFlare(EZAnimation anim)
	{
		if (this._messageBgObject != null)
		{
			global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnScaleSmallBg);
			AnimateScale.Do(this._messageBgObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
		}
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x000A2138 File Offset: 0x000A0338
	private void OnScaleWelcomeBg(EZAnimation anim)
	{
		NGUITools.SetActive(this._welcomeDialogueObj, true);
		NGUITools.SetActive(this._welcomeLabel2, false);
		NGUITools.SetActive(this._welcomeLabel3, false);
		Vector3 localPosition = this._welcomeLabel1.transform.localPosition;
		Vector3 vector = localPosition + Vector3.right * (float)Screen.width;
		this._welcomeLabel1.transform.localPosition = vector;
		NGUITools.SetActive(this._welcomeLabel1, true);
		global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeLabel1);
		AnimatePosition.Do(this._welcomeLabel1, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._welcomeLabelTranslationDuration, this._welcomeLabelTranslationDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x000A21EC File Offset: 0x000A03EC
	private void OnWelcomeLabel1(EZAnimation anim)
	{
		this._emitter.Play(this._whooshIn);
		Vector3 localPosition = this._welcomeLabel2.transform.localPosition;
		Vector3 vector = localPosition + Vector3.left * (float)Screen.width;
		this._welcomeLabel2.transform.localPosition = vector;
		NGUITools.SetActive(this._welcomeLabel2, true);
		global::EB.Action<EZAnimation> action = new global::EB.Action<EZAnimation>(this.OnWelcomeLabel2);
		AnimatePosition.Do(this._welcomeLabel2, EZAnimation.ANIM_MODE.FromTo, vector, localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._welcomeLabelTranslationDuration, this._welcomeLabelTranslationDelay, null, SafeAction.Wrap<EZAnimation>(this, action));
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x0001023A File Offset: 0x0000E43A
	private void OnWelcomeLabel2(EZAnimation anim)
	{
		base.StartCoroutine("DoFadeScaleWelcomeLabel");
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x000A228C File Offset: 0x000A048C
	private IEnumerator DoFadeScaleWelcomeLabel()
	{
		yield return new WaitForSeconds(this._welcomeLabel2FadeScaleDelay);
		TweenScale ts = this._welcomeLabel2.AddComponent<TweenScale>();
		ts.from = this._welcomeLabel2.transform.localScale * this._welcomeLabelOutroScaleStart;
		ts.to = this._welcomeLabel2.transform.localScale * this._welcomeLabelOutroScaleEnd;
		ts.duration = this._welcomeLabelOutroDuration;
		ts.eventReceiver = base.gameObject;
		ts.callWhenFinished = "StampWelcomeLabel";
		ts.enabled = true;
		TweenAlpha ta = this._welcomeLabel2.AddComponent<TweenAlpha>();
		ta.from = this._welcomeLabelOutroAlphaStart;
		ta.to = this._welcomeLabelOutroAlphaEnd;
		ta.duration = this._welcomeLabelOutroDuration;
		ta.enabled = true;
		ta = this._welcomeLabel1.AddComponent<TweenAlpha>();
		ta.from = this._welcomeLabelOutroAlphaStart;
		ta.to = this._welcomeLabelOutroAlphaEnd;
		ta.duration = this._welcomeLabelOutroDuration;
		ta.enabled = true;
		yield break;
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x00010248 File Offset: 0x0000E448
	private void StampWelcomeLabel()
	{
		base.StartCoroutine("DoStampWelcomeLabel");
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x000A22A8 File Offset: 0x000A04A8
	private IEnumerator DoStampWelcomeLabel()
	{
		global::EB.Debug.Log("Do Stamp Welcome label", new object[0]);
		this._emitter.Play(this._whooshIn);
		yield return new WaitForSeconds(this._welcomeLabel3Delay);
		NGUITools.SetActive(this._welcomeLabel3, true);
		StampAnimation stampAnim = this._welcomeLabel3.GetComponent<StampAnimation>();
		stampAnim.Begin(1f, false);
		if (this._tapWelcomeEnabled)
		{
			yield return new WaitForSeconds(stampAnim._downScaleDuration + stampAnim._bounceDuration + this._tapWelcomeDelay);
			NGUITools.SetActive(this._welcomeTapLabel, true);
		}
		yield return new WaitForSeconds(0.6f);
		UILabel label = Util.FindComponent<UILabel>(this._welcomeLabel3);
		this.GlowText(label);
		yield break;
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x000A22C4 File Offset: 0x000A04C4
	private void GlowText(UILabel label)
	{
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
		tweenScale.from = gameObject2.transform.localScale * this.textGlowScaleStart;
		tweenScale.to = gameObject2.transform.localScale * this.textGlowScaleEnd;
		tweenScale.duration = this.textGlowDurationSecs;
		tweenScale.enabled = true;
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = this.textGlowAlphaStart;
		tweenAlpha.to = this.textGlowAlphaEnd;
		tweenAlpha.duration = this.textGlowDurationSecs;
		tweenAlpha.enabled = true;
	}

	// Token: 0x060017F6 RID: 6134 RVA: 0x000A2410 File Offset: 0x000A0610
	private void OnScaleSmallBg(EZAnimation anim)
	{
		if (this._stripObject != null)
		{
			Vector3 localPosition = this._stripObject.transform.localPosition;
			this._stripObject.transform.localPosition += Vector3.right * (float)Screen.width;
			NGUITools.SetActive(this._stripObject, true);
			AnimatePosition.Do(this._stripObject, EZAnimation.ANIM_MODE.FromTo, localPosition + new Vector3(1368f, 0f, 0f), localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, null);
		}
		if (this._portraitObject != null && !string.IsNullOrEmpty(this._portraitTextureName))
		{
			NGUITools.SetActive(this._portraitObject, true);
			NGUITools.SetActive(this._portraitTexture.gameObject, true);
			StampAnimation component = this._portraitObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
		if (this._nameLabel != null && this._messageLabel != null)
		{
			TypewriterEffect typewriterEffect = this._nameLabel.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			typewriterEffect = this._messageLabel.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			if (this._dialogueObject != null)
			{
				NGUITools.SetActive(this._dialogueObject, true);
			}
		}
		this._animateInMsgComplete = true;
		if (this != null)
		{
			base.StartCoroutine(this.DoShowTapMsgLabel());
		}
	}

	// Token: 0x060017F7 RID: 6135 RVA: 0x000A25AC File Offset: 0x000A07AC
	private IEnumerator DoShowTapMsgLabel()
	{
		bool bgActive = this.TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS.BG) || this.TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS.BLOCKER_BG);
		if (this._tapMsgEnabled && bgActive)
		{
			yield return new WaitForSeconds(this._tapMsgDelay);
			NGUITools.SetActive(this._msgTapLabel, true);
		}
		yield break;
	}

	// Token: 0x060017F8 RID: 6136 RVA: 0x000A25C8 File Offset: 0x000A07C8
	private bool TutorialElementIsActive(TutorialManager.TUTORIAL_UI_ELEMENTS element)
	{
		bool flag = false;
		TutorialUI.TutorialElement tutorialElement = new TutorialUI.TutorialElement(base.gameObject);
		if (this._tutorialElementList.TryGetValue(element, out tutorialElement))
		{
			flag = tutorialElement._active;
		}
		return flag;
	}

	// Token: 0x04001A02 RID: 6658
	private UILabel _messageLabel;

	// Token: 0x04001A03 RID: 6659
	private UILabel _promptLabel;

	// Token: 0x04001A04 RID: 6660
	private UILabel _nameLabel;

	// Token: 0x04001A05 RID: 6661
	private UITexture _portraitTexture;

	// Token: 0x04001A06 RID: 6662
	private string _portraitTextureName;

	// Token: 0x04001A07 RID: 6663
	private GameObject _promptObject;

	// Token: 0x04001A08 RID: 6664
	private GameObject _dialogueObject;

	// Token: 0x04001A09 RID: 6665
	private GameObject _portraitObject;

	// Token: 0x04001A0A RID: 6666
	private GameObject _stripObject;

	// Token: 0x04001A0B RID: 6667
	private GameObject _messageBgObject;

	// Token: 0x04001A0C RID: 6668
	private GameObject _flareObject;

	// Token: 0x04001A0D RID: 6669
	private Vector3 _bgOrigPosition;

	// Token: 0x04001A0E RID: 6670
	private Vector3 _origBgScale;

	// Token: 0x04001A0F RID: 6671
	private Vector3 _startingBgScale;

	// Token: 0x04001A10 RID: 6672
	public float _slideInDuration = 0.3f;

	// Token: 0x04001A11 RID: 6673
	public float _slideInDelay;

	// Token: 0x04001A12 RID: 6674
	public float _flareDuration = 0.75f;

	// Token: 0x04001A13 RID: 6675
	public float _flareDelay;

	// Token: 0x04001A14 RID: 6676
	public float _scaleUpDuraton = 0.3f;

	// Token: 0x04001A15 RID: 6677
	public float _scaleUpDelay;

	// Token: 0x04001A16 RID: 6678
	private GameObject _welcomeDialogueObj;

	// Token: 0x04001A17 RID: 6679
	private GameObject _welcomeFlareObj;

	// Token: 0x04001A18 RID: 6680
	private GameObject _welcomeBgObj;

	// Token: 0x04001A19 RID: 6681
	private GameObject _welcomeLabel1;

	// Token: 0x04001A1A RID: 6682
	private GameObject _welcomeLabel2;

	// Token: 0x04001A1B RID: 6683
	private GameObject _welcomeLabel3;

	// Token: 0x04001A1C RID: 6684
	public float _welcomeLabelTranslationDuration = 0.5f;

	// Token: 0x04001A1D RID: 6685
	public float _welcomeLabelTranslationDelay;

	// Token: 0x04001A1E RID: 6686
	public float _welcomeLabelOutroScaleStart = 1f;

	// Token: 0x04001A1F RID: 6687
	public float _welcomeLabelOutroScaleEnd = 1.3f;

	// Token: 0x04001A20 RID: 6688
	public float _welcomeLabelOutroDuration = 0.2f;

	// Token: 0x04001A21 RID: 6689
	public float _welcomeLabelOutroAlphaStart = 1f;

	// Token: 0x04001A22 RID: 6690
	public float _welcomeLabelOutroAlphaEnd;

	// Token: 0x04001A23 RID: 6691
	public float _welcomeLabel2FadeScaleDelay = 1.5f;

	// Token: 0x04001A24 RID: 6692
	public float _welcomeLabel3Delay = 0.5f;

	// Token: 0x04001A25 RID: 6693
	private GameObject _msgTapLabel;

	// Token: 0x04001A26 RID: 6694
	private GameObject _welcomeTapLabel;

	// Token: 0x04001A27 RID: 6695
	public float _tapMsgDelay = 3f;

	// Token: 0x04001A28 RID: 6696
	public float _tapWelcomeDelay = 1f;

	// Token: 0x04001A29 RID: 6697
	public bool _tapMsgEnabled;

	// Token: 0x04001A2A RID: 6698
	public bool _tapWelcomeEnabled;

	// Token: 0x04001A2B RID: 6699
	private Dictionary<TutorialManager.TUTORIAL_UI_ELEMENTS, TutorialUI.TutorialElement> _tutorialElementList = new Dictionary<TutorialManager.TUTORIAL_UI_ELEMENTS, TutorialUI.TutorialElement>();

	// Token: 0x04001A2C RID: 6700
	private List<string> _messageList = new List<string>();

	// Token: 0x04001A2D RID: 6701
	public float textGlowDurationSecs = 0.3f;

	// Token: 0x04001A2E RID: 6702
	public float textGlowScaleStart = 1f;

	// Token: 0x04001A2F RID: 6703
	public float textGlowScaleEnd = 2f;

	// Token: 0x04001A30 RID: 6704
	public float textGlowAlphaStart = 1f;

	// Token: 0x04001A31 RID: 6705
	public float textGlowAlphaEnd;

	// Token: 0x04001A32 RID: 6706
	private Color LabelColor;

	// Token: 0x04001A33 RID: 6707
	public AudioEvent _whooshIn;

	// Token: 0x04001A34 RID: 6708
	public AudioEvent _standardIn;

	// Token: 0x04001A35 RID: 6709
	public AudioEvent _out;

	// Token: 0x04001A36 RID: 6710
	private AudioEmitter _emitter;

	// Token: 0x04001A37 RID: 6711
	private bool _animateInMsgComplete;

	// Token: 0x02000384 RID: 900
	private struct TutorialElement
	{
		// Token: 0x060017F9 RID: 6137 RVA: 0x00010256 File Offset: 0x0000E456
		public TutorialElement(GameObject gameObject)
		{
			this._gameObject = gameObject;
			this._active = false;
		}

		// Token: 0x04001A38 RID: 6712
		public GameObject _gameObject;

		// Token: 0x04001A39 RID: 6713
		public bool _active;
	}
}
