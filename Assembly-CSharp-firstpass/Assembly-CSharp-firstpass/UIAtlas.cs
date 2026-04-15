using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002A8 RID: 680
[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	// Token: 0x1700024F RID: 591
	// (get) Token: 0x06001152 RID: 4434 RVA: 0x00010463 File Offset: 0x0000E663
	// (set) Token: 0x06001153 RID: 4435 RVA: 0x0004F8B8 File Offset: 0x0004DAB8
	public Material spriteMaterial
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.material : this.mReplacement.spriteMaterial;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteMaterial = value;
			}
			else if (this.material == null)
			{
				this.mPMA = 0;
				this.material = value;
			}
			else
			{
				this.MarkAsDirty();
				this.mPMA = -1;
				this.material = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x06001154 RID: 4436 RVA: 0x0004F928 File Offset: 0x0004DB28
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.premultipliedAlpha;
			}
			if (this.mPMA == -1)
			{
				Material spriteMaterial = this.spriteMaterial;
				this.mPMA = ((!(spriteMaterial != null) || !(spriteMaterial.shader != null) || !spriteMaterial.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x06001155 RID: 4437 RVA: 0x0001048C File Offset: 0x0000E68C
	// (set) Token: 0x06001156 RID: 4438 RVA: 0x000104B5 File Offset: 0x0000E6B5
	public List<UIAtlas.Sprite> spriteList
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.sprites : this.mReplacement.spriteList;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteList = value;
			}
			else
			{
				this.sprites = value;
			}
		}
	}

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x06001157 RID: 4439 RVA: 0x0004F9B4 File Offset: 0x0004DBB4
	public Texture texture
	{
		get
		{
			return (!(this.mReplacement != null)) ? ((!(this.material != null)) ? null : this.material.mainTexture) : this.mReplacement.texture;
		}
	}

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x06001158 RID: 4440 RVA: 0x000104E0 File Offset: 0x0000E6E0
	// (set) Token: 0x06001159 RID: 4441 RVA: 0x0004FA04 File Offset: 0x0004DC04
	public UIAtlas.Coordinates coordinates
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mCoordinates : this.mReplacement.coordinates;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.coordinates = value;
			}
			else if (this.mCoordinates != value)
			{
				if (this.material == null || this.material.mainTexture == null)
				{
					Debug.LogError("Can't switch coordinates until the atlas material has a valid texture");
					return;
				}
				this.mCoordinates = value;
				Texture mainTexture = this.material.mainTexture;
				int i = 0;
				int count = this.sprites.Count;
				while (i < count)
				{
					UIAtlas.Sprite sprite = this.sprites[i];
					if (this.mCoordinates == UIAtlas.Coordinates.TexCoords)
					{
						sprite.outer = NGUIMath.ConvertToTexCoords(sprite.outer, mainTexture.width, mainTexture.height);
						sprite.inner = NGUIMath.ConvertToTexCoords(sprite.inner, mainTexture.width, mainTexture.height);
					}
					else
					{
						sprite.outer = NGUIMath.ConvertToPixels(sprite.outer, mainTexture.width, mainTexture.height, true);
						sprite.inner = NGUIMath.ConvertToPixels(sprite.inner, mainTexture.width, mainTexture.height, true);
					}
					i++;
				}
			}
		}
	}

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x0600115A RID: 4442 RVA: 0x00010509 File Offset: 0x0000E709
	// (set) Token: 0x0600115B RID: 4443 RVA: 0x0004FB38 File Offset: 0x0004DD38
	public float pixelSize
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mPixelSize : this.mReplacement.pixelSize;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.pixelSize = value;
			}
			else
			{
				float num = Mathf.Clamp(value, 0.25f, 4f);
				if (this.mPixelSize != num)
				{
					this.mPixelSize = num;
					this.MarkAsDirty();
				}
			}
		}
	}

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x0600115C RID: 4444 RVA: 0x00010532 File Offset: 0x0000E732
	// (set) Token: 0x0600115D RID: 4445 RVA: 0x0004FB94 File Offset: 0x0004DD94
	public UIAtlas replacement
	{
		get
		{
			return this.mReplacement;
		}
		set
		{
			UIAtlas uiatlas = value;
			if (uiatlas == this)
			{
				uiatlas = null;
			}
			if (this.mReplacement != uiatlas)
			{
				if (uiatlas != null && uiatlas.replacement == this)
				{
					uiatlas.replacement = null;
				}
				if (this.mReplacement != null)
				{
					this.MarkAsDirty();
				}
				this.mReplacement = uiatlas;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x0600115E RID: 4446 RVA: 0x0004FC0C File Offset: 0x0004DE0C
	public UIAtlas.Sprite GetSprite(string name)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetSprite(name);
		}
		if (!string.IsNullOrEmpty(name))
		{
			int i = 0;
			int count = this.sprites.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = this.sprites[i];
				if (!string.IsNullOrEmpty(sprite.name) && name == sprite.name)
				{
					return sprite;
				}
				i++;
			}
		}
		else
		{
			Debug.LogWarning("Expected a valid name, found nothing");
		}
		return null;
	}

	// Token: 0x0600115F RID: 4447 RVA: 0x0001053A File Offset: 0x0000E73A
	private static int CompareString(string a, string b)
	{
		return a.CompareTo(b);
	}

	// Token: 0x06001160 RID: 4448 RVA: 0x0004FCA0 File Offset: 0x0004DEA0
	public BetterList<string> GetListOfSprites()
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name))
			{
				betterList.Add(sprite.name);
			}
			i++;
		}
		return betterList;
	}

	// Token: 0x06001161 RID: 4449 RVA: 0x0004FD20 File Offset: 0x0004DF20
	public BetterList<string> GetListOfSprites(string match)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites(match);
		}
		if (string.IsNullOrEmpty(match))
		{
			return this.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name) && string.Equals(match, sprite.name, StringComparison.OrdinalIgnoreCase))
			{
				betterList.Add(sprite.name);
				return betterList;
			}
			i++;
		}
		string[] array = match.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].ToLower();
		}
		int k = 0;
		int count2 = this.sprites.Count;
		while (k < count2)
		{
			UIAtlas.Sprite sprite2 = this.sprites[k];
			if (sprite2 != null && !string.IsNullOrEmpty(sprite2.name))
			{
				string text = sprite2.name.ToLower();
				int num = 0;
				for (int l = 0; l < array.Length; l++)
				{
					if (text.Contains(array[l]))
					{
						num++;
					}
				}
				if (num == array.Length)
				{
					betterList.Add(sprite2.name);
				}
			}
			k++;
		}
		return betterList;
	}

	// Token: 0x06001162 RID: 4450 RVA: 0x0004FEA8 File Offset: 0x0004E0A8
	private bool References(UIAtlas atlas)
	{
		return !(atlas == null) && (atlas == this || (this.mReplacement != null && this.mReplacement.References(atlas)));
	}

	// Token: 0x06001163 RID: 4451 RVA: 0x00010543 File Offset: 0x0000E743
	public static bool CheckIfRelated(UIAtlas a, UIAtlas b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x06001164 RID: 4452 RVA: 0x0004FEF4 File Offset: 0x0004E0F4
	public void MarkAsDirty()
	{
		if (this.mReplacement != null)
		{
			this.mReplacement.MarkAsDirty();
		}
		UISprite[] array = NGUITools.FindActive<UISprite>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UISprite uisprite = array[i];
			if (UIAtlas.CheckIfRelated(this, uisprite.atlas))
			{
				UIAtlas atlas = uisprite.atlas;
				uisprite.atlas = null;
				uisprite.atlas = atlas;
			}
			i++;
		}
		UIFont[] array2 = Resources.FindObjectsOfTypeAll(typeof(UIFont)) as UIFont[];
		int j = 0;
		int num2 = array2.Length;
		while (j < num2)
		{
			UIFont uifont = array2[j];
			if (UIAtlas.CheckIfRelated(this, uifont.atlas))
			{
				UIAtlas atlas2 = uifont.atlas;
				uifont.atlas = null;
				uifont.atlas = atlas2;
			}
			j++;
		}
		UILabel[] array3 = NGUITools.FindActive<UILabel>();
		int k = 0;
		int num3 = array3.Length;
		while (k < num3)
		{
			UILabel uilabel = array3[k];
			if (uilabel.font != null && uilabel.font is UIFont && UIAtlas.CheckIfRelated(this, ((UIFont)uilabel.font).atlas))
			{
				UIFont uifont2 = (UIFont)uilabel.font;
				uilabel.font = null;
				uilabel.font = uifont2;
			}
			k++;
		}
	}

	// Token: 0x04000C3F RID: 3135
	[SerializeField]
	[HideInInspector]
	private Material material;

	// Token: 0x04000C40 RID: 3136
	[HideInInspector]
	[SerializeField]
	private List<UIAtlas.Sprite> sprites = new List<UIAtlas.Sprite>();

	// Token: 0x04000C41 RID: 3137
	[HideInInspector]
	[SerializeField]
	private UIAtlas.Coordinates mCoordinates;

	// Token: 0x04000C42 RID: 3138
	[HideInInspector]
	[SerializeField]
	private float mPixelSize = 1f;

	// Token: 0x04000C43 RID: 3139
	[HideInInspector]
	[SerializeField]
	private UIAtlas mReplacement;

	// Token: 0x04000C44 RID: 3140
	private int mPMA = -1;

	// Token: 0x020002A9 RID: 681
	[Serializable]
	public class Sprite
	{
		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x000500B0 File Offset: 0x0004E2B0
		public bool hasPadding
		{
			get
			{
				return this.paddingLeft != 0f || this.paddingRight != 0f || this.paddingTop != 0f || this.paddingBottom != 0f;
			}
		}

		// Token: 0x04000C45 RID: 3141
		public string name = "Unity Bug";

		// Token: 0x04000C46 RID: 3142
		public Rect outer = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000C47 RID: 3143
		public Rect inner = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000C48 RID: 3144
		public bool rotated;

		// Token: 0x04000C49 RID: 3145
		public float paddingLeft;

		// Token: 0x04000C4A RID: 3146
		public float paddingRight;

		// Token: 0x04000C4B RID: 3147
		public float paddingTop;

		// Token: 0x04000C4C RID: 3148
		public float paddingBottom;
	}

	// Token: 0x020002AA RID: 682
	public enum Coordinates
	{
		// Token: 0x04000C4E RID: 3150
		Pixels,
		// Token: 0x04000C4F RID: 3151
		TexCoords
	}
}
