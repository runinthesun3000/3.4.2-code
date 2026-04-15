using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200029A RID: 666
public class GachaSpinner : MonoBehaviour
{
	// Token: 0x170002F5 RID: 757
	// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0000C8CB File Offset: 0x0000AACB
	// (set) Token: 0x060010B1 RID: 4273 RVA: 0x0000C8D3 File Offset: 0x0000AAD3
	public GachaSpinner.State state
	{
		get
		{
			return this._state;
		}
		private set
		{
			this._state = value;
		}
	}

	// Token: 0x170002F6 RID: 758
	// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0000C8DC File Offset: 0x0000AADC
	// (set) Token: 0x060010B3 RID: 4275 RVA: 0x0000C8E9 File Offset: 0x0000AAE9
	public bool paused
	{
		get
		{
			return this.gachaIcon.paused;
		}
		set
		{
			this.gachaIcon.paused = value;
		}
	}

	// Token: 0x060010B4 RID: 4276 RVA: 0x0006A9DC File Offset: 0x00068BDC
	public static List<string> GenerateAllIconPaths(string group)
	{
		List<string> list = new List<string>();
		bool raceWarsOn = RaceWarsManager.Instance.RaceWarsOn;
		List<string> rewardCars = FastGachaManager.Instance.GetRewardCars(group);
		for (int i = 0; i < rewardCars.Count / 4 + 1; i++)
		{
			list.Add("ui_gacha/Gacha_Icons_Silver");
			list.Add("ui_gacha/Gacha_Icons_Perf");
			list.Add("ui_gacha/Gacha_Icons_Visual");
			list.Add("ui_gacha/Gacha_Icons_Token");
			if (raceWarsOn)
			{
				list.Add("ui_gacha/Gacha_Icons_Promote_license");
			}
		}
		for (int j = 0; j < rewardCars.Count; j++)
		{
			list.Add("ui_thumbnails/car_attribute_" + rewardCars[j]);
		}
		return list;
	}

	// Token: 0x060010B5 RID: 4277 RVA: 0x0006AA94 File Offset: 0x00068C94
	public static List<string> RandomizeIcons(List<string> allIconPaths, int num)
	{
		List<string> list = new List<string>();
		string text = string.Empty;
		for (int i = 0; i < num; i++)
		{
			int num2;
			do
			{
				num2 = global::UnityEngine.Random.Range(0, allIconPaths.Count);
			}
			while (text == allIconPaths[num2]);
			list.Add(allIconPaths[num2]);
			text = allIconPaths[num2];
		}
		return list;
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0006AAF4 File Offset: 0x00068CF4
	public static string GetCarName(string path, bool elite = false)
	{
		string text = (elite ? "ui_elite_thumbnails/" : "ui_thumbnails/");
		if (!path.StartsWith(text))
		{
			return string.Empty;
		}
		string text2 = path.Substring(text.Length);
		string text3 = "_large";
		if (text2.EndsWith(text3))
		{
			text2 = text2.Substring(0, text2.Length - text3.Length);
		}
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text2);
		if (carMetaData != null)
		{
			return carMetaData.friendlyName;
		}
		return string.Empty;
	}

	// Token: 0x060010B7 RID: 4279 RVA: 0x0006AB78 File Offset: 0x00068D78
	public void StartCenterSpinning(string group, int tableId, global::EB.Action animationCompleteCallback, global::EB.Action animationToCenterBeginsCallback)
	{
		this.state = GachaSpinner.State.Spinning;
		this._group = group;
		this._selectedTableId = tableId;
		this.UpdateSpinnerImages(group);
		this.animationCompleteCb = new global::EB.Action(this.OnAnimateToCenterComplete);
		this.animationToCenterBeginsCb = animationToCenterBeginsCallback;
		this.centerSpinCompleteCb = animationCompleteCallback;
		Coroutines.Run(this.AnimateGachaIconToCenter());
		this.SetBoxTextures(this._selectedTableId);
	}

	// Token: 0x060010B8 RID: 4280 RVA: 0x0000C8F7 File Offset: 0x0000AAF7
	private void OnAnimateToCenterComplete()
	{
		base.StartCoroutine(this.PrepareToSpin());
	}

