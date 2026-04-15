using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200027D RID: 637
[AddComponentMenu("NGUI/Internal/Localization")]
public class Localization : MonoBehaviour
{
	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06001010 RID: 4112 RVA: 0x0004A7F4 File Offset: 0x000489F4
	public static Localization instance
	{
		get
		{
			if (Localization.mInstance == null)
			{
				Localization.mInstance = global::UnityEngine.Object.FindObjectOfType(typeof(Localization)) as Localization;
				if (Localization.mInstance == null)
				{
					GameObject gameObject = new GameObject("_Localization");
					global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
					Localization.mInstance = gameObject.AddComponent<Localization>();
				}
			}
			return Localization.mInstance;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06001011 RID: 4113 RVA: 0x0000F511 File Offset: 0x0000D711
	// (set) Token: 0x06001012 RID: 4114 RVA: 0x0004A85C File Offset: 0x00048A5C
	public string currentLanguage
	{
		get
		{
			return this.mLanguage;
		}
		set
		{
			if (this.mLanguage != value)
			{
				this.startingLanguage = value;
				if (!string.IsNullOrEmpty(value))
				{
					if (this.languages != null)
					{
						int i = 0;
						int num = this.languages.Length;
						while (i < num)
						{
							TextAsset textAsset = this.languages[i];
							if (textAsset != null && textAsset.name == value)
							{
								this.Load(textAsset);
								return;
							}
							i++;
						}
					}
					TextAsset textAsset2 = Resources.Load(value, typeof(TextAsset)) as TextAsset;
					if (textAsset2 != null)
					{
						this.Load(textAsset2);
						return;
					}
				}
				this.mDictionary.Clear();
				PlayerPrefs.DeleteKey("Language");
			}
		}
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x0004A920 File Offset: 0x00048B20
	private void Awake()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
			global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			this.currentLanguage = PlayerPrefs.GetString("Language", this.startingLanguage);
			if (string.IsNullOrEmpty(this.mLanguage) && this.languages != null && this.languages.Length > 0)
			{
				this.currentLanguage = this.languages[0].name;
			}
		}
		else
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x0000F519 File Offset: 0x0000D719
	private void OnEnable()
	{
		if (Localization.mInstance == null)
		{
			Localization.mInstance = this;
		}
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x0000F531 File Offset: 0x0000D731
	private void OnDestroy()
	{
		if (Localization.mInstance == this)
		{
			Localization.mInstance = null;
		}
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x0004A9B0 File Offset: 0x00048BB0
	private void Load(TextAsset asset)
	{
		this.mLanguage = asset.name;
		PlayerPrefs.SetString("Language", this.mLanguage);
		ByteReader byteReader = new ByteReader(asset);
		this.mDictionary = byteReader.ReadDictionary();
		UIRoot.Broadcast("OnLocalize", this);
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x0004A9F8 File Offset: 0x00048BF8
	public string Get(string key)
	{
		string text;
		if (this.mDictionary.TryGetValue(key + " Mobile", out text))
		{
			return text;
		}
		return (!this.mDictionary.TryGetValue(key, out text)) ? key : text;
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x0000F549 File Offset: 0x0000D749
	public static string Localize(string key)
	{
		return (!(Localization.instance != null)) ? key : Localization.instance.Get(key);
	}

	// Token: 0x04000B69 RID: 2921
	private static Localization mInstance;

	// Token: 0x04000B6A RID: 2922
	public string startingLanguage = "English";

	// Token: 0x04000B6B RID: 2923
	public TextAsset[] languages;

	// Token: 0x04000B6C RID: 2924
	private Dictionary<string, string> mDictionary = new Dictionary<string, string>();

	// Token: 0x04000B6D RID: 2925
	private string mLanguage;
}
