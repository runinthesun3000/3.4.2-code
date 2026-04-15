using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200035B RID: 859
public class StoryPopupItem : MonoBehaviour
{
	// Token: 0x17000394 RID: 916
	// (get) Token: 0x060016AE RID: 5806 RVA: 0x0000FA79 File Offset: 0x0000DC79
	// (set) Token: 0x060016AF RID: 5807 RVA: 0x0000FA81 File Offset: 0x0000DC81
	public Vector3 CurrentPosition
	{
		get
		{
			return this._currentPosition;
		}
		set
		{
			this._currentPosition = value;
		}
	}

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x060016B0 RID: 5808 RVA: 0x0000FA8A File Offset: 0x0000DC8A
	// (set) Token: 0x060016B1 RID: 5809 RVA: 0x0000FA92 File Offset: 0x0000DC92
	public StoryPopupItem.STORY_POPUP_ANCHOR_TYPE CurrentAnchorType
	{
		get
		{
			return this._currentAnchor;
		}
		set
		{
			this._currentAnchor = value;
		}
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x060016B2 RID: 5810 RVA: 0x0000FA9B File Offset: 0x0000DC9B
	public StoryPopupItem.StoryPopupInfo ScreenInfo
	{
		get
		{
			return this._storyPopupInfo;
		}
	}

	// Token: 0x060016B3 RID: 5811 RVA: 0x0009A360 File Offset: 0x00098560
	public void Init(StoryPopupItem.StoryPopupInfo info)
	{
		this._isAnimating = false;
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		this._storyPopupInfo = info;
		this._dialogue.text = info._text;
		this.LoadPortraitTexture();
		this._callbackScreen = info._callBackGameObj.GetComponent<StoryPopupUI>();
		this._uiAnchor = base.gameObject.GetComponent<UIAnchor>();
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			this._portrait.transform.localScale = new Vector3(256f, 256f, 1f);
		}
		else
		{
			this._CurrentRide.text = Localizer.GetString("ID_UI_STORY_INTRO_CURRENT_RIDE");
			this.LoadThumbnailTexture();
		}
		this._name.text = info._name.ToUpper();
	}