	// Token: 0x060010B9 RID: 4281 RVA: 0x0006ABDC File Offset: 0x00068DDC
	private void SetBoxTextures(int tableId)
	{
		string text = "ui_gacha/";
		NGUITools.SetActive(this._boxHolder, true);
		float num;
		float num2;
		switch (tableId)
		{
		case 0:
			num = 22f;
			num2 = 26f;
			this._boxTopTexturePath = text + "Gacha_Box_0_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_0_Bottom";
			goto IL_0107;
		case 1:
			num = 0f;
			num2 = 32f;
			this._boxTopTexturePath = text + "Gacha_Box_1_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_1_Bottom";
			goto IL_0107;
		case 2:
			num = 20f;
			num2 = 15f;
			this._boxTopTexturePath = text + "Gacha_Box_2_Top";
			this._boxBottomTexturePath = text + "Gacha_Box_2_Bottom";
			goto IL_0107;
		}
		num = 0f;
		num2 = 70f;
		this._boxTopTexturePath = text + "Gacha_Box_3_Top";
		this._boxBottomTexturePath = text + "Gacha_Box_3_Bottom";
		IL_0107:
		this._boxTopTexture.alpha = 1f;
		this._boxBottomTexture.alpha = 1f;
		this._boxTopTexture.transform.localPosition = new Vector3(num, num2, 0f);
		if (this._questionTexture != null)
		{
			TexturePoolManager.Instance.LoadTexture(this._questionTexturePath, this, new global::EB.Action<Texture2D>(this.OnQuestionTextureLoaded));
		}
		TexturePoolManager.Instance.LoadTexture(this._boxTopTexturePath, this, new global::EB.Action<Texture2D>(this.OnBoxTopTextureLoaded));
		TexturePoolManager.Instance.LoadTexture(this._boxBottomTexturePath, this, new global::EB.Action<Texture2D>(this.OnBottomTextureLoaded));
	}

