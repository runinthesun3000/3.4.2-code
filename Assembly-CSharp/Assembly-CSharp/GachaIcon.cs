using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200028F RID: 655
public class GachaIcon : MonoBehaviour
{
	// Token: 0x06001075 RID: 4213 RVA: 0x000691BC File Offset: 0x000673BC
	public void DisplayIcons(string group, List<GachaIcon.Icon> icons, GachaIcon.Type type)
	{
		this.displayIcons = icons;
		this.resetAnimations = true;
		Coroutines.NextFrame(SafeAction.Wrap(this, delegate
		{
			this.resetAnimations = false;
			int stillLoading = icons.Count;
			this.ReleaseTextures();
			Coroutines.NextFrame(SafeAction.Wrap(this, delegate
			{
				this.textures = new Dictionary<string, Texture2D>();
				for (int i = 0; i < icons.Count; i++)
				{
					string path = icons[i].iconPath;
					if (this.textures.ContainsKey(path))
					{
						stillLoading--;
						if (stillLoading < 1)
						{
							NGUITools.SetActive(this.textureAnimContainer, true);
							this.StartCoroutine(this.AnimateIcons(type));
						}
					}
					else
					{
						this.textures[path] = null;
						TexturePoolManager.Instance.LoadTexture(path, this, SafeAction.Wrap<Texture2D>(this, delegate(Texture2D t)
						{
							stillLoading--;
							this.textures[path] = t;
							if (stillLoading < 1)
							{
								NGUITools.SetActive(this.textureAnimContainer, true);
								this.StartCoroutine(this.AnimateIcons(type));
							}
						}));
					}
				}
			}));
		}));
	}

	// Token: 0x06001076 RID: 4214 RVA: 0x0000C6BE File Offset: 0x0000A8BE
	public void SetIconTint(Color c)
	{
		this.icon.color = c;
	}

	// Token: 0x06001077 RID: 4215 RVA: 0x0000C6CC File Offset: 0x0000A8CC
	public void SetNameColors(Color car, Color other)
	{
		this.carNameColor = car;
		this.otherNameColor = other;
	}