	// Token: 0x060016B4 RID: 5812 RVA: 0x0009A43C File Offset: 0x0009863C
	public void SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor, float relativeYOffset)
	{
		if (this._uiAnchor == null)
		{
			return;
		}
		this._currentAnchor = anchor;
		if (!this._storyPopupInfo._size.ToLower().Equals("large"))
		{
			if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopLeft;
				this._uiAnchor.relativeOffset = new Vector2(0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopLeft;
				this._name.pivot = UIWidget.Pivot.TopLeft;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			else
			{
				this._uiAnchor.uiCamera = Util.GetObjectExactMatch(GameObject.Find("UI Root (2D)"), "Camera").camera;
				this._uiAnchor.panelContainer = this._callbackScreen.GetComponent<UIPanel>();
				this._uiAnchor.side = UIAnchor.Side.TopRight;
				this._uiAnchor.relativeOffset = new Vector2(-0.0225f, relativeYOffset);
				this._dialogue.pivot = UIWidget.Pivot.TopRight;
				this._name.pivot = UIWidget.Pivot.TopRight;
				this._portrait.pivot = UIWidget.Pivot.Right;
				this._portraitOutline.depth = 10;
				this.SetNewScaleAndPosition(anchor);
			}
			this._portrait.color = new Color(1f, 1f, 1f, 0f);
			this._portraitOutline.color = new Color(1f, 1f, 1f, 0f);
		}
	}

	// Token: 0x060016B5 RID: 5813 RVA: 0x0000FAA3 File Offset: 0x0000DCA3
	public void SetYOffset(float offset)
	{
		this._uiAnchor.relativeOffset = new Vector2(this._uiAnchor.relativeOffset.x, offset);
	}

	// Token: 0x060016B6 RID: 5814 RVA: 0x0009A5FC File Offset: 0x000987FC
	private void SetNewScaleAndPosition(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE anchor)
	{
		if (anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
			this._portraitObject.transform.parent = this._portraitAnchorLeft.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorLeft, "DialogueAnchor").transform;
		}
		else
		{
			this._portraitObject.transform.parent = this._portraitAnchorRight.transform;
			this._dialogueObject.transform.parent = Util.GetObjectExactMatch(this._portraitAnchorRight, "DialogueAnchor").transform;
		}
		this._portraitObject.transform.localPosition = Vector3.zero;
		this._dialogueObject.transform.localPosition = Vector3.zero;
		float y = this._dialogue.relativeSize.y;
		global::UnityEngine.Debug.Log(y);
		bool flag = anchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT;
		float num = 5.7f;
		if (y > num)
		{
			float num2 = y - num;
			float num3 = 300f + num2 * 30f;
			float num4 = -30f * num2;
			this._FrontBG.transform.localScale = new Vector3(1368f, num3, 0f);
			this._FrontBG.transform.localPosition = new Vector3(0f, num4, 1f);
			return;
		}
	}

	// Token: 0x060016B7 RID: 5815 RVA: 0x0009A754 File Offset: 0x00098954
	public void ToggleVisible(bool visible)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._callbackScreen.ActivePopups.Add(this);
			this._isAnimating = true;
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine("AnimateInSmall", 0f);
			}
		}
	}

	// Token: 0x060016B8 RID: 5816 RVA: 0x0009A7DC File Offset: 0x000989DC
	public void ToggleVisible(bool visible, float delay)
	{
		NGUITools.SetActiveChildren(base.gameObject, visible);
		this._currentPosition = base.transform.localPosition;
		if (visible)
		{
			this._isAnimating = true;
			this._callbackScreen.ActivePopups.Add(this);
			if (this._storyPopupInfo._size.ToLower().Equals("large"))
			{
				this.AnimateInBig();
			}
			else
			{
				base.StartCoroutine(this.AnimateInSmall(delay));
			}
		}
	}

	// Token: 0x060016B9 RID: 5817 RVA: 0x0009A85C File Offset: 0x00098A5C
	private void OnSlideBg(EZAnimation anim)
	{
		if (this._flareObject == null)
		{
			global::EB.Debug.LogWarning("StoryPopupUI.OnSlideBg : aborting on null reference detection", new object[0]);
			return;
		}
		NGUITools.SetActive(this._flareObject, true);
		AnimateScale.Do(this._flareObject, EZAnimation.ANIM_MODE.To, new Vector3(this._flareObject.transform.localScale.x * 100f, 0f, this._flareObject.transform.localScale.z), new EZAnimation.Interpolator(EZAnimation.linear), this._flareDuration, this._flareDelay, null, new global::EB.Action<EZAnimation>(this.OnFlare));
		LerpAlphaAnimation component = this._flareObject.GetComponent<LerpAlphaAnimation>();
		component.animationDuration = this._flareDuration;
		component.BeginAnimation();
	}

	// Token: 0x060016BA RID: 5818 RVA: 0x0009A928 File Offset: 0x00098B28
	private void OnFlare(EZAnimation anim)
	{
		if (this._animSmall)
		{
			if (this._FrontBG)
			{
				AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleSmallBg));
			}
		}
		else
		{
			this._portrait.gameObject.SetActive(true);
			UIPanel component = this._portraitObject.GetComponent<UIPanel>();
			if (component != null)
			{
				base.StartCoroutine(this.AnimateMask(component, new Vector4(0f, 0f, 0f, 20f), new Vector4(0f, 0f, 0f, 520f), this._scaleUpDuraton, this._scaleUpDelay));
			}
			AnimateScale.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._startingBgScale, this._origBgScale, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, new global::EB.Action<EZAnimation>(this.OnScaleBigBg));
		}
	}

	// Token: 0x060016BB RID: 5819 RVA: 0x0009AA50 File Offset: 0x00098C50
	private IEnumerator AnimateMask(UIPanel panel, Vector4 startClip, Vector4 endClip, float duration, float delay)
	{
		yield return new WaitForSeconds(delay);
		float time = 0f;
		while (time < duration)
		{
			panel.clipRange = Vector4.Lerp(startClip, endClip, time / duration);
			time += global::UnityEngine.Time.fixedDeltaTime;
			yield return new WaitForFixedUpdate();
		}
		panel.clipRange = endClip;
		yield break;
	}

	// Token: 0x060016BC RID: 5820 RVA: 0x0009AAB0 File Offset: 0x00098CB0
	private void OnScaleSmallBg(EZAnimation anim)
	{
		if (this._StripBG != null)
		{
			Vector3 localPosition = this._StripBG.transform.localPosition;
			this._StripBG.transform.localPosition += Vector3.right * (float)Screen.width;
			NGUITools.SetActive(this._StripBG.gameObject, true);
			AnimatePosition.Do(this._StripBG.gameObject, EZAnimation.ANIM_MODE.FromTo, localPosition + new Vector3(1368f, 0f, 0f), localPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._scaleUpDuraton, this._scaleUpDelay, null, null);
		}
		if (this._portraitObject != null)
		{
			StampAnimation component = this._portraitObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				component.Begin(1f, false);
			}
		}
		this._isAnimating = false;
		if (this._name != null && this._dialogue != null)
		{
			TypewriterEffect typewriterEffect = this._name.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			typewriterEffect = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriterEffect.charsPerSecond = 125;
			if (this._dialogueObject != null)
			{
				NGUITools.SetActive(this._dialogueObject, true);
			}
		}
	}

	// Token: 0x060016BD RID: 5821 RVA: 0x0009AC10 File Offset: 0x00098E10
	private void OnScaleBigBg(EZAnimation anim)
	{
		if (this._thumbnailObject != null && !string.IsNullOrEmpty(this._storyPopupInfo._thumbnailName))
		{
			StampAnimation component = this._thumbnailObject.GetComponent<StampAnimation>();
			if (component != null)
			{
				global::EB.Debug.LogWarning("Start car thumbnail stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component, this._thumbnailStampDelay, this._portraitAudio));
			}
		}
		if (this._name != null)
		{
			StampAnimation component2 = this._name.gameObject.GetComponent<StampAnimation>();
			if (component2 != null)
			{
				global::EB.Debug.LogWarning("Start name stamping", new object[0]);
				base.StartCoroutine(this.StartStamping(component2, this._nameStampDelay, this._portraitAudio));
			}
		}
		base.StartCoroutine(this.StartDialogTyping());
	}

	// Token: 0x060016BE RID: 5822 RVA: 0x0009ACEC File Offset: 0x00098EEC
	private IEnumerator StartStamping(StampAnimation stampAnim, float delay, AudioEvent e)
	{
		yield return new WaitForSeconds(delay);
		this._audioEmitter.Play(e);
		stampAnim.Begin(1f, false);
		yield break;
	}

	// Token: 0x060016BF RID: 5823 RVA: 0x0009AD34 File Offset: 0x00098F34
	private IEnumerator StartDialogTyping()
	{
		this._isAnimating = false;
		yield return new WaitForSeconds(this._dialogueTypingDelay);
		if (this._CurrentRide != null)
		{
			NGUITools.SetActive(this._CurrentRide.gameObject, true);
			TypewriterEffect typewriter = this._CurrentRide.gameObject.AddComponent<TypewriterEffect>();
			typewriter.charsPerSecond = 125;
			yield return new WaitForSeconds(0.1f);
		}
		if (this._dialogue != null)
		{
			NGUITools.SetActive(this._dialogue.gameObject, true);
			TypewriterEffect typewriter2 = this._dialogue.gameObject.AddComponent<TypewriterEffect>();
			typewriter2.charsPerSecond = 125;
			global::EB.Debug.LogWarning("Start typewriter effect", new object[0]);
		}
		yield break;
	}

	// Token: 0x060016C0 RID: 5824 RVA: 0x0009AD50 File Offset: 0x00098F50
	private IEnumerator AnimateInSmall(float delay)
	{
		global::EB.Debug.LogWarning("Start AnimateInSmall", new object[0]);
		this._audioEmitter.Play(this._in);
		this._animSmall = true;
		NGUITools.SetActive(this._dialogueObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._StripBG.gameObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._portraitOutline.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		yield return new WaitForSeconds(0.2f + delay);
		if (this._uiAnchor.enabled)
		{
			this._uiAnchor.enabled = false;
		}
		this._portraitAnchorLeft.GetComponent<UIAnchor>().enabled = false;
		this._portraitAnchorRight.GetComponent<UIAnchor>().enabled = false;
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.2f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
		this._portraitOrigPosition = this._portraitObject.transform.localPosition;
		if (this._currentAnchor == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT)
		{
		}
		this._portrait.color = new Color(1f, 1f, 1f, 1f);
		this._portraitOutline.color = new Color(1f, 1f, 1f, 1f);
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForSeconds(0.2f);
		global::UnityEngine.Debug.LogWarning("End AnimateInSmall");
		yield break;
	}

	// Token: 0x060016C1 RID: 5825 RVA: 0x0009AD7C File Offset: 0x00098F7C
	private void AnimateInBig()
	{
		this._audioEmitter.Play(this._in);
		global::EB.Debug.LogWarning("AnimateInBig", new object[0]);
		this._animSmall = false;
		NGUITools.SetActive(this._dialogue.gameObject, false);
		NGUITools.SetActive(this._CurrentRide.gameObject, false);
		NGUITools.SetActive(this._portrait.gameObject, false);
		NGUITools.SetActive(this._flareObject, false);
		NGUITools.SetActive(this._FrontBG.gameObject, false);
		NGUITools.SetActive(this._name.gameObject, false);
		NGUITools.SetActive(this._thumbnailObject, false);
		this._origBgScale = this._FrontBG.transform.localScale;
		this._startingBgScale = new Vector3(this._origBgScale.x, this._origBgScale.y * 0.1f, this._origBgScale.z);
		this._FrontBG.transform.localScale = this._startingBgScale;
		NGUITools.SetActive(this._FrontBG.gameObject, true);
		this._bgOrigPosition = this._FrontBG.transform.localPosition;
		global::EB.Debug.Log("_bgOriginalPosition is " + this._bgOrigPosition, new object[0]);
		AnimatePosition.Do(this._FrontBG.gameObject, EZAnimation.ANIM_MODE.FromTo, this._bgOrigPosition + new Vector3((float)Screen.width, 0f, 0f), this._bgOrigPosition, new EZAnimation.Interpolator(EZAnimation.linear), this._slideInDuration, this._slideInDelay, null, new global::EB.Action<EZAnimation>(this.OnSlideBg));
	}

	// Token: 0x060016C2 RID: 5826 RVA: 0x0009AF24 File Offset: 0x00099124
	public void AnimateOutBig()
	{
		this._audioEmitter.Play(this._out);
		AnimateScale.Do(base.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(base.transform.localScale.x, 0f, 1f), new EZAnimation.Interpolator(EZAnimation.sinusIn), 0.2f, 0f, null, null);
	}

	// Token: 0x060016C3 RID: 5827 RVA: 0x0000FAC6 File Offset: 0x0000DCC6
	private void LoadPortraitTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupTexturePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060016C4 RID: 5828 RVA: 0x0000FAE5 File Offset: 0x0000DCE5
	private void LoadThumbnailTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this.StoryPopupThumbnailTexturePath, this, new global::EB.Action<Texture2D>(this.OnThumbnailTextureLoaded));
	}

	// Token: 0x060016C5 RID: 5829 RVA: 0x0000FB04 File Offset: 0x0000DD04
	private void ReleaseTextures()
	{
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this.StoryPopupThumbnailTexturePath);
	}

	// Token: 0x060016C6 RID: 5830 RVA: 0x0000FB26 File Offset: 0x0000DD26
	private void OnThumbnailTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._thumbnail.mainTexture = texture;
		}
	}

	// Token: 0x060016C7 RID: 5831 RVA: 0x0000FB40 File Offset: 0x0000DD40
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._portrait.mainTexture = texture;
		}
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x060016C8 RID: 5832 RVA: 0x0000FB5A File Offset: 0x0000DD5A
	private string StoryPopupTexturePath
	{
		get
		{
			return "ui_portraits/" + this._storyPopupInfo._spriteName;
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x060016C9 RID: 5833 RVA: 0x0000FB71 File Offset: 0x0000DD71
	private string StoryPopupThumbnailTexturePath
	{
		get
		{
			return "ui_thumbnails/" + this._storyPopupInfo._thumbnailName;
		}
	}

	// Token: 0x060016CA RID: 5834 RVA: 0x0000FB88 File Offset: 0x0000DD88
	private void OnDestroy()
	{
		this.ReleaseTextures();
	}

	// Token: 0x04001879 RID: 6265
	private StoryPopupItem.STORY_POPUP_ANCHOR_TYPE _currentAnchor;

	// Token: 0x0400187A RID: 6266
	public UILabel _name;

	// Token: 0x0400187B RID: 6267
	public UILabel _dialogue;

	// Token: 0x0400187C RID: 6268
	public UILabel _CurrentRide;

	// Token: 0x0400187D RID: 6269
	public UITexture _portrait;

	// Token: 0x0400187E RID: 6270
	public UISprite _portraitOutline;

	// Token: 0x0400187F RID: 6271
	public GameObject _portraitObject;

	// Token: 0x04001880 RID: 6272
	public GameObject _dialogueObject;

	// Token: 0x04001881 RID: 6273
	public UISprite _FrontBG;

	// Token: 0x04001882 RID: 6274
	public UISprite _StripBG;

	// Token: 0x04001883 RID: 6275
	public GameObject _fader;

	// Token: 0x04001884 RID: 6276
	public UITexture _thumbnail;

	// Token: 0x04001885 RID: 6277
	public GameObject _thumbnailObject;

	// Token: 0x04001886 RID: 6278
	public GameObject _flareObject;

	// Token: 0x04001887 RID: 6279
	public GameObject _portraitAnchorLeft;

	// Token: 0x04001888 RID: 6280
	public GameObject _portraitAnchorRight;

	// Token: 0x04001889 RID: 6281
	private StoryPopupUI _callbackScreen;

	// Token: 0x0400188A RID: 6282
	private StoryPopupItem.StoryPopupInfo _storyPopupInfo;

	// Token: 0x0400188B RID: 6283
	private UIAnchor _uiAnchor;

	// Token: 0x0400188C RID: 6284
	private Vector2 _originalAnchorOffset;

	// Token: 0x0400188D RID: 6285
	private Vector3 _dialogueBGOrigScale;

	// Token: 0x0400188E RID: 6286
	private Vector3 _portraitOrigPosition;

	// Token: 0x0400188F RID: 6287
	private Vector3 _bgOrigPosition;

	// Token: 0x04001890 RID: 6288
	private Vector3 _currentPosition;

	// Token: 0x04001891 RID: 6289
	public bool HasMovedToPosition;

	// Token: 0x04001892 RID: 6290
	public bool AfterBigItem;

	// Token: 0x04001893 RID: 6291
	private Vector3 _origBgScale;

	// Token: 0x04001894 RID: 6292
	private Vector3 _startingBgScale;

	// Token: 0x04001895 RID: 6293
	private bool _animSmall;

	// Token: 0x04001896 RID: 6294
	public float _slideInDuration = 0.3f;

	// Token: 0x04001897 RID: 6295
	public float _slideInDelay;

	// Token: 0x04001898 RID: 6296
	public float _flareDuration = 0.75f;

	// Token: 0x04001899 RID: 6297
	public float _flareDelay;

	// Token: 0x0400189A RID: 6298
	public float _scaleUpDuraton = 0.3f;

	// Token: 0x0400189B RID: 6299
	public float _scaleUpDelay;

	// Token: 0x0400189C RID: 6300
	public float _thumbnailStampDelay = 1f;

	// Token: 0x0400189D RID: 6301
	public float _nameStampDelay;

	// Token: 0x0400189E RID: 6302
	public float _dialogueTypingDelay = 1.5f;

	// Token: 0x0400189F RID: 6303
	public AudioEvent _in;

	// Token: 0x040018A0 RID: 6304
	public AudioEvent _whooshIn;

	// Token: 0x040018A1 RID: 6305
	public AudioEvent _out;

	// Token: 0x040018A2 RID: 6306
	public AudioEvent _portraitAudio;

	// Token: 0x040018A3 RID: 6307
	public AudioEvent _nameAudio;

	// Token: 0x040018A4 RID: 6308
	private AudioEmitter _audioEmitter;

	// Token: 0x040018A5 RID: 6309
	public bool _isAnimating;

	// Token: 0x0200035C RID: 860
	public struct StoryPopupInfo
	{
		// Token: 0x040018A6 RID: 6310
		public string _spriteName;

		// Token: 0x040018A7 RID: 6311
		public string _text;

		// Token: 0x040018A8 RID: 6312
		public string _size;

		// Token: 0x040018A9 RID: 6313
		public string _name;

		// Token: 0x040018AA RID: 6314
		public string _thumbnailName;

		// Token: 0x040018AB RID: 6315
		public GameObject _callBackGameObj;
	}

	// Token: 0x0200035D RID: 861
	public enum STORY_POPUP_ANCHOR_TYPE
	{
		// Token: 0x040018AD RID: 6317
		LEFT,
		// Token: 0x040018AE RID: 6318
		RIGHT
	}
}
