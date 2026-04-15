using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000376 RID: 886
public class TopBarUI : MonoBehaviour
{
	// Token: 0x06001776 RID: 6006 RVA: 0x0009E684 File Offset: 0x0009C884
	private void Awake()
	{
		this.OrangeSprite = Util.FindComponent<UISprite>(this.OrangeLabelGlow);
		this.OrigColor = this.OrangeSprite.color;
		this.whiteGlowOrigPos = this.WhiteGlow.transform.localPosition;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Currency");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "LabelHard");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "LabelSoft");
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "ProgressData");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch4, "LabelLevel");
		if (objectExactMatch5 != null)
		{
			this.labelLevel = objectExactMatch5.GetComponent<UILabel>();
		}
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch4, "Respect");
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch4, "LabelXpCurrent");
		if (objectExactMatch7 != null)
		{
			this.labelXpCurrent = objectExactMatch7.GetComponent<UILabel>();
			this.LabelColor = this.labelXpCurrent.color;
		}
		GameObject objectExactMatch8 = Util.GetObjectExactMatch(objectExactMatch4, "XPBar");
		if (objectExactMatch8 != null)
		{
			this._firstBarGameObj = Util.GetObjectExactMatch(objectExactMatch8, "FirstBar");
			this._initialProgressBarLength = this._firstBarGameObj.transform.localScale.x;
			this._progressBar = objectExactMatch8.GetComponent<ProgressBar>();
			this._progressBar.ResetAll();
			this._progressBar.SetSecondBarValue(0f, 0f, 0f, true);
		}
		this._gachaBarGameObj = Util.GetObjectExactMatch(base.gameObject, "GachaBar");
		this._upperBarGameObj = Util.GetObjectExactMatch(base.gameObject, "UpperBar");
		this._lowerbarOnlineFuelGameObj = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
		this._tokenAmountLbl = Util.GetObjectExactMatch(this._gachaBarGameObj, "Token_Amount_lbl").GetComponent<UILabel>();
		this.backButton = Util.GetObjectExactMatch(base.gameObject, "BackButton");
		this.backButtonBlocker = Util.GetObjectExactMatch(this.backButton, "blocker");
		this.backButtonImg = this.backButton.GetComponentInChildren<UISprite>();
		UIButtonTextureOnClick uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(this.backButton);
		uibuttonTextureOnClick.onButtonClick += this.OnBack;
		GameObject objectExactMatch9 = Util.GetObjectExactMatch(base.gameObject, "AddButton");
		uibuttonTextureOnClick = Util.FindComponent<UIButtonTextureOnClick>(objectExactMatch9);
		uibuttonTextureOnClick.onButtonClick += this.OnGetMore;
		this._saleButton = Util.GetObjectExactMatch(base.gameObject, "Sale_btn");
		if (!CheckForSale.SaleOn())
		{
			this.ToggleGachaSaleBanner(false);
		}
		if (Tuning.Instance.UseOnlineFuel)
		{
			GameObject objectExactMatch10 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch10, false);
			GameObject objectExactMatch11 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch11, true);
			GameObject objectExactMatch12 = Util.GetObjectExactMatch(objectExactMatch11, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch12, "BottleIndicators");
			GameObject objectExactMatch13 = Util.GetObjectExactMatch(objectExactMatch11, "OnlineFuelData");
			this.onlineFuelBottles = Util.GetObjectExactMatch(objectExactMatch13, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch11, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
			this._onlineFuelIcon = Util.GetObjectExactMatch(objectExactMatch11, "OnlineFuelIcon").GetComponent<UISprite>();
			this._onlineFuelIconOrigAlpha = this._onlineFuelIcon.alpha;
		}
		else
		{
			GameObject objectExactMatch14 = Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel");
			NGUITools.SetActive(objectExactMatch14, false);
			this.onlineFuelBottles = null;
			GameObject objectExactMatch15 = Util.GetObjectExactMatch(base.gameObject, "LowerBar");
			NGUITools.SetActive(objectExactMatch15, true);
			GameObject objectExactMatch16 = Util.GetObjectExactMatch(objectExactMatch15, "NosData");
			this.nosBottles = Util.GetObjectExactMatch(objectExactMatch16, "BottleIndicators");
			this._nosIcon = Util.GetObjectExactMatch(objectExactMatch15, "NosIcon").GetComponent<UISprite>();
			this._nosIconOrigAlpha = this._nosIcon.alpha;
		}
		if (objectExactMatch2 != null)
		{
			this.labelHardCurrency = objectExactMatch2.GetComponent<UILabel>();
		}
		if (objectExactMatch3 != null)
		{
			this.labelSoftCurrency = objectExactMatch3.GetComponent<UILabel>();
		}
		if (objectExactMatch6 != null)
		{
			this._labelRespect = objectExactMatch6.GetComponentInChildren<UILabel>();
		}
		this._energy = -1;
		this._onlineFuel = -1;
		this._xp = -1;
		this._hard = -1;
		this._soft = -1;
		this._respect = 0;
		this._level = Profile.Instance.Level;
		this.softCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "SoftCoinIcon_Glow");
		this.hardCurrencyGlow = Util.GetObjectExactMatch(base.gameObject, "HardCoinIcon_Glow");
		this._respectGlow = Util.GetObjectExactMatch(base.gameObject, "Respecticon_glow");
		this._topGlow = Util.GetObjectExactMatch(base.gameObject, "Glow").GetComponent<UISprite>();
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x0009EB38 File Offset: 0x0009CD38
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Lowerbar");
		if (objectExactMatch != null)
		{
			if (Tuning.Instance.EnergyMax < 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(20f, 0f, 0f);
			}
			else if (Tuning.Instance.EnergyMax > 8)
			{
				objectExactMatch.transform.localPosition = new Vector3(-30f, 0f, 0f);
			}
			else
			{
				objectExactMatch.transform.localPosition = Vector3.zero;
			}
		}
		this.Update();
		this.UpdateCarData();
		this.FinishAnimations();
		this.ToggleGachaBar(false);
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x0009EBF4 File Offset: 0x0009CDF4
	private void FinishAnimations()
	{
		foreach (object obj in this.textAnimations)
		{
			AnimateText.TextAnimation textAnimation = (AnimateText.TextAnimation)obj;
			textAnimation.End();
		}
	}

	// Token: 0x06001779 RID: 6009 RVA: 0x0009EC58 File Offset: 0x0009CE58
	private void ShowBackButton(bool show)
	{
		if (this.backButtonBlocker != null)
		{
			NGUITools.SetActive(this.backButtonBlocker, !show);
		}
		if (this.backButtonImg != null)
		{
			this.backButtonImg.alpha = ((!show) ? Tuning.Instance.ButtonDisableAlpha : 1f);
		}
	}

	// Token: 0x0600177A RID: 6010 RVA: 0x0009ECBC File Offset: 0x0009CEBC
	private void Update()
	{
		this._showNoCar = Profile.Instance.LastCompletedTutorialId == 6;
		Profile instance = Profile.Instance;
		if (this.labelHardCurrency != null)
		{
			int num = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.HARD);
			if (num != this._hard)
			{
				int hard = this._hard;
				this._hard = num;
				if (hard >= 0 && this._hard - hard > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelHardCurrency, this.hardCurrencyGlow, hard, this._hard));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelHardCurrency, (float)hard, (float)this._hard, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(hard, this._hard), 0f, null, null));
				}
			}
		}
		if (this.labelSoftCurrency != null && this.checkSoftCurrency)
		{
			int num2 = (int)instance.GetCurrency(Profile.CURRENCY_TYPE.SOFT);
			if (num2 != this._soft)
			{
				int soft = this._soft;
				this._soft = num2;
				if (soft >= 0 && this._soft - soft > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this.labelSoftCurrency, this.softCurrencyGlow, soft, this._soft));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this.labelSoftCurrency, (float)soft, (float)this._soft, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(soft, this._soft), 0f, null, null));
				}
			}
		}
		if (this._labelRespect != null)
		{
			int respectPoints = instance.RespectPoints;
			if (respectPoints != this._respect)
			{
				int respect = this._respect;
				this._respect = respectPoints;
				if (respect >= 0 && this._respect - respect > 0)
				{
					base.StartCoroutine(this.AnimateNumberRaise(this._labelRespect, this._respectGlow, respect, this._respect));
				}
				else
				{
					this.FinishAnimations();
					this.textAnimations.Add(AnimateText.Do(this._labelRespect, (float)respect, (float)this._respect, null, null, AnimateText.Formatting.Int, this.CalculateNumberAnimationDuration(respect, this._respect), 0f, null, null));
				}
			}
		}
		if (this.nosBottles != null)
		{
			int energy = instance.Energy;
			if (energy != this._energy)
			{
				this.UpdateEnergy();
			}
		}
		if (this.onlineFuelBottles != null)
		{
			int onlineFuel = instance.OnlineFuel;
			if (onlineFuel != this._onlineFuel)
			{
				this.UpdateOnlineFuel();
			}
		}
		if (this._xp != instance.XP)
		{
			this.UpdateXp();
			this._xp = instance.XP;
			this._level = instance.Level;
		}
		if (this.HasToScale && this.labelXpCurrent.text == this._xp.ToString() && !ScreenManager.Instance.BlockingOperationUIIsOpen)
		{
			this.OnAnimationFinished();
		}
		if (this.checkCarTokenCurrency && this._carTokens != Setup.Instance.InventoryListener.NumCarTokens)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = Localizer.FormatNumber((float)this._carTokens, true);
		}
		if (this._firstBarGameObj.transform.localScale.x <= 1f)
		{
			this._firstBarGameObj.transform.localScale = new Vector3(1f, 6f, 1f);
		}
	}

	// Token: 0x0600177B RID: 6011 RVA: 0x0009F05C File Offset: 0x0009D25C
	public void ToggleGachaBar(bool enable)
	{
		NGUITools.SetActive(this._lowerbarOnlineFuelGameObj, !enable);
		NGUITools.SetActive(this._upperBarGameObj, !enable);
		NGUITools.SetActive(this._gachaBarGameObj, enable);
		if (enable)
		{
			this._carTokens = Setup.Instance.InventoryListener.NumCarTokens;
			this._tokenAmountLbl.text = string.Format("{0:0}", this._carTokens);
		}
	}

	// Token: 0x0600177C RID: 6012 RVA: 0x0000FFC0 File Offset: 0x0000E1C0
	public void ToggleGachaSaleBanner(bool enable)
	{
		NGUITools.SetActive(this._saleButton, enable);
	}

	// Token: 0x0600177D RID: 6013 RVA: 0x0000FFCE File Offset: 0x0000E1CE
	private int GetMagnitude(int value)
	{
		return (int)Mathf.Pow(10f, (float)Mathf.FloorToInt(Mathf.Log10((float)value)));
	}

	// Token: 0x0600177E RID: 6014 RVA: 0x0009F0D0 File Offset: 0x0009D2D0
	private int GetGlowIncrement(int diff)
	{
		if (diff < 100)
		{
			return 100;
		}
		float num = Mathf.Log10((float)diff);
		float num2 = (float)Mathf.FloorToInt(num);
		float num3 = Mathf.Log10(5f);
		int num4 = (int)Mathf.Pow(10f, num2);
		int num5 = diff / num4;
		if (num5 > 5)
		{
			num4 *= 2;
		}
		else if (num5 < 2)
		{
			num4 /= 2;
		}
		return num4;
	}

	// Token: 0x0600177F RID: 6015 RVA: 0x0009F134 File Offset: 0x0009D334
	private float CalculateNumberAnimationDuration(int oldValue, int newValue)
	{
		float num = 1.5f;
		int num2 = Mathf.Abs(newValue - oldValue);
		int magnitude = this.GetMagnitude(num2);
		int num3 = ((magnitude >= 100) ? (5 * magnitude) : 100);
		return num * (float)num2 / (float)num3;
	}

	// Token: 0x06001780 RID: 6016 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
	private int GetNextGlowValue(int prevValue, int glowIncrement)
	{
		return glowIncrement * Mathf.FloorToInt((float)(prevValue + glowIncrement) / (float)glowIncrement);
	}

	// Token: 0x06001781 RID: 6017 RVA: 0x0009F178 File Offset: 0x0009D378
	private IEnumerator AnimateNumberRaise(UILabel label, GameObject glow, int oldValue, int newValue)
	{
		glow.SetActive(true);
		int diff = newValue - oldValue;
		int glowIncrement = this.GetGlowIncrement(diff);
		float totalTime = this.CalculateNumberAnimationDuration(oldValue, newValue);
		this.textAnimations.Add(AnimateText.Do(label, (float)oldValue, (float)newValue, null, null, AnimateText.Formatting.Int, totalTime, 0f, null, null));
		int prevGlowValue = oldValue;
		int curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		do
		{
			float waitDuration = totalTime * (float)(curGlowValue - prevGlowValue) / (float)diff;
			yield return new WaitForSeconds(waitDuration);
			this.GlowText(label, curGlowValue.ToString());
			prevGlowValue = curGlowValue;
			curGlowValue = Mathf.Min(this.GetNextGlowValue(prevGlowValue, glowIncrement), newValue);
		}
		while (curGlowValue > prevGlowValue);
		glow.SetActive(false);
		this.GlowIcon(glow);
		yield return null;
		yield break;
	}

	// Token: 0x06001782 RID: 6018 RVA: 0x0009F1D0 File Offset: 0x0009D3D0
	private void GlowIcon(GameObject glowObj)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(glowObj) as GameObject;
		gameObject.transform.parent = glowObj.transform.parent;
		gameObject.transform.localScale = glowObj.transform.localScale;
		gameObject.transform.localRotation = glowObj.transform.localRotation;
		gameObject.transform.localPosition = glowObj.transform.localPosition;
		gameObject.SetActive(true);
		TweenAlpha tweenAlpha = gameObject.AddComponent<TweenAlpha>();
		tweenAlpha.from = 1f;
		tweenAlpha.to = 0f;
		tweenAlpha.duration = 0.5f;
		tweenAlpha.style = UITweener.Style.Once;
		tweenAlpha.enabled = true;
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
		TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
		tweenScale.from = gameObject.transform.localScale;
		tweenScale.to = gameObject.transform.localScale * 2.5f;
		tweenScale.duration = 0.5f;
		tweenScale.style = UITweener.Style.Once;
		tweenScale.enabled = true;
	}

	// Token: 0x06001783 RID: 6019 RVA: 0x0000FFF8 File Offset: 0x0000E1F8
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		this.UpdateCarData();
	}

	// Token: 0x06001784 RID: 6020 RVA: 0x00010000 File Offset: 0x0000E200
	public void ToggleEnableBackButton(bool enable)
	{
		global::EB.Debug.Log("BACK BUTTON ENABLED: " + enable, new object[0]);
		this._backBtnEnabled = enable;
		this.ShowBackButton(enable);
	}

	// Token: 0x170003BD RID: 957
	// (get) Token: 0x06001785 RID: 6021 RVA: 0x0001002B File Offset: 0x0000E22B
	public bool BackButtonEnabled
	{
		get
		{
			return this._backBtnEnabled;
		}
	}

	// Token: 0x06001786 RID: 6022 RVA: 0x00010033 File Offset: 0x0000E233
	public void ToggleTopBar(bool enable)
	{
		NGUITools.SetActive(base.gameObject, enable);
	}

	// Token: 0x06001787 RID: 6023 RVA: 0x0009F2F0 File Offset: 0x0009D4F0
	private void UpdateCarData()
	{
		Profile instance = Profile.Instance;
		GameObject gameObject = ((!Tuning.Instance.UseOnlineFuel) ? Util.GetObjectExactMatch(base.gameObject, "LowerBar") : Util.GetObjectExactMatch(base.gameObject, "LowerBarOnlineFuel"));
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelCarName");
		if (objectExactMatch != null)
		{
			UILabel component = objectExactMatch.GetComponent<UILabel>();
			if (component != null)
			{
				if (!this._showNoCar)
				{
					CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(instance.ActiveRecipeHash);
					component.text = carMetaData.friendlyName;
				}
				else
				{
					component.text = "ID_UI_TOPBAR_NO_CAR";
				}
			}
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "LabelClass");
		if (objectExactMatch2 != null)
		{
			UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
			if (component2 != null)
			{
				if (!this._showNoCar)
				{
					component2.text = ((int)(instance.Recipe.CarClass + 1)).ToString();
				}
				else
				{
					component2.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
				}
			}
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "LabelPerf");
		if (objectExactMatch3 != null)
		{
			UILabel component3 = objectExactMatch3.GetComponent<UILabel>();
			if (!this._showNoCar)
			{
				component3.text = CarStatsDisplayHelper.Instance.GetPIFromRecipe(instance.Recipe).ToString();
			}
			else
			{
				component3.text = "ID_UI_TOPBAR_DEFAULT_RECIPE";
			}
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(gameObject, "Class_Icon");
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(gameObject, "PI_Icon");
		Color color = (this._showNoCar ? Tuning.Instance.DefaultCarColor : Tuning.Instance.TierColors[(int)instance.Recipe.CarClass]);
		UIUtils.SetWidgetColor(objectExactMatch4, color);
		UIUtils.SetWidgetColor(objectExactMatch5, color);
		this._topGlow.color = new Color(color.r, color.g, color.b, this._topGlow.color.a);
	}

	// Token: 0x06001788 RID: 6024 RVA: 0x0009F508 File Offset: 0x0009D708
	private void UpdateEnergy()
	{
		bool flag = this._energy == -1;
		this._energy = Profile.Instance.Energy;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.nosBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._energy)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
					}
					else if (i < Profile.Instance.EnergyMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._nosIcon, this._nosIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
					component.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x06001789 RID: 6025 RVA: 0x0009F608 File Offset: 0x0009D808
	private void UpdateOnlineFuel()
	{
		bool flag = this._onlineFuel == -1;
		this._onlineFuel = Profile.Instance.OnlineFuel;
		for (int i = 0; i < this.maxNosBottles; i++)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(this.onlineFuelBottles, "NosItem" + i);
			if (objectExactMatch != null)
			{
				NGUITools.SetActive(objectExactMatch, true);
				UISprite component = objectExactMatch.GetComponent<UISprite>();
				if (component != null)
				{
					if (i < this._onlineFuel)
					{
						component.spriteName = "TopBar_Nos_Bar_Fill";
					}
					else if (i < Profile.Instance.OnlineFuelMax)
					{
						if (!flag && component.spriteName.Equals("TopBar_Nos_Bar_Fill"))
						{
							base.StartCoroutine(this.AnimateEnergyDrain(component, this._onlineFuelIcon, this._onlineFuelIconOrigAlpha));
						}
						component.spriteName = "TopBar_Nos_Bar_Back";
					}
					else
					{
						NGUITools.SetActive(objectExactMatch, false);
					}
					component.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x0600178A RID: 6026 RVA: 0x0009F708 File Offset: 0x0009D908
	private IEnumerator AnimateEnergyDrain(UISprite originalSprite, UISprite iconSprite, float iconOrigAlpha)
	{
		GameObject spriteContainer = new GameObject("NosAnim");
		spriteContainer.layer = originalSprite.gameObject.layer;
		spriteContainer.transform.parent = originalSprite.transform.parent;
		spriteContainer.transform.localPosition = originalSprite.transform.localPosition + new Vector3(0f, 0f, -2f);
		spriteContainer.transform.localRotation = Quaternion.identity;
		spriteContainer.transform.localScale = Vector3.one;
		GameObject sprite = global::UnityEngine.Object.Instantiate(originalSprite.gameObject) as GameObject;
		sprite.name = "NosAnimSprite";
		sprite.transform.parent = spriteContainer.transform;
		sprite.transform.localPosition = Vector3.zero;
		sprite.transform.localRotation = originalSprite.transform.localRotation;
		sprite.transform.localScale = originalSprite.transform.localScale;
		UIPanel panel = spriteContainer.AddComponent<UIPanel>();
		panel.clipping = UIDrawCall.Clipping.HardClip;
		panel.clipRange = new Vector4(-sprite.transform.localScale.x / 2f, -1f, sprite.transform.localScale.x * 2f, sprite.transform.localScale.y);
		originalSprite.spriteName = "TopBar_Nos_Bar_Back";
		yield return new WaitForFixedUpdate();
		float timer = 0f;
		float fullXClip = panel.clipRange.z;
		float newXClip = fullXClip;
		float maxDuration = Mathf.Max(this.EnergyBottleAnimDuration, this.EnergyIconAnimDuration);
		while (timer <= maxDuration)
		{
			timer += global::UnityEngine.Time.deltaTime;
			if (timer <= this.EnergyBottleAnimDuration)
			{
				newXClip = Mathf.Max(1f, fullXClip - timer / this.EnergyBottleAnimDuration * fullXClip);
				panel.clipRange = new Vector4(panel.clipRange.x, panel.clipRange.y, newXClip, panel.clipRange.w);
			}
			if (timer <= this.EnergyIconAnimDuration)
			{
				iconSprite.alpha = Mathf.Abs(0.5f * iconOrigAlpha - timer / this.EnergyIconAnimDuration) * 2f;
			}
			yield return new WaitForFixedUpdate();
		}
		global::UnityEngine.Object.Destroy(spriteContainer);
		iconSprite.alpha = iconOrigAlpha;
		yield break;
	}

	// Token: 0x0600178B RID: 6027 RVA: 0x0009F750 File Offset: 0x0009D950
	private void UpdateXp()
	{
		int num = this._level;
		int xp = Profile.Instance.XP;
		Tuning.LevelInfo levelInfo = Tuning.Instance.GetLevelInfo(num);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = levelInfo.Name;
		}
		int num2 = num + 1;
		int num3 = Tuning.Instance.GetLevelInfo(num2).XP;
		if (this.labelXpCurrent != null)
		{
			this.textAnimations.Add(AnimateText.Do(this.labelXpCurrent, (float)this._xp, (float)xp, null, null, AnimateText.Formatting.Int, Tuning.Instance.TopBarTextAnimDuration, 0f, null, null));
			this.HasToScale = true;
		}
		if (this._progressBar != null)
		{
			int num4 = levelInfo.XP;
			int num5 = xp - num4;
			float num6 = 0f;
			float num7 = Tuning.Instance.TopBarTextAnimDuration;
			bool flag = false;
			do
			{
				if (xp >= num3 || xp == num3)
				{
					global::UnityEngine.Debug.LogWarning("new xp > next level!");
					int num8 = num3 - this._xp;
					float num9 = (float)num8 / (float)(xp - this._xp) * Tuning.Instance.TopBarTextAnimDuration;
					num7 = Mathf.Max(0f, num7 - num9);
					global::UnityEngine.Debug.LogWarning("time1 =  " + num9);
					if (!flag)
					{
						this._progressBar.SetFirstBarValue(this._initialProgressBarLength, num9, 0f, true);
					}
					num6 = num9;
					num = num2;
					num4 = num3;
					num5 = xp - num4;
					num2 = num + 1;
					num3 = Tuning.Instance.GetLevelInfo(num2).XP;
					flag = true;
				}
			}
			while (xp >= num3 && num3 != num4);
			if (num3 != num4)
			{
				if ((float)num5 != 0f)
				{
					NGUITools.SetActive(this._progressBar.gameObject, true);
				}
				float num10 = (float)num5 / (float)(num3 - num4);
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
			else
			{
				float num10 = 0f;
				base.StartCoroutine(this.AnimateXpBarNextLevel(flag, num6, num10, num7));
			}
		}
	}

	// Token: 0x0600178C RID: 6028 RVA: 0x00010041 File Offset: 0x0000E241
	public void OnAnimationFinished()
	{
		this.GlowText(this.labelXpCurrent, null);
		this.HasToScale = false;
	}

	// Token: 0x0600178D RID: 6029 RVA: 0x0009F96C File Offset: 0x0009DB6C
	private void GlowText(UILabel label, string labelText = null)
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
		tweenAlpha.onFinished = delegate(UITweener tween)
		{
			global::UnityEngine.Object.Destroy(tween.gameObject);
		};
	}

	// Token: 0x0600178E RID: 6030 RVA: 0x0009FAFC File Offset: 0x0009DCFC
	private IEnumerator AnimateXpBarNextLevel(bool reset, float delay, float fillAmt, float duration)
	{
		yield return new WaitForEndOfFrame();
		GameObject BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
		while (BlockingOperations != null)
		{
			BlockingOperations = Util.GetObjectExactMatch(base.transform.root.gameObject, "BlockingOperationUI");
			yield return null;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			this.GlowText(this.labelXpCurrent, null);
			this.WhiteGlow.transform.localPosition = this.whiteGlowOrigPos;
			this.OrangeGlow.SetActive(true);
			this.OrangeLabelGlow.SetActive(true);
			base.StartCoroutine(this.AnimateOrangeGLow());
			this.labelXpCurrent.color = new Color(1f, 1f, 1f, 1f);
			Vector3 GlowLocalScale = new Vector3(this._initialProgressBarLength * fillAmt + (base.transform.localPosition.x - this._XPbar.transform.localPosition.x), this.OrangeGlow.transform.localScale.y, this.OrangeGlow.transform.localScale.z);
			AnimateScale.Do(this.OrangeGlow, EZAnimation.ANIM_MODE.FromTo, GlowLocalScale, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 1f, 0f, null, null);
		}
		yield return new WaitForSeconds(delay);
		if (reset)
		{
			this._progressBar.ResetFirstBar();
		}
		this._progressBar.SetFirstBarValue(this._initialProgressBarLength * fillAmt, duration, 0f, true);
		Tuning.LevelInfo currentLevelInfo = Tuning.Instance.GetLevelInfo(this._level);
		if (this.labelLevel != null)
		{
			this.labelLevel.text = currentLevelInfo.Name;
		}
		if (ScreenManager.Instance.GetActiveScreen() != null && !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("GarageUI"))
		{
			int nextLevel = this._level + 1;
			int nextLevelXp = Tuning.Instance.GetLevelInfo(nextLevel).XP;
			string xpString = "/" + nextLevelXp.ToString();
			yield return new WaitForSeconds(1f);
			base.StartCoroutine(this.AnimateTextColor());
			yield return new WaitForSeconds(1f);
			this.OrangeGlow.SetActive(false);
			this.OrangeLabelGlow.SetActive(false);
			this.OrangeSprite.color = this.OrigColor;
			Util.FindComponent<UISprite>(this.OrangeGlow).color = this.OrigColor;
			if (this.whiteGlowOrigPos.x + this._XPbar.transform.localScale.x - 40f > this.whiteGlowOrigPos.x)
			{
				this.WhiteGlow.SetActive(true);
				base.StartCoroutine(this.AnimateWhiteGlow());
			}
			else
			{
				this.WhiteGlow.SetActive(false);
				this.OrangeLabelGlow.SetActive(false);
			}
		}
		if (fillAmt == 0f)
		{
			NGUITools.SetActive(this._progressBar.gameObject, false);
		}
		yield break;
	}

	// Token: 0x0600178F RID: 6031 RVA: 0x0009FB54 File Offset: 0x0009DD54
	private IEnumerator AnimateWhiteGlow()
	{
		AnimatePosition.Do(this.WhiteGlow, EZAnimation.ANIM_MODE.FromTo, new Vector3(this.WhiteGlow.transform.localPosition.x + this._XPbar.transform.localScale.x - 40f, this.WhiteGlow.transform.localPosition.y, this.WhiteGlow.transform.localPosition.z), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.2f, 0f, null, null);
		TweenColor tween = Util.FindComponent<TweenColor>(this.WhiteGlow);
		UISprite sprite = Util.FindComponent<UISprite>(this.WhiteGlow);
		tween.enabled = true;
		yield return new WaitForSeconds(0.2f);
		this.WhiteGlow.SetActive(false);
		sprite.color = new Color(1f, 1f, 1f, 1f);
		yield break;
	}

	// Token: 0x06001790 RID: 6032 RVA: 0x0009FB70 File Offset: 0x0009DD70
	private IEnumerator AnimateOrangeGLow()
	{
		TweenColor OrangeGlowTween = Util.FindComponent<TweenColor>(this.OrangeGlow);
		OrangeGlowTween.enabled = true;
		OrangeGlowTween.Play(true);
		TweenColor OrangeGlowLabelTween = Util.FindComponent<TweenColor>(this.OrangeLabelGlow);
		OrangeGlowLabelTween.enabled = true;
		OrangeGlowLabelTween.Play(true);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.Play(false);
		OrangeGlowLabelTween.Play(false);
		yield return new WaitForSeconds(1f);
		OrangeGlowTween.enabled = false;
		OrangeGlowLabelTween.enabled = false;
		yield break;
	}

	// Token: 0x06001791 RID: 6033 RVA: 0x0009FB8C File Offset: 0x0009DD8C
	private IEnumerator AnimateTextColor()
	{
		TweenColor LabelColorTween = this.labelXpCurrent.gameObject.AddComponent<TweenColor>();
		LabelColorTween.from = new Color(1f, 1f, 1f, 1f);
		LabelColorTween.to = this.LabelColor;
		LabelColorTween.duration = 0.7f;
		LabelColorTween.Play(true);
		yield return new WaitForSeconds(LabelColorTween.duration);
		global::UnityEngine.Object.Destroy(LabelColorTween);
		yield break;
	}

	// Token: 0x06001792 RID: 6034 RVA: 0x0009FBA8 File Offset: 0x0009DDA8
	private void OnBack(GameObject caller)
	{
		if (!this._backBtnEnabled)
		{
			return;
		}
		GameObject activeScreen = ScreenManager.Instance.GetActiveScreen();
		if (activeScreen != null)
		{
			activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
		}
	}

	// Token: 0x06001793 RID: 6035 RVA: 0x00010057 File Offset: 0x0000E257
	private void OnGetMore(GameObject caller)
	{
		ScreenManager.Instance.OpenPopup("StoreCurrencyUI", true);
	}

	// Token: 0x06001794 RID: 6036 RVA: 0x0001006A File Offset: 0x0000E26A
	private void OnDisconnect()
	{
		ScreenManager.Instance.RmvPersistentScreen("TopBarUI");
	}

	// Token: 0x06001795 RID: 6037 RVA: 0x0001007B File Offset: 0x0000E27B
	private void OnCloseLevelUpUI()
	{
		this.UpdateXp();
	}

	// Token: 0x04001967 RID: 6503
	[NonSerialized]
	public bool checkSoftCurrency = true;

	// Token: 0x04001968 RID: 6504
	[NonSerialized]
	public bool checkCarTokenCurrency = true;

	// Token: 0x04001969 RID: 6505
	private int _soft;

	// Token: 0x0400196A RID: 6506
	private int _hard;

	// Token: 0x0400196B RID: 6507
	private int _energy;

	// Token: 0x0400196C RID: 6508
	private int _onlineFuel;

	// Token: 0x0400196D RID: 6509
	private int _xp;

	// Token: 0x0400196E RID: 6510
	private int _level;

	// Token: 0x0400196F RID: 6511
	private int _respect;

	// Token: 0x04001970 RID: 6512
	private int _carTokens;

	// Token: 0x04001971 RID: 6513
	private UILabel labelHardCurrency;

	// Token: 0x04001972 RID: 6514
	private UILabel labelSoftCurrency;

	// Token: 0x04001973 RID: 6515
	private UILabel _labelRespect;

	// Token: 0x04001974 RID: 6516
	private UILabel labelLevel;

	// Token: 0x04001975 RID: 6517
	private UILabel labelXpCurrent;

	// Token: 0x04001976 RID: 6518
	private UIFilledSprite levelBar;

	// Token: 0x04001977 RID: 6519
	private UILabel carClass;

	// Token: 0x04001978 RID: 6520
	private UILabel performanceIndex;

	// Token: 0x04001979 RID: 6521
	private GameObject softCurrencyGlow;

	// Token: 0x0400197A RID: 6522
	private GameObject hardCurrencyGlow;

	// Token: 0x0400197B RID: 6523
	private GameObject _respectGlow;

	// Token: 0x0400197C RID: 6524
	private ProgressBar _progressBar;

	// Token: 0x0400197D RID: 6525
	private float _initialProgressBarLength;

	// Token: 0x0400197E RID: 6526
	private GameObject nosBottles;

	// Token: 0x0400197F RID: 6527
	private GameObject onlineFuelBottles;

	// Token: 0x04001980 RID: 6528
	public int maxNosBottles = 10;

	// Token: 0x04001981 RID: 6529
	private GameObject backButtonBlocker;

	// Token: 0x04001982 RID: 6530
	private UISprite backButtonImg;

	// Token: 0x04001983 RID: 6531
	private GameObject backButton;

	// Token: 0x04001984 RID: 6532
	private bool HasToScale;

	// Token: 0x04001985 RID: 6533
	private UISprite _topGlow;

	// Token: 0x04001986 RID: 6534
	private UISprite _nosIcon;

	// Token: 0x04001987 RID: 6535
	private float _nosIconOrigAlpha;

	// Token: 0x04001988 RID: 6536
	private UISprite _onlineFuelIcon;

	// Token: 0x04001989 RID: 6537
	private float _onlineFuelIconOrigAlpha;

	// Token: 0x0400198A RID: 6538
	private bool _backBtnEnabled = true;

	// Token: 0x0400198B RID: 6539
	public GameObject WhiteGlow;

	// Token: 0x0400198C RID: 6540
	public GameObject OrangeGlow;

	// Token: 0x0400198D RID: 6541
	public GameObject OrangeLabelGlow;

	// Token: 0x0400198E RID: 6542
	private UISprite OrangeSprite;

	// Token: 0x0400198F RID: 6543
	public GameObject _XPbar;

	// Token: 0x04001990 RID: 6544
	private ArrayList textAnimations = new ArrayList();

	// Token: 0x04001991 RID: 6545
	private Color OrigColor;

	// Token: 0x04001992 RID: 6546
	private Vector3 whiteGlowOrigPos;

	// Token: 0x04001993 RID: 6547
	private GameObject _gachaBarGameObj;

	// Token: 0x04001994 RID: 6548
	private GameObject _upperBarGameObj;

	// Token: 0x04001995 RID: 6549
	private GameObject _lowerbarOnlineFuelGameObj;

	// Token: 0x04001996 RID: 6550
	private GameObject _firstBarGameObj;

	// Token: 0x04001997 RID: 6551
	private UILabel _tokenAmountLbl;

	// Token: 0x04001998 RID: 6552
	private GameObject _saleButton;

	// Token: 0x04001999 RID: 6553
	private bool _showNoCar;

	// Token: 0x0400199A RID: 6554
	public float textGlowDurationSecs = 0.3f;

	// Token: 0x0400199B RID: 6555
	public float textGlowScaleStart = 1f;

	// Token: 0x0400199C RID: 6556
	public float textGlowScaleEnd = 2f;

	// Token: 0x0400199D RID: 6557
	public float textGlowAlphaStart = 1f;

	// Token: 0x0400199E RID: 6558
	public float textGlowAlphaEnd;

	// Token: 0x0400199F RID: 6559
	private Color LabelColor;

	// Token: 0x040019A0 RID: 6560
	private bool AnimateAgain;

	// Token: 0x040019A1 RID: 6561
	public float EnergyBottleAnimDuration = 0.5f;

	// Token: 0x040019A2 RID: 6562
	public float EnergyIconAnimDuration = 1f;
}