	// Token: 0x06001078 RID: 4216 RVA: 0x00069210 File Offset: 0x00067410
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		this.icon = Util.FindComponent<UITexture>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "TextureCar");
		this.carIcon = Util.FindComponent<UITexture>(objectExactMatch2);
		this.carOnlyElements = new List<GameObject>();
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "0 - Underlay"));
		this.carOnlyElements.Add(Util.GetObjectExactMatch(base.gameObject, "2 - Overlay"));
		this.textureAnimContainer = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		this.iconAnim = Util.FindComponent<Animation>(this.textureAnimContainer);
		this.audioEmitter = Util.FindComponent<AudioEmitter>(base.gameObject);
		this.carNameLabel = Util.GetObjectExactMatch(base.gameObject, "GachaCarNameLabel").GetComponent<UILabel>();
		this.otherLabel = Util.GetObjectExactMatch(base.gameObject, "GachaOtherNameLabel").GetComponent<UILabel>();
		this.carNameLabel.text = string.Empty;
		this.carNameLabel.alpha = 0f;
		this.otherLabel.text = string.Empty;
		this.otherLabel.alpha = 0f;
		NGUITools.SetActive(this.textureAnimContainer, false);
	}

	// Token: 0x06001079 RID: 4217 RVA: 0x0000C6DC File Offset: 0x0000A8DC
	private void OnDestroy()
	{
		base.StopAllCoroutines();
		this.ReleaseTextures();
		this.forceExit = true;
	}

	// Token: 0x0600107A RID: 4218 RVA: 0x00069354 File Offset: 0x00067554
	private IEnumerator AnimateIcons(GachaIcon.Type type)
	{
		int iconIdx = 0;
		while (iconIdx < this.displayIcons.Count && !this.forceExit && !this.resetAnimations)
		{
			if (type == GachaIcon.Type.Attractor && this.displayIcons[iconIdx].isCar)
			{
				GachaUI gachaUI = Util.FindComponent<GachaUI>(ScreenManager.Instance.FindScreen("GachaUI").gameObject);
				gachaUI.UpdatePILabels(this.displayIcons[iconIdx].iconPath);
			}
			if (this.forceExit)
			{
				yield break;
			}
			bool isCar = this.displayIcons[iconIdx].isCar;
			NGUITools.SetActive(this.icon.gameObject, !isCar);
			NGUITools.SetActive(this.carIcon.gameObject, isCar);
			foreach (GameObject go in this.carOnlyElements)
			{
				NGUITools.SetActive(go, isCar);
			}
			if (this.displayIcons[iconIdx].isElite)
			{
				TexturePoolManager.Instance.LoadTexture("ui_misc/Elite_badge", this, new global::EB.Action<Texture2D>(this.OnEliteIconLoaded));
			}
			else if (isCar)
			{
				TexturePoolManager.Instance.LoadTexture("ui_gacha/car_keys", this, new global::EB.Action<Texture2D>(this.OnCarKeysLoaded));
			}
			this.carNameLabel.color = this.carNameColor;
			this.otherLabel.color = this.otherNameColor;
			string path = this.displayIcons[iconIdx].iconPath;
			if (this.textures.ContainsKey(path))
			{
				Texture2D tex = this.textures[path];
				this.icon.mainTexture = tex;
				this.carIcon.mainTexture = tex;
			}
			if (this.carNameLabel.text != null)
			{
				this.carNameLabel.text = string.Empty;
			}
			if (this.otherLabel.text != null)
			{
				this.otherLabel.text = string.Empty;
			}
			if (isCar && this.carNameLabel != null)
			{
				this.carNameLabel.text = this.displayIcons[iconIdx].name;
			}
			else if (this.otherLabel != null)
			{
				this.otherLabel.text = this.displayIcons[iconIdx].name;
			}
			if (isCar && path.EndsWith("_large"))
			{
				this.icon.transform.localScale = new Vector3(256f, 128f, 1f);
				this.carIcon.transform.localScale = this.icon.transform.localScale;
			}
			else
			{
				this.icon.MakePixelPerfect();
				this.carIcon.MakePixelPerfect();
			}
			if (this.playTickSounds)
			{
				this.audioEmitter.Play(this.tickAudioEvent);
			}
			if (this.iconAnim == null)
			{
				yield break;
			}
			float fadeSpeed = 1f / this.displayIcons[iconIdx].fadeTime;
			if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
			{
				this.iconAnim.Play("IconAnimIn");
				this.iconAnim["IconAnimIn"].normalizedSpeed = fadeSpeed;
			}
			else if (type == GachaIcon.Type.Scroller)
			{
				this.iconAnim.Play("IconAnimIn2");
				this.iconAnim["IconAnimIn2"].normalizedSpeed = fadeSpeed;
			}
			while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
			{
				this.icon.alpha = this.icon.alpha + 0.01f;
				this.carIcon.alpha = this.carIcon.alpha + 0.01f;
				if (this.carNameLabel != null)
				{
					this.carNameLabel.alpha = this.icon.alpha;
				}
				if (this.otherLabel != null)
				{
					this.otherLabel.alpha = this.icon.alpha;
				}
				yield return null;
			}
			float t = 0f;
			float maxT = 0f;
			if (this.displayIcons != null && this.displayIcons.Count > iconIdx)
			{
				maxT = this.displayIcons[iconIdx].displayTime;
			}
			while (maxT > 0f && t < maxT && !this.forceExit && !this.resetAnimations)
			{
				if (!this.paused)
				{
					t += global::UnityEngine.Time.deltaTime;
				}
				yield return null;
			}
			if (iconIdx < this.displayIcons.Count - 1 || this.fadeOutLast)
			{
				if (this.iconAnim == null)
				{
					yield break;
				}
				if (type == GachaIcon.Type.Spinner || type == GachaIcon.Type.Attractor)
				{
					this.iconAnim.Play("IconAnimOut");
					this.iconAnim["IconAnimOut"].normalizedSpeed = fadeSpeed;
				}
				else if (type == GachaIcon.Type.Scroller)
				{
					this.iconAnim.Play("IconAnimOut2");
					this.iconAnim["IconAnimOut2"].normalizedSpeed = fadeSpeed;
				}
				while (this.iconAnim.isPlaying && !this.forceExit && !this.resetAnimations)
				{
					this.icon.alpha = this.icon.alpha - 0.01f;
					this.carIcon.alpha = this.icon.alpha;
					if (this.carNameLabel != null)
					{
						this.carNameLabel.alpha = this.icon.alpha;
					}
					if (this.otherLabel != null)
					{
						this.otherLabel.alpha = this.icon.alpha;
					}
					yield return null;
				}
			}
			iconIdx++;
		}
		if (!this.forceExit && !this.resetAnimations && this.animationCompleteCb != null)
		{
			this.animationCompleteCb();
		}
		yield break;
	}

	// Token: 0x0600107B RID: 4219 RVA: 0x00069380 File Offset: 0x00067580
	private void OnEliteIconLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_misc/Elite_badge"] = texture;
			component.gameObject.transform.localScale = new Vector3(65f, 65f, 1f);
		}
	}

	// Token: 0x0600107C RID: 4220 RVA: 0x000693EC File Offset: 0x000675EC
	private void OnCarKeysLoaded(Texture2D texture)
	{
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "CarKeys").GetComponent<UITexture>();
		if (texture != null)
		{
			component.mainTexture = texture;
			this.textures["ui_gacha/car_keys"] = texture;
			component.gameObject.transform.localScale = new Vector3(40f, 80f, 1f);
		}
	}

	// Token: 0x0600107D RID: 4221 RVA: 0x00069458 File Offset: 0x00067658
	private void ReleaseTextures()
	{
		if (this.textures == null)
		{
			return;
		}
		foreach (KeyValuePair<string, Texture2D> keyValuePair in this.textures)
		{
			TexturePoolManager.Instance.ReleaseTexture(keyValuePair.Key);
		}
		this.textures = null;
	}

	// Token: 0x0400115A RID: 4442
	public AudioEvent tickAudioEvent;

	// Token: 0x0400115B RID: 4443
	public bool forceExit;

	// Token: 0x0400115C RID: 4444
	public bool playTickSounds = true;

	// Token: 0x0400115D RID: 4445
	public bool fadeOutLast;

	// Token: 0x0400115E RID: 4446
	public bool paused;

	// Token: 0x0400115F RID: 4447
	public global::EB.Action animationCompleteCb;

	// Token: 0x04001160 RID: 4448
	private UITexture icon;

	// Token: 0x04001161 RID: 4449
	private UITexture carIcon;

	// Token: 0x04001162 RID: 4450
	private Animation iconAnim;

	// Token: 0x04001163 RID: 4451
	private Animation descriptionTextAnim;

	// Token: 0x04001164 RID: 4452
	private List<GachaIcon.Icon> displayIcons;

	// Token: 0x04001165 RID: 4453
	private Dictionary<string, Texture2D> textures;

	// Token: 0x04001166 RID: 4454
	private AudioEmitter audioEmitter;

	// Token: 0x04001167 RID: 4455
	private bool resetAnimations;

	// Token: 0x04001168 RID: 4456
	private List<GameObject> carOnlyElements;

	// Token: 0x04001169 RID: 4457
	private UILabel carNameLabel;

	// Token: 0x0400116A RID: 4458
	private UILabel otherLabel;

	// Token: 0x0400116B RID: 4459
	private Color carNameColor;

	// Token: 0x0400116C RID: 4460
	private Color otherNameColor;

	// Token: 0x0400116D RID: 4461
	private GameObject textureAnimContainer;

	// Token: 0x02000290 RID: 656
	public class Icon
	{
		// Token: 0x0600107E RID: 4222 RVA: 0x0000C6F1 File Offset: 0x0000A8F1
		public Icon(string path, float duration, float fadeTime, string name, bool isCar, bool isElite = false)
		{
			this.iconPath = path;
			this.displayTime = duration;
			this.fadeTime = fadeTime;
			this.name = name;
			this.isCar = isCar;
			this.isElite = isElite;
		}

		// Token: 0x0400116E RID: 4462
		public string iconPath;

		// Token: 0x0400116F RID: 4463
		public float displayTime;

		// Token: 0x04001170 RID: 4464
		public float fadeTime;

		// Token: 0x04001171 RID: 4465
		public string name;

		// Token: 0x04001172 RID: 4466
		public bool isCar;

		// Token: 0x04001173 RID: 4467
		public bool isElite;
	}

	// Token: 0x02000291 RID: 657
	public enum Type
	{
		// Token: 0x04001175 RID: 4469
		Scroller,
		// Token: 0x04001176 RID: 4470
		Spinner,
		// Token: 0x04001177 RID: 4471
		Attractor
	}
}
