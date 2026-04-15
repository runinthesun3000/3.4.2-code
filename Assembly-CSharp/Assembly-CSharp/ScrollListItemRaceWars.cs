using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020003C8 RID: 968
public class ScrollListItemRaceWars : MonoBehaviour
{
	// Token: 0x060019A3 RID: 6563 RVA: 0x000AB42C File Offset: 0x000A962C
	private void Awake()
	{
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._uiCallback = base.gameObject.GetComponent<UICallback>();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "eliteCarTexture"));
		this._frameTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "frameTexture"));
		this._carTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "carTexture"));
		this._bonusIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Bonus_Icon"));
		this._piLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "PI_Label"));
		this._dragIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drag_Icon"));
		this._driftIcon = Util.FindComponent<UISprite>(Util.GetObjectExactMatch(base.gameObject, "Drift_Icon"));
		this._dragContents = Util.FindComponent<UIDragPanelContents>(base.gameObject);
		UIPanel component = base.gameObject.GetComponent<UIPanel>();
		if (component != null)
		{
			global::UnityEngine.Object.Destroy(component);
		}
		base.transform.localScale = new Vector3(this.imageDimensions.x, this.imageDimensions.y, 1f);
		this._boxCollider.size = this.imageDimensions;
		this._frameTexturePath = "ui_misc/Racewars_car_frame";
		TexturePoolManager.Instance.LoadTexture(this._frameTexturePath, this, new global::EB.Action<Texture2D>(this.OnFrameTexureLoaded));
		this._eliteBadgeTexturePath = "ui_misc/Elite_badge";
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x000AB5BC File Offset: 0x000A97BC
	private void Start()
	{
		this.parentScreen = ScreenManager.Instance.FindScreen("RaceWarsChallengePopupUI").gameObject.GetComponent<RaceWarsChallengePopupUI>();
		this.SetClickedCallback();
		if (this._piLabel != null)
		{
			this._piLabel.text = this._myPI.ToString();
		}
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x000AB618 File Offset: 0x000A9818
	public void ToggleIcons()
	{
		if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.OPPONENT && this._opponentInfo != null)
		{
			if (this._opponentInfo.doubleNOS)
			{
				NGUITools.SetActive(this._bonusIcon.gameObject, true);
			}
			if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRAG)
			{
				NGUITools.SetActive(this._dragIcon.gameObject, true);
			}
			else if (this._opponentInfo.raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				NGUITools.SetActive(this._driftIcon.gameObject, true);
			}
		}
	}

	// Token: 0x170003F5 RID: 1013
	// (get) Token: 0x060019A6 RID: 6566 RVA: 0x000AB6A4 File Offset: 0x000A98A4
	public Vector2 Size
	{
		get
		{
			return new Vector2(this._boxCollider.size.x, this._boxCollider.size.y);
		}
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x000112C8 File Offset: 0x0000F4C8
	public void SetParameters(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName)
	{
		this._myType = carType;
		this._userTexturePath = userTexturePath;
		this._stockTexturePath = "ui_thumbnails/" + textureName;
		NGUITools.SetActive(this._eliteBadgeTexture.gameObject, false);
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x000AB6DC File Offset: 0x000A98DC
	public void LoadTextures()
	{
		this._eliteTexturePath = "ui_elite_thumbnails/" + this._myCarRecord.recipe.Name;
		if (this._myCarRecord.recipe.IsEliteCar())
		{
			TexturePoolManager.Instance.LoadTexture(this._eliteTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteCarTextureLoaded));
			if (this._myCarRecord.recipe.IsCurrentlyElite())
			{
				NGUITools.SetActive(this._eliteBadgeTexture.gameObject, true);
				TexturePoolManager.Instance.LoadTexture(this._eliteBadgeTexturePath, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTexureLoaded));
			}
		}
		else if (this._myType == ScrollListItemRaceWars.ITEM_TYPE.MYCAR)
		{
			TexturePoolManager.Instance.LoadTexture(this._userTexturePath, this, new global::EB.Action<Texture2D>(this.OnUserTextureLoaded));
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x000112FA File Offset: 0x0000F4FA
	private void SetClickedCallback()
	{
		if (this._uiCallback != null)
		{
			this._uiCallback.Target = this.parentScreen;
			this._uiCallback.Method = "OnCarClicked";
		}
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x0001132E File Offset: 0x0000F52E
	private void OnDrag(Vector2 delta)
	{
		this._dragging = true;
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x00011337 File Offset: 0x0000F537
	private void OnPress(bool down)
	{
		if (!down && this._dragging)
		{
			this._dragging = false;
			this.parentScreen.SendMessage("OnDrag");
		}
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x00011361 File Offset: 0x0000F561
	private void OnFrameTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._frameTexture.mainTexture = texture;
			this._frameTexture.MakePixelPerfect();
			this._loadedTextures.Add(this._frameTexturePath);
		}
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x000AB7D0 File Offset: 0x000A99D0
	private void OnEliteCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._eliteTexturePath);
		}
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x00011397 File Offset: 0x0000F597
	private void OnEliteBadgeTexureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._loadedTextures.Add(this._eliteBadgeTexturePath);
		}
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x000AB828 File Offset: 0x000A9A28
	private void OnUserTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._userTexturePath);
		}
		else
		{
			TexturePoolManager.Instance.LoadTexture(this._stockTexturePath, this, new global::EB.Action<Texture2D>(this.OnStockTextureLoaded));
		}
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x000AB898 File Offset: 0x000A9A98
	private void OnStockTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._carTexture.mainTexture = texture;
			this._carTexture.MakePixelPerfect();
			this._carTexture.GetComponent<TextureFade>().SetTexture(this._carTexture);
			this._loadedTextures.Add(this._stockTexturePath);
		}
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x000AB8F0 File Offset: 0x000A9AF0
	private void OnDestroy()
	{
		foreach (string text in this._loadedTextures)
		{
			TexturePoolManager.Instance.ReleaseTexture(text);
		}
	}

	// Token: 0x04001C0A RID: 7178
	private BoxCollider _boxCollider;

	// Token: 0x04001C0B RID: 7179
	private UICallback _uiCallback;

	// Token: 0x04001C0C RID: 7180
	private UITexture _carTexture;

	// Token: 0x04001C0D RID: 7181
	private UITexture _difficultyIcon;

	// Token: 0x04001C0E RID: 7182
	private UITexture _frameTexture;

	// Token: 0x04001C0F RID: 7183
	private UITexture _eliteBadgeTexture;

	// Token: 0x04001C10 RID: 7184
	private UILabel _piLabel;

	// Token: 0x04001C11 RID: 7185
	private UIDragPanelContents _dragContents;

	// Token: 0x04001C12 RID: 7186
	private UISprite _dragIcon;

	// Token: 0x04001C13 RID: 7187
	private UISprite _driftIcon;

	// Token: 0x04001C14 RID: 7188
	private UISprite _bonusIcon;

	// Token: 0x04001C15 RID: 7189
	private Vector2 imageDimensions = new Vector2(256f, 128f);

	// Token: 0x04001C16 RID: 7190
	private string _frameTexturePath;

	// Token: 0x04001C17 RID: 7191
	private string _userTexturePath;

	// Token: 0x04001C18 RID: 7192
	private string _stockTexturePath;

	// Token: 0x04001C19 RID: 7193
	private string _eliteTexturePath;

	// Token: 0x04001C1A RID: 7194
	private string _eliteBadgeTexturePath;

	// Token: 0x04001C1B RID: 7195
	public int _myPI;

	// Token: 0x04001C1C RID: 7196
	public int _myIndex;

	// Token: 0x04001C1D RID: 7197
	public string _myName = string.Empty;

	// Token: 0x04001C1E RID: 7198
	public CarManager.CarRecord _myCarRecord;

	// Token: 0x04001C1F RID: 7199
	public RaceWarsManager.RaceWarsOpponent _opponentInfo;

	// Token: 0x04001C20 RID: 7200
	public ScrollListItemRaceWars.ITEM_TYPE _myType;

	// Token: 0x04001C21 RID: 7201
	private RaceWarsChallengePopupUI parentScreen;

	// Token: 0x04001C22 RID: 7202
	private bool _dragging;

	// Token: 0x04001C23 RID: 7203
	private List<string> _loadedTextures = new List<string>();

	// Token: 0x020003C9 RID: 969
	public enum ITEM_TYPE
	{
		// Token: 0x04001C25 RID: 7205
		OPPONENT,
		// Token: 0x04001C26 RID: 7206
		MYCAR
	}
}
