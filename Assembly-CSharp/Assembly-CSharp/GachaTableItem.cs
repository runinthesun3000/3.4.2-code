using System;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002A0 RID: 672
public class GachaTableItem : MonoBehaviour
{
	// Token: 0x170002FF RID: 767
	// (get) Token: 0x060010EC RID: 4332 RVA: 0x0000C9FE File Offset: 0x0000ABFE
	// (set) Token: 0x060010ED RID: 4333 RVA: 0x0000CA06 File Offset: 0x0000AC06
	public GachaBox _box { get; private set; }

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x060010EE RID: 4334 RVA: 0x0000CA0F File Offset: 0x0000AC0F
	// (set) Token: 0x060010EF RID: 4335 RVA: 0x0006C1C8 File Offset: 0x0006A3C8
	public GachaTableItem.Selection Selected
	{
		get
		{
			return this._selected;
		}
		set
		{
			if (this._selected != GachaTableItem.Selection.Unselected)
			{
				this.buyCurrencyBg.spriteName = "Button_Grey";
			}
			this._selected = value;
			if (this._selected != GachaTableItem.Selection.Unselected)
			{
				this.buyCurrencyBg.spriteName = "Button_Green";
			}
			if (this._selected != GachaTableItem.Selection.Unselected)
			{
				this.gachaUI.SetSelectedTable(this);
			}
		}
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x0000CA17 File Offset: 0x0000AC17
	private string getIconPath(GachaBox box)
	{
		if (!string.IsNullOrEmpty(box.Image))
		{
			return box.Image;
		}
		return "ui_gacha/Gacha_Box_" + box.Index;
	}

	// Token: 0x060010F1 RID: 4337 RVA: 0x0006C22C File Offset: 0x0006A42C
	private string getFreeSpinTokenIconPath(GachaBox box)
	{
		string text = "ui_gacha/";
		switch (box.Index)
		{
		case 0:
			return text + "free_gagha_spin_black";
		case 1:
			return text + "free_gagha_spin_bronze";
		case 2:
			return text + "free_gagha_spin_silver";
		case 3:
			return text + "free_gagha_spin_gold";
		default:
			return text + "free_gagha_spin_black";
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x0006C29C File Offset: 0x0006A49C
	public void SetData(GachaBox box)
	{
		this._box = box;
		string iconPath = this.getIconPath(box);
		TexturePoolManager.Instance.LoadTexture(iconPath, this, delegate(Texture2D t)
		{
			this.lockBoxTexture.mainTexture = t;
		});
		if (this._box.Multiplier > 1)
		{
			UIUtils.SetLabelContents(this.multiplier, Localizer.Format("ID_UI_GACHA_MULTIPLIER", new object[] { this._box.Multiplier }));
		}
		else
		{
			NGUITools.SetActive(this.multiplier, false);
			NGUITools.SetActive(this.multiplierBg, false);
			NGUITools.SetActive(this.multiplierHint.gameObject, false);
		}
		this.RefreshCost();
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x0006C344 File Offset: 0x0006A544
	public void RefreshCost()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.buyCurrencyBtn, "SoftIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "HardIcon");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "FreeSpinBG");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(this.buyCurrencyBtn, "Bonus");
		this.availableTokens = FastGachaManager.Instance.GetTokenCount(this._box.Token);
		GachaTableItem.Selection targetSelection = GachaTableItem.Selection.Unselected;
		if (this.availableTokens > 0)
		{
			string @string = Localizer.GetString("ID_UI_GACHA_FREE_SPIN");
			UIUtils.AssignTextAndResize(this.freeSpinLabel, @string, this.freeSpinLabelSize);
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", "X" + this.availableTokens.ToString());
			NGUITools.SetActive(this.tokenTexture.gameObject, true);
			NGUITools.SetActive(objectExactMatch3, true);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(objectExactMatch2, false);
			string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
			TexturePoolManager.Instance.LoadTexture(freeSpinTokenIconPath, this, new global::EB.Action<Texture2D>(this.OnTokenTextureLoaded));
			targetSelection = GachaTableItem.Selection.SelectedTokens;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.HardCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, false);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, true);
			NGUITools.SetActive(objectExactMatch2, true);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch2);
			targetSelection = GachaTableItem.Selection.SelectedHard;
		}
		else
		{
			this.freeSpinLabel.text = string.Empty;
			UIUtils.SetLabelContents(this.buyCurrencyBtn, "Amount", this._box.SoftCurrency.Cost);
			NGUITools.SetActive(objectExactMatch, true);
			NGUITools.SetActive(this.tokenTexture.gameObject, false);
			NGUITools.SetActive(objectExactMatch3, false);
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch2, false);
			this.alignmentControl.alignedObjects[0].widget = Util.FindComponent<UIWidget>(objectExactMatch);
			targetSelection = GachaTableItem.Selection.SelectedSoft;
		}
		this.alignmentControl.Reposition();
		this.SetupXp();
		UIEventListener.Get(this.buyCurrencyBtn).onClick = delegate(GameObject ignored)
		{
			this.Selected = targetSelection;
		};
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x0000CA45 File Offset: 0x0000AC45
	private void OnTokenTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this.tokenTexture.mainTexture = texture;
		}
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x0006C5D0 File Offset: 0x0006A7D0
	public void SetInteractive(bool isInteractive)
	{
		this.isInteractive = isInteractive;
		string text = ((!isInteractive) ? "Button_Grey" : "Button_Green");
		this.buyCurrencyBg.spriteName = text;
		this.buyCollider.enabled = isInteractive;
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x0006C614 File Offset: 0x0006A814
	private void Awake()
	{
		this.buyCurrencyBtn = Util.GetObjectExactMatch(base.gameObject, "Buy_btn");
		this.buyCurrencyBg = Util.GetObjectExactMatch(this.buyCurrencyBtn, "BtnBG").GetComponent<UISprite>();
		this.buyXp = Util.GetObjectExactMatch(this.buyCurrencyBtn, "XPLabel");
		this.buyCollider = Util.FindComponent<BoxCollider>(this.buyCurrencyBtn);
		this.multiplier = Util.GetObjectExactMatch(base.gameObject, "Multiplier");
		this.multiplierBg = Util.GetObjectExactMatch(base.gameObject, "MultiplierBg");
		this.multiplierHint = Util.GetObjectExactMatch(base.gameObject, "MultiplierHint").GetComponent<UILabel>();
		this.lockBoxTexture = Util.GetObjectExactMatch(base.gameObject, "Texture").GetComponent<UITexture>();
		this.tokenTexture = Util.GetObjectExactMatch(base.gameObject, "Token").GetComponent<UITexture>();
		this.alignmentControl = Util.FindComponent<AlignUIElements>(this.buyCurrencyBtn);
		this.freeSpinLabel = Util.GetObjectExactMatch(base.gameObject, "FreeSpin").GetComponent<UILabel>();
		this.freeSpinLabelSize = this.freeSpinLabel.transform.localScale;
		this.buyCurrencyBg.spriteName = "Button_Grey";
		this.Selected = GachaTableItem.Selection.Unselected;
		this.SetInteractive(true);
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x0006C758 File Offset: 0x0006A958
	private void OnDestroy()
	{
		string iconPath = this.getIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(iconPath);
		string freeSpinTokenIconPath = this.getFreeSpinTokenIconPath(this._box);
		TexturePoolManager.Instance.ReleaseTexture(freeSpinTokenIconPath);
	}

	// Token: 0x060010F8 RID: 4344 RVA: 0x0006C798 File Offset: 0x0006A998
	private void SetupXp()
	{
		string @string = Localizer.GetString("ID_UI_HUD_BONUS");
		bool flag = PremiumAccountManager.Instance.IsMember();
		int num = 0;
		UILabel uilabel = Util.FindComponent<UILabel>(this.buyXp);
		if (this.availableTokens > 0)
		{
			num = this._box.Tokens.Xp;
		}
		else if (this._box.HardCurrency.Cost > 0)
		{
			num = this._box.HardCurrency.Xp;
		}
		else if (this._box.SoftCurrency.Cost > 0)
		{
			num = this._box.SoftCurrency.Xp;
		}
		uilabel.text = @string + " +" + num;
		if (flag)
		{
			float num2 = 1f + Tuning.Instance.PremiumAccountXpBonus;
			int premiumXp = Mathf.RoundToInt(num2 * (float)num);
			global::EB.Action<UILabel> action = SafeAction.Wrap<UILabel>(this, delegate(UILabel l)
			{
				this.GlowText(l, premiumXp.ToString(), true);
			});
			AnimateText.Do(uilabel, (float)num, (float)premiumXp, @string + " +", null, AnimateText.Formatting.Int, 0.4f, 0f, action, null);
		}
	}

	// Token: 0x060010F9 RID: 4345 RVA: 0x0006C8D0 File Offset: 0x0006AAD0
	private void GlowText(UILabel label, string labelText = null, bool scaleGlow = false)
	{
		if (label == null)
		{
			return;
		}
		GameObject gameObject = label.gameObject;
		GameObject gameObject2 = global::UnityEngine.Object.Instantiate(gameObject) as GameObject;
		gameObject2.name = gameObject.name + "GlowClone";
		gameObject2.transform.parent = gameObject.transform.parent;
		gameObject2.transform.localPosition = gameObject.transform.localPosition;
		gameObject2.transform.localScale = gameObject.transform.localScale;
		gameObject2.transform.localRotation = gameObject.transform.localRotation;
		if (labelText != null)
		{
			gameObject2.GetComponent<UILabel>().text = labelText;
		}
		UITweener[] components = gameObject2.GetComponents<UITweener>();
		foreach (UITweener uitweener in components)
		{
			global::UnityEngine.Object.Destroy(uitweener);
		}
		if (scaleGlow)
		{
			TweenScale tweenScale = gameObject2.AddComponent<TweenScale>();
			tweenScale.from = gameObject2.transform.localScale * 1f;
			tweenScale.to = gameObject2.transform.localScale * 2.5f;
			tweenScale.duration = 0.4f;
			tweenScale.enabled = true;
		}
		TweenAlpha tweenAlpha = gameObject2.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.4f;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = SafeAction.Wrap<UITweener>(tweenAlpha, delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		});
	}

	// Token: 0x040011F1 RID: 4593
	public const string ButtonBgSpriteUnhighlighted = "Button_Grey";

	// Token: 0x040011F2 RID: 4594
	public const string ButtonBgSpriteHighlighted = "Button_Green";

	// Token: 0x040011F3 RID: 4595
	public GachaUI gachaUI;

	// Token: 0x040011F4 RID: 4596
	private GachaTableItem.Selection _selected;

	// Token: 0x040011F5 RID: 4597
	private GameObject buyCurrencyBtn;

	// Token: 0x040011F6 RID: 4598
	private GameObject buyXp;

	// Token: 0x040011F7 RID: 4599
	private BoxCollider buyCollider;

	// Token: 0x040011F8 RID: 4600
	private UISprite buyCurrencyBg;

	// Token: 0x040011F9 RID: 4601
	private GameObject unlocked;

	// Token: 0x040011FA RID: 4602
	private GameObject requirements;

	// Token: 0x040011FB RID: 4603
	private GameObject multiplier;

	// Token: 0x040011FC RID: 4604
	private UILabel multiplierHint;

	// Token: 0x040011FD RID: 4605
	private UILabel freeSpinLabel;

	// Token: 0x040011FE RID: 4606
	private GameObject multiplierBg;

	// Token: 0x040011FF RID: 4607
	private AlignUIElements alignmentControl;

	// Token: 0x04001200 RID: 4608
	private UITexture lockBoxTexture;

	// Token: 0x04001201 RID: 4609
	private UITexture tokenTexture;

	// Token: 0x04001202 RID: 4610
	private Color hintDefaultColor;

	// Token: 0x04001203 RID: 4611
	private float disabledBgDefaultAlpha;

	// Token: 0x04001204 RID: 4612
	private bool isInteractive = true;

	// Token: 0x04001205 RID: 4613
	private Vector3 freeSpinLabelSize;

	// Token: 0x04001206 RID: 4614
	public int availableTokens;

	// Token: 0x020002A1 RID: 673
	public enum Selection
	{
		// Token: 0x0400120A RID: 4618
		SelectedHard,
		// Token: 0x0400120B RID: 4619
		SelectedSoft,
		// Token: 0x0400120C RID: 4620
		SelectedTokens,
		// Token: 0x0400120D RID: 4621
		Unselected
	}
}