	// Token: 0x060010BA RID: 4282 RVA: 0x0000C906 File Offset: 0x0000AB06
	private void OnBoxTopTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxTopTexture.mainTexture = texture;
		}
	}

	// Token: 0x060010BB RID: 4283 RVA: 0x0000C920 File Offset: 0x0000AB20
	private void OnBottomTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._boxBottomTexture.mainTexture = texture;
		}
	}

	// Token: 0x060010BC RID: 4284 RVA: 0x0006AD94 File Offset: 0x00068F94
	private IEnumerator PrepareToSpin()
	{
		GameObject iconTextureHolder = Util.GetObjectExactMatch(base.gameObject, "TextureAnim");
		this._boxHolder.transform.localPosition = Vector3.zero;
		NGUITools.SetActive(iconTextureHolder, false);
		NGUITools.SetActive(this._questionTexture.gameObject, true);
		this._questionTexture.transform.localPosition = this._questionTextureOriginalPosition;
		if (base.transform.parent != null)
		{
			base.transform.parent.localPosition = new Vector3(base.transform.parent.localPosition.x, base.transform.parent.localPosition.y, -20f);
		}
		else
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, -20f);
		}
		LerpAnimation questionAnim = Util.FindComponent<LerpAnimation>(this._questionTexture.gameObject);
		LerpScaleAnimation questionScaleAnim = Util.FindComponent<LerpScaleAnimation>(this._questionTexture.gameObject);
		questionAnim.BeginAnimation();
		questionScaleAnim.BeginAnimation();
		while (questionAnim.IsAnimating())
		{
			yield return null;
		}
		Coroutines.Run(this.AnimateFlare("Gacha_FlareAnimation_Big"));
		Util.FindComponent<LerpAlphaAnimation>(this._boxBottomTexture.gameObject).BeginAnimation();
		Util.FindComponent<LerpAlphaAnimation>(this._boxTopTexture.gameObject).BeginAnimation();
		this._boxHolder.transform.localPosition = new Vector3(0f, 0f, 2f);
		this._questionTexture.transform.localScale = new Vector3(64f, 64f, 1f);
		NGUITools.SetActive(this._questionTexture.gameObject, false);
		yield return new WaitForSeconds(0.5f);
		this.gachaIcon.SetIconTint(Color.white);
		this.state = GachaSpinner.State.Spinning;
		float delay = 0.025f;
		float delayAnimRatio = 0.5f;
		List<GachaIcon.Icon> icons = new List<GachaIcon.Icon>();
		icons.Add(this.GetRandomGachaIcon(delay, delay * delayAnimRatio));
		this.gachaIcon.DisplayIcons(this._group, icons, this.type);
		this.gachaIcon.fadeOutLast = true;
		this.gachaIcon.playTickSounds = true;
		this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, delegate
		{
			NGUITools.SetActive(iconTextureHolder, true);
			int spinCount;
			spinCount++;
			if (this.spinResult == null)
			{
				icons.Add(this.GetRandomGachaIcon(delay, delay * delayAnimRatio));
				this.gachaIcon.DisplayIcons(this._group, icons, this.type);
			}
			else
			{
				this.SpinToResult(spinCount, new global::EB.Action(this.OnCenterSpinComplete));
			}
		});
		this.state = GachaSpinner.State.Spinning;
		yield break;
	}

	// Token: 0x060010BD RID: 4285 RVA: 0x0000C93A File Offset: 0x0000AB3A
	private void OnCenterSpinComplete()
	{
		this.centerSpinCompleteCb();
	}

	// Token: 0x060010BE RID: 4286 RVA: 0x0000C947 File Offset: 0x0000AB47
	public void Exit()
	{
		this.gachaIcon.forceExit = true;
		this.gachaIcon.animationCompleteCb = null;
	}

	// Token: 0x060010BF RID: 4287 RVA: 0x00002A75 File Offset: 0x00000C75
	public void SkipAnimation()
	{
	}

	// Token: 0x060010C0 RID: 4288 RVA: 0x0006ADB0 File Offset: 0x00068FB0
	public void ShowIdleIcon()
	{
		this.SetAttractImages(new List<string> { "ui_thumbnails/car_locked" });
		this.gachaIcon.SetIconTint(this.idleTint);
		if (this.state != GachaSpinner.State.AttractMode)
		{
			this.EnterAttractMode();
		}
	}

	// Token: 0x060010C1 RID: 4289 RVA: 0x0000C961 File Offset: 0x0000AB61
	public void SetSpinResult(FastGachaManager.GachaResult spinResult)
	{
		this.spinResult = spinResult;
	}

	// Token: 0x060010C2 RID: 4290 RVA: 0x0000C96A File Offset: 0x0000AB6A
	public FastGachaManager.GachaResult GetSpinResult()
	{
		return this.spinResult;
	}

	// Token: 0x060010C3 RID: 4291 RVA: 0x0006ADF8 File Offset: 0x00068FF8
	public void DisplayLockboxIcon(string path)
	{
		if (this.state == GachaSpinner.State.DisplayingLockbox && this.lockboxPath == path)
		{
			return;
		}
		this.lockboxPath = path;
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		list.Add(new GachaIcon.Icon(path, 3f, 0.4f, string.Empty, false, false));
		this.gachaIcon.DisplayIcons(this._group, list, this.type);
		this.gachaIcon.fadeOutLast = false;
		this.gachaIcon.playTickSounds = false;
		this.gachaIcon.animationCompleteCb = null;
		this.state = GachaSpinner.State.DisplayingLockbox;
	}

	// Token: 0x060010C4 RID: 4292 RVA: 0x0006AE90 File Offset: 0x00069090
	public void UpdateAttractImages(string group)
	{
		this.state = GachaSpinner.State.AttractMode;
		this.gachaIcon.SetIconTint(Color.white);
		List<string> setPossiblePrizes = FastGachaManager.Instance.GetSetPossiblePrizes(group);
		this.attractIcons = this.GenerateIconsFromTable(setPossiblePrizes, false);
		this.EnterAttractMode();
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0006AED4 File Offset: 0x000690D4
	public void UpdateSpinnerImages(string group)
	{
		GachaBox box = FastGachaManager.Instance.GetBox(group, this._selectedTableId);
		List<string> boxPossiblePrizes = FastGachaManager.Instance.GetBoxPossiblePrizes(group, box.Name);
		List<GachaIcon.Icon> list = this.GenerateIconsFromTable(boxPossiblePrizes, true);
		this.allIconPaths.Clear();
		foreach (GachaIcon.Icon icon in list)
		{
			this.allIconPaths.Add(icon.iconPath);
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0006AF70 File Offset: 0x00069170
	private List<GachaIcon.Icon> GenerateIconsFromTable(List<string> prizes, bool allowAttract)
	{
		float gachaAttractImageDisplayTime = Tuning.Instance.GachaAttractImageDisplayTime;
		float gachaIconFadeTime = Tuning.Instance.GachaIconFadeTime;
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		foreach (string text in prizes)
		{
			global::UnityEngine.Debug.LogWarning("prize: " + text);
			string text2 = text;
			switch (text2)
			{
			case "ct":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Token", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_CARTOKENS", false, false));
				continue;
			case "vu":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Visual", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_VISUALUPGRADE", false, false));
				continue;
			case "sc":
				list.Add(new GachaIcon.Icon("ui_gacha/Gacha_Icons_Silver", gachaAttractImageDisplayTime, gachaIconFadeTime, "ID_UI_GACHAINFO_COINS", false, false));
				continue;
			}
			if (text.StartsWith("car_attribute_") || text.StartsWith("elite_"))
			{
				bool flag = false;
				string text3 = string.Empty;
				if (text.StartsWith("elite_"))
				{
					text3 = text.Substring(6);
					flag = true;
				}
				string text4 = ((!flag) ? ("ui_thumbnails/" + text) : ("ui_elite_thumbnails/" + text3));
				List<string> attractImages = FastGachaManager.Instance.GetAttractImages("base");
				if (allowAttract || !attractImages.Contains(text4))
				{
					list.Add(new GachaIcon.Icon(text4, gachaAttractImageDisplayTime, gachaIconFadeTime, GachaSpinner.GetCarName(text4, flag), true, flag));
				}
			}
			else if (text.StartsWith("all_"))
			{
				string text5 = text.Substring(4);
				int num2 = 0;
				int.TryParse(text5, out num2);
				CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(num2);
				if (visualUpgradeMetaData != null)
				{
					global::UnityEngine.Debug.LogWarning("Found metadata");
					string text6 = ((!string.IsNullOrEmpty(visualUpgradeMetaData.visualUpgradeUIIconNameLarge)) ? visualUpgradeMetaData.visualUpgradeUIIconNameLarge : visualUpgradeMetaData.visualUpgradeUIIconName);
					string text7 = "ui_visualupgrade/" + text6;
					string text8 = "ID_VISUAL_UPGRADE_" + visualUpgradeMetaData.VisualUpgradeCategory.ToString();
					global::UnityEngine.Debug.LogWarning("visual upgrade - path: " + text7 + ", desc = " + text8);
					list.Add(new GachaIcon.Icon(text7, gachaAttractImageDisplayTime, gachaIconFadeTime, text8, false, false));
				}
				else
				{
					global::EB.Debug.LogWarning("no visual uprade matches this hash", new object[0]);
				}
			}
			else if (text.Contains("ecl_"))
			{
				string text9 = "Gacha_Icons_Promote_license";
				string text10 = "ui_gacha/" + text9;
				string text11 = "ID_UI_RACEWARS_PROMO_LICENSE";
				list.Add(new GachaIcon.Icon(text10, gachaAttractImageDisplayTime, gachaIconFadeTime, text11, false, false));
			}
		}
		return list;
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0006B294 File Offset: 0x00069494
	public void SetAttractImages(List<string> attractImages)
	{
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		float num = float.MaxValue;
		float gachaIconFadeTime = Tuning.Instance.GachaIconFadeTime;
		if (attractImages.Count > 1)
		{
			num = Tuning.Instance.GachaAttractImageDisplayTime;
		}
		foreach (string text in attractImages)
		{
			string carName = GachaSpinner.GetCarName(text, false);
			list.Add(new GachaIcon.Icon(text, num, gachaIconFadeTime, carName, !string.IsNullOrEmpty(carName), false));
		}
		this.attractIcons = list;
		if (this.state == GachaSpinner.State.AttractMode)
		{
			this.EnterAttractMode();
		}
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0006B350 File Offset: 0x00069550
	public void EnterAttractMode()
	{
		this.state = GachaSpinner.State.AttractMode;
		this.gachaIcon.fadeOutLast = true;
		this.gachaIcon.playTickSounds = false;
		this.gachaIcon.DisplayIcons(this._group, this.attractIcons, this.type);
		this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, delegate
		{
			this.gachaIcon.DisplayIcons(this._group, this.attractIcons, this.type);
		});
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0006B3B8 File Offset: 0x000695B8
	private void Awake()
	{
		this.state = GachaSpinner.State.AttractMode;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "GachaIcon");
		this.gachaIcon = Util.FindComponent<GachaIcon>(objectExactMatch);
		this.gachaIcon.SetNameColors(this.carNameColor, this.otherNameColor);
		this.allIconPaths = GachaSpinner.GenerateAllIconPaths("base");
		this.gachaIconPanels = Util.FindAllComponents<UIPanel>(this.gachaIcon.gameObject);
		if (this.type == GachaIcon.Type.Spinner)
		{
			this._questionTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "QuestionTexture"));
			this._questionTexturePath = "ui_misc/question_mark_glow";
			this._boxHolder = Util.GetObjectExactMatch(base.gameObject, "BoxHolder");
			this._boxTopTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxTopTexture"));
			this._boxBottomTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "BoxBottomTexture"));
		}
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0006B4A4 File Offset: 0x000696A4
	private GachaIcon.Icon GetRandomGachaIcon(float duration, float fadeTime)
	{
		string text;
		do
		{
			text = this.allIconPaths[global::UnityEngine.Random.Range(0, this.allIconPaths.Count)];
		}
		while (this.lastRandomGachaIcons.Contains(text));
		this.lastRandomGachaIcons.Add(text);
		while (this.lastRandomGachaIcons.Count > 3)
		{
			this.lastRandomGachaIcons.RemoveAt(0);
		}
		string text2 = string.Empty;
		string text3 = "ui_thumbnails/";
		if (text.StartsWith(text3))
		{
			string text4 = text.Substring(text3.Length);
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(text4);
			text2 = carMetaData.friendlyName;
		}
		return new GachaIcon.Icon(text, duration, fadeTime, text2, !string.IsNullOrEmpty(text2), false);
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0006B558 File Offset: 0x00069758
	private void SpinToResult(int spinCount, global::EB.Action animationCompleteCb)
	{
		List<GachaIcon.Icon> list = new List<GachaIcon.Icon>();
		int gachaSpinAnimFastTickIcons = Tuning.Instance.GachaSpinAnimFastTickIcons;
		int gachaSpinAnimSlowingTickIcons = Tuning.Instance.GachaSpinAnimSlowingTickIcons;
		float num = Tuning.Instance.GachaSpinFastTickTime;
		float gachaSpinFadeTimeRatio = Tuning.Instance.GachaSpinFadeTimeRatio;
		float gachaSpinAnimSlowdownRatio = Tuning.Instance.GachaSpinAnimSlowdownRatio;
		List<string> list2 = GachaSpinner.RandomizeIcons(this.allIconPaths, gachaSpinAnimFastTickIcons + gachaSpinAnimSlowingTickIcons);
		string gachaIconPath = this.spinResult.GetGachaIconPath();
		bool flag = gachaIconPath.StartsWith("ui_elite");
		for (int i = spinCount; i < gachaSpinAnimFastTickIcons; i++)
		{
			string text = list2[0];
			bool flag2 = text.StartsWith("ui_elite");
			list2.RemoveAt(0);
			string carName = GachaSpinner.GetCarName(text, flag2);
			list.Add(new GachaIcon.Icon(text, num, num * gachaSpinFadeTimeRatio, carName, !string.IsNullOrEmpty(carName), false));
		}
		for (int j = 0; j < gachaSpinAnimSlowingTickIcons; j++)
		{
			bool flag2;
			string text2;
			do
			{
				text2 = list2[0];
				flag2 = text2.StartsWith("ui_elite");
				list2.RemoveAt(0);
			}
			while (j == gachaSpinAnimSlowingTickIcons - 1 && text2 == gachaIconPath);
			string carName2 = GachaSpinner.GetCarName(text2, flag2);
			list.Add(new GachaIcon.Icon(text2, num, num * gachaSpinFadeTimeRatio, carName2, !string.IsNullOrEmpty(carName2), false));
			num *= gachaSpinAnimSlowdownRatio;
		}
		string carName3 = GachaSpinner.GetCarName(gachaIconPath, flag);
		list.Add(new GachaIcon.Icon(gachaIconPath, num, num * gachaSpinFadeTimeRatio, carName3, !string.IsNullOrEmpty(carName3), flag));
		this.gachaIcon.DisplayIcons(this._group, list, this.type);
		this.gachaIcon.fadeOutLast = false;
		this.gachaIcon.playTickSounds = true;
		this.gachaIcon.animationCompleteCb = SafeAction.Wrap(this, animationCompleteCb);
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x0006B71C File Offset: 0x0006991C
	private IEnumerator AnimateGachaIconToCenter()
	{
		GameObject selectedTableHolder = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "GachaUI").GetComponent<GachaUI>().selectedTable;
		GameObject textureBox = Util.GetObjectExactMatch(selectedTableHolder, "Texture");
		Vector3 originalPosition = textureBox.transform.position;
		Vector3 originalScale = textureBox.transform.localScale;
		Animation anim = Util.FindComponent<Animation>(textureBox);
		FastGachaManager.GachaResult lastResult = null;
		if (this.animationToCenterBeginsCb != null)
		{
			this.animationToCenterBeginsCb();
		}
		Coroutines.Run(this.AnimateBG());
		if (anim == null)
		{
			global::EB.Debug.LogError("GachaSpinner > AnimateGachaIconToCenter > Missing animation component!", new object[0]);
		}
		else
		{
			anim.Play();
			yield return new WaitForSeconds(anim.clip.length * this.flareAnimDelay);
			Coroutines.Run(this.AnimateFlare("Gacha_FlareAnimation_Med"));
			while (anim.isPlaying)
			{
				yield return null;
			}
		}
		anim.gameObject.transform.position = originalPosition;
		anim.gameObject.transform.localScale = originalScale;
		if (this.animationCompleteCb != null)
		{
			this.animationCompleteCb();
		}
		if (this.spinResult != null)
		{
			lastResult = this.spinResult;
		}
		yield return new WaitForSeconds(this.resultsPopUpDelay);
		GameObject screen = ScreenManager.Instance.OpenPopup("GachaResultsUI", true);
		NGUITools.SetActive(this._boxHolder, false);
		Vector3 pos = this.gachaIcon.transform.localPosition;
		pos.z = screen.transform.localPosition.z - 10f;
		this.gachaIcon.transform.localPosition = pos;
		if (lastResult != null)
		{
			GachaResultsUI resultsUi = Util.FindComponent<GachaResultsUI>(screen);
			resultsUi.SetResult(lastResult);
			resultsUi.closeCallback = SafeAction.Wrap(this, new global::EB.Action(this.OnResultsPopupClosed));
		}
		yield break;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x0006B738 File Offset: 0x00069938
	private void OnResultsPopupClosed()
	{
		this.state = GachaSpinner.State.ReadyToSpin;
		if (base.transform.parent != null)
		{
			base.transform.parent.localPosition = new Vector3(base.transform.parent.localPosition.x, base.transform.parent.localPosition.y, 500f);
		}
		else
		{
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 500f);
		}
		this.gachaIcon.transform.localPosition = Vector3.zero;
		TexturePoolManager.Instance.ReleaseTexture(this._boxTopTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._boxBottomTexturePath);
		TexturePoolManager.Instance.ReleaseTexture(this._questionTexturePath);
	}

	// Token: 0x060010CE RID: 4302 RVA: 0x0000C972 File Offset: 0x0000AB72
	private void OnQuestionTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._questionTexture.mainTexture = texture;
		}
	}

	// Token: 0x060010CF RID: 4303 RVA: 0x0006B834 File Offset: 0x00069A34
	private IEnumerator AnimateBG()
	{
		GameObject fader = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "Fader");
		LerpAlphaAnimation faderAnim = Util.FindComponent<LerpAlphaAnimation>(fader);
		faderAnim.startPoint = 0f;
		faderAnim.endPoint = 1f;
		faderAnim.BeginAnimation();
		while (this.state == GachaSpinner.State.Spinning)
		{
			yield return null;
		}
		UISlicedSprite faderSprite = Util.FindComponent<UISlicedSprite>(fader);
		faderSprite.alpha = 0f;
		yield break;
	}

	// Token: 0x060010D0 RID: 4304 RVA: 0x0006B850 File Offset: 0x00069A50
	private IEnumerator AnimateFlare(string animation)
	{
		GameObject flare = Util.GetObjectExactMatch(base.transform.parent.parent.gameObject, "Flare");
		Vector3 flareOriginalScale = flare.transform.localScale;
		Animation flareAnim = Util.FindComponent<Animation>(flare);
		flareAnim.Play(animation);
		while (flareAnim.isPlaying)
		{
			yield return null;
		}
		flare.transform.localScale = flareOriginalScale;
		yield break;
	}

	// Token: 0x040011AB RID: 4523
	private GachaSpinner.State _state;

	// Token: 0x040011AC RID: 4524
	public Color idleTint = new Color(0.372549027f, 0.372549027f, 0.372549027f);

	// Token: 0x040011AD RID: 4525
	public Color carNameColor;

	// Token: 0x040011AE RID: 4526
	public Color otherNameColor;

	// Token: 0x040011AF RID: 4527
	public float flareAnimDelay = 0.95f;

	// Token: 0x040011B0 RID: 4528
	public float resultsPopUpDelay = 6f;

	// Token: 0x040011B1 RID: 4529
	public GachaIcon.Type type;

	// Token: 0x040011B2 RID: 4530
	private FastGachaManager.GachaResult spinResult;

	// Token: 0x040011B3 RID: 4531
	private GachaIcon gachaIcon;

	// Token: 0x040011B4 RID: 4532
	private string lockboxPath;

	// Token: 0x040011B5 RID: 4533
	private List<string> allIconPaths;

	// Token: 0x040011B6 RID: 4534
	private List<string> lastRandomGachaIcons = new List<string>();

	// Token: 0x040011B7 RID: 4535
	private List<GachaIcon.Icon> attractIcons;

	// Token: 0x040011B8 RID: 4536
	private global::EB.Action animationCompleteCb;

	// Token: 0x040011B9 RID: 4537
	private global::EB.Action animationToCenterBeginsCb;

	// Token: 0x040011BA RID: 4538
	private global::EB.Action centerSpinCompleteCb;

	// Token: 0x040011BB RID: 4539
	private UIPanel[] gachaIconPanels;

	// Token: 0x040011BC RID: 4540
	private GachaTableItem selectedTable;

	// Token: 0x040011BD RID: 4541
	private Vector3 _questionTextureOriginalPosition = new Vector3(0f, -128f, 0f);

	// Token: 0x040011BE RID: 4542
	private UITexture _questionTexture;

	// Token: 0x040011BF RID: 4543
	private string _questionTexturePath = string.Empty;

	// Token: 0x040011C0 RID: 4544
	private GameObject _boxHolder;

	// Token: 0x040011C1 RID: 4545
	private UITexture _boxTopTexture;

	// Token: 0x040011C2 RID: 4546
	private UITexture _boxBottomTexture;

	// Token: 0x040011C3 RID: 4547
	private string _boxTopTexturePath = string.Empty;

	// Token: 0x040011C4 RID: 4548
	private string _boxBottomTexturePath = string.Empty;

	// Token: 0x040011C5 RID: 4549
	private string _group;

	// Token: 0x040011C6 RID: 4550
	private int _selectedTableId;

	// Token: 0x0200029B RID: 667
	public enum State
	{
		// Token: 0x040011C9 RID: 4553
		AttractMode,
		// Token: 0x040011CA RID: 4554
		DisplayingLockbox,
		// Token: 0x040011CB RID: 4555
		ReadyToSpin,
		// Token: 0x040011CC RID: 4556
		Spinning
	}
}
