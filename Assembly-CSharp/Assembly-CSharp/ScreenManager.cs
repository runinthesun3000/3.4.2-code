using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000235 RID: 565
public class ScreenManager : MonoBehaviour
{
	// Token: 0x17000292 RID: 658
	// (get) Token: 0x06000DDD RID: 3549 RVA: 0x0000B18B File Offset: 0x0000938B
	public static ScreenManager Instance
	{
		get
		{
			return ScreenManager._this;
		}
	}

	// Token: 0x17000293 RID: 659
	// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0000B192 File Offset: 0x00009392
	// (set) Token: 0x06000DDF RID: 3551 RVA: 0x0000B19A File Offset: 0x0000939A
	public bool BlockingOperationUIIsOpen { get; private set; }

	// Token: 0x17000294 RID: 660
	// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x0000B1A3 File Offset: 0x000093A3
	// (set) Token: 0x06000DE1 RID: 3553 RVA: 0x0000B1AB File Offset: 0x000093AB
	public bool DisplayLoadingScreenCallers { get; set; }

	// Token: 0x06000DE2 RID: 3554 RVA: 0x0005ACCC File Offset: 0x00058ECC
	private void Awake()
	{
		ScreenManager._this = this;
		base.useGUILayout = false;
		this._persistent = new Dictionary<string, GameObject>();
		this.uiPanel = Util.GetObject(base.gameObject, "Panel");
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		this.EnableQueue = true;
	}

	// Token: 0x06000DE3 RID: 3555 RVA: 0x0005AD1C File Offset: 0x00058F1C
	private IEnumerator Start()
	{
		base.transform.position = new Vector3(1000f, 1000f, 1000f);
		this.blockingUI = this.FindScreen("BlockingUI");
		this.blockingUI.transform.localScale = new Vector3(2000f, 2000f, 1f);
		NGUITools.SetActive(this.blockingUI, false);
		GameObject loadingScreen = this.FindScreen("LoadingUI");
		loadingScreen.transform.localPosition = Vector3.forward * -300f;
		this._loadingUI = loadingScreen.GetComponent<LoadingUI>();
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield break;
	}

	// Token: 0x06000DE4 RID: 3556 RVA: 0x0005AD38 File Offset: 0x00058F38
	public GameObject AddPersistentScreen(string name, float screenZDepth = 0f)
	{
		GameObject gameObject = this.FindScreen(name);
		this._persistent[name] = gameObject;
		if (gameObject != null)
		{
			float num = ((screenZDepth != 0f) ? screenZDepth : (-200f - (float)this._persistent.Count * 10f));
			gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x, gameObject.transform.localPosition.y, num);
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		return gameObject;
	}

	// Token: 0x06000DE5 RID: 3557 RVA: 0x0005ADD4 File Offset: 0x00058FD4
	public void RmvPersistentScreen(string name)
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			if (gameObject.name == name)
			{
				gameObject.transform.parent = null;
				global::UnityEngine.Object.Destroy(gameObject);
				this._persistent.Remove(name);
				break;
			}
		}
	}

	// Token: 0x06000DE6 RID: 3558 RVA: 0x0005AE64 File Offset: 0x00059064
	public void ClearPersistentScreens()
	{
		foreach (GameObject gameObject in this._persistent.Values)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._persistent.Clear();
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000DE7 RID: 3559 RVA: 0x0005AED4 File Offset: 0x000590D4
	private GameObject AddScreen(GameObject prefab)
	{
		if (prefab == null)
		{
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		gameObject.transform.parent = this.uiPanel.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localScale = Vector3.one;
		gameObject.name = prefab.name;
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		return gameObject;
	}

	// Token: 0x17000295 RID: 661
	// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0000B1B4 File Offset: 0x000093B4
	// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0000B1BC File Offset: 0x000093BC
	public bool EnableQueue { get; set; }

	// Token: 0x06000DEA RID: 3562 RVA: 0x0005AF44 File Offset: 0x00059144
	public bool CanOpenQueuePopup()
	{
		return this._popups.Count <= 0 && this.EnableQueue && (this._queuedPopups[0].openOnScreen == null || this._queuedPopups[0].openOnScreen.Count <= 0);
	}

	// Token: 0x06000DEB RID: 3563 RVA: 0x0005AFA4 File Offset: 0x000591A4
	public ScreenManager.ScreenInfo QueuePopup(string name, bool enableBlocker, List<string> openOnScreens)
	{
		ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
		screenInfo.name = name;
		screenInfo.enableBlocker = enableBlocker;
		screenInfo.openOnScreen = openOnScreens;
		this._queuedPopups.Enqueue(screenInfo);
		return screenInfo;
	}

	// Token: 0x06000DEC RID: 3564 RVA: 0x0005AFDC File Offset: 0x000591DC
	public GameObject FindScreen(string name)
	{
		if (this.uiPanel != null)
		{
			GameObject gameObject = Util.GetObjectExactMatch(this.uiPanel, name);
			if (gameObject == null)
			{
				GameObject gameObject2 = Resources.Load("UI/" + name) as GameObject;
				gameObject = this.AddScreen(gameObject2);
			}
			return gameObject;
		}
		return null;
	}

	// Token: 0x06000DED RID: 3565 RVA: 0x0005B034 File Offset: 0x00059234
	public bool RemoveScreen(string name)
	{
		global::EB.Debug.Log("REMOVING " + name, new object[0]);
		for (int i = 0; i < this._screens.Count; i++)
		{
			if (name == this._screens[i].name)
			{
				global::EB.Debug.Log("REMOVED!", new object[0]);
				this._screens.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DEE RID: 3566 RVA: 0x0005B0B0 File Offset: 0x000592B0
	private GameObject OpenInternal(string name, Stack<ScreenManager.ScreenInfo> stack, float zDepth, bool enableBlocker)
	{
		GameObject gameObject = this.FindScreen(name);
		if (gameObject != null)
		{
			if (stack.Count > 0 && !stack.Peek().name.Equals(name))
			{
				GameObject screenObj = stack.Peek().screenObj;
				if (screenObj != null && screenObj.active)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = zDepth;
			gameObject.transform.localPosition = localPosition;
			stack.Push(new ScreenManager.ScreenInfo
			{
				name = name,
				screenObj = gameObject,
				enableBlocker = enableBlocker
			});
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		return gameObject;
	}

	// Token: 0x06000DEF RID: 3567 RVA: 0x0005B204 File Offset: 0x00059404
	public GameObject OpenSocial(string name)
	{
		global::EB.Debug.Log("OpenSocial(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (!this.blockingUI.activeInHierarchy)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
		}
		float num = -100f - 10f * (float)this._social.Count;
		return this.OpenInternal(name, this._social, num, true);
	}

	// Token: 0x06000DF0 RID: 3568 RVA: 0x0005B2B4 File Offset: 0x000594B4
	public GameObject OpenPopup(string name, bool enableBlocker)
	{
		global::EB.Debug.Log("OpenPopup(" + name + ")", new object[0]);
		if (this.blockingUI != null)
		{
			if (enableBlocker)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -300f;
				this.blockingUI.transform.localPosition = localPosition;
				NGUITools.SetActive(this.blockingUI, true);
			}
			else
			{
				NGUITools.SetActive(this.blockingUI, false);
			}
		}
		float num = -300f - 10f * (float)(this._popups.Count + 1);
		return this.OpenInternal(name, this._popups, num, enableBlocker);
	}

	// Token: 0x06000DF1 RID: 3569 RVA: 0x0005B368 File Offset: 0x00059568
	public GameObject OpenScreen(string name, bool showPrevious = false)
	{
		global::EB.Debug.Log(string.Concat(new object[] { "OpenScreen(", name, ", ", showPrevious, ")" }), new object[0]);
		GameObject gameObject = this.FindScreen(name);
		if (gameObject != null)
		{
			ControllerCursor.Enable(true, false);
			if (!showPrevious && this._screens.Count > 0)
			{
				GameObject screenObj = this._screens.Peek().screenObj;
				if (screenObj != null && screenObj.active)
				{
					Util.SetLayerRecursive(screenObj, 0);
				}
			}
			Vector3 localPosition = gameObject.transform.localPosition;
			localPosition.z = -10f * (float)this._screens.Count;
			gameObject.transform.localPosition = localPosition;
			ScreenManager.ScreenInfo screenInfo = new ScreenManager.ScreenInfo();
			screenInfo.name = name;
			screenInfo.screenObj = gameObject;
			this._screens.Push(screenInfo);
			global::EB.Debug.Log("Pushed screen to stack. _screens.Count = " + this._screens.Count, new object[0]);
			Camera camera = NGUITools.FindCameraForLayer(base.gameObject.layer);
			UIAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<UIAnchor>();
			foreach (UIAnchor uianchor in componentsInChildren)
			{
				uianchor.uiCamera = camera;
			}
			UIStretch[] componentsInChildren2 = gameObject.GetComponentsInChildren<UIStretch>();
			foreach (UIStretch uistretch in componentsInChildren2)
			{
				uistretch.uiCamera = camera;
			}
			gameObject.BroadcastMessage("OnOpenScreen", SendMessageOptions.DontRequireReceiver);
		}
		else
		{
			global::EB.Debug.LogError("Failed to open screen " + name, new object[0]);
		}
		if (this._queuedPopups.Count > 0)
		{
			List<string> openOnScreen = this._queuedPopups[0].openOnScreen;
			if (openOnScreen != null && openOnScreen.Contains(name))
			{
				ScreenManager.ScreenInfo screenInfo2 = this._queuedPopups.Dequeue();
				screenInfo2.screenObj = this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
			}
		}
		return gameObject;
	}

	// Token: 0x06000DF2 RID: 3570 RVA: 0x0005B58C File Offset: 0x0005978C
	public void DisplayLoadingScreen(bool show, string name)
	{
		if (show)
		{
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
			if (!this._loading.Contains(name))
			{
				this._loading.Add(name);
			}
		}
		else
		{
			this._loading.Remove(name);
			if (this._loading.Count == 0)
			{
				this._loadingUI.Show(show);
			}
		}
	}

	// Token: 0x06000DF3 RID: 3571 RVA: 0x0000B1C5 File Offset: 0x000093C5
	public bool IsLoadingScreenOn()
	{
		return this._loading.Count > 0;
	}

	// Token: 0x06000DF4 RID: 3572 RVA: 0x0000B1D5 File Offset: 0x000093D5
	public bool IsLoadingScreenOn(string name)
	{
		return this._loading.Contains(name);
	}

	// Token: 0x17000296 RID: 662
	// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x0000B1E3 File Offset: 0x000093E3
	public bool ScreenOpen
	{
		get
		{
			return this._screens.Count > 0;
		}
	}

	// Token: 0x17000297 RID: 663
	// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x0000B1F3 File Offset: 0x000093F3
	public bool PopupOpen
	{
		get
		{
			return this._popups.Count > 0;
		}
	}

	// Token: 0x17000298 RID: 664
	// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x0000B203 File Offset: 0x00009403
	public bool PopupQueued
	{
		get
		{
			return this._queuedPopups.Count > 0;
		}
	}

	// Token: 0x06000DF8 RID: 3576 RVA: 0x0005B608 File Offset: 0x00059808
	public bool IsScreenOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DF9 RID: 3577 RVA: 0x0005B678 File Offset: 0x00059878
	public bool IsPopupOpen(string name)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(name))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000DFA RID: 3578 RVA: 0x0005B6E8 File Offset: 0x000598E8
	public void CloseScreen()
	{
		global::EB.Debug.Log("CloseScreen", new object[0]);
		if (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._screens.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenScreen(screenInfo.name, false);
			}
		}
	}

	// Token: 0x06000DFB RID: 3579 RVA: 0x0005B798 File Offset: 0x00059998
	public void CloseSocial()
	{
		global::EB.Debug.Log("CloseSocial", new object[0]);
		if (this._social.Count > 0)
		{
			GameObject screenObj = this._social.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._social.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._social.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._social.Pop();
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenSocial(screenInfo.name);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000DFC RID: 3580 RVA: 0x0000B213 File Offset: 0x00009413
	private void UnBlockUiIfNeeded()
	{
		if (this._popups.Count == 0 && this._social.Count == 0)
		{
			NGUITools.SetActive(this.blockingUI, false);
		}
	}

	// Token: 0x06000DFD RID: 3581 RVA: 0x0005B858 File Offset: 0x00059A58
	public void ClosePopup()
	{
		global::EB.Debug.Log("ClosePopup", new object[0]);
		if (this._popups.Count > 0)
		{
			GameObject screenObj = this._popups.Pop().screenObj;
			screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
			global::UnityEngine.Object.Destroy(screenObj);
		}
		if (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Peek();
			if (screenInfo.screenObj.layer == 0)
			{
				this._popups.Pop();
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"Setting layer for screen ",
					screenInfo.name,
					" to ",
					base.gameObject.layer
				}), new object[0]);
				Util.SetLayerRecursive(screenInfo.screenObj, base.gameObject.layer);
				this.OpenPopup(screenInfo.name, screenInfo.enableBlocker);
			}
			if ((this._popups.Count == 0 || !this._popups.Peek().enableBlocker) && this._social.Count > 0)
			{
				Vector3 localPosition = this.blockingUI.transform.localPosition;
				localPosition.z = -100f;
				this.blockingUI.transform.localPosition = localPosition;
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000DFE RID: 3582 RVA: 0x0005B9B8 File Offset: 0x00059BB8
	public void CloseAllScreens()
	{
		global::EB.Debug.Log("CloseAllScreens", new object[0]);
		while (this._screens.Count > 0)
		{
			GameObject screenObj = this._screens.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnCloseScreen", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
	}

	// Token: 0x06000DFF RID: 3583 RVA: 0x0005BA34 File Offset: 0x00059C34
	public void CloseScreen(string name)
	{
		global::EB.Debug.Log("Close Screen: " + name, new object[0]);
		while (this._screens.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._screens.Pop();
			global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (screenInfo.name.Equals(name))
			{
				if (this._screens.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._screens.Pop();
					global::EB.Debug.Log("Popped screen from stack. _screens.Count = " + this._screens.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					this.OpenScreen(screenInfo2.name, false);
				}
				return;
			}
		}
		if (this._screens.Count == 0)
		{
			ControllerCursor.Enable(false, true);
		}
		global::EB.Debug.LogWarning("Warning: screen " + name + " is not in the stack!!!!", new object[0]);
	}

	// Token: 0x06000E00 RID: 3584 RVA: 0x0005BB54 File Offset: 0x00059D54
	public void CloseAllPopups()
	{
		global::EB.Debug.Log("CloseAllPopups", new object[0]);
		while (this._popups.Count > 0)
		{
			GameObject screenObj = this._popups.Pop().screenObj;
			if (screenObj != null)
			{
				screenObj.SendMessage("OnClosePopup", SendMessageOptions.DontRequireReceiver);
				global::UnityEngine.Object.Destroy(screenObj);
			}
		}
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E01 RID: 3585 RVA: 0x0005BBBC File Offset: 0x00059DBC
	public void ClosePopup(string name)
	{
		global::EB.Debug.Log("Close Popup: " + name, new object[0]);
		while (this._popups.Count > 0)
		{
			ScreenManager.ScreenInfo screenInfo = this._popups.Pop();
			global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
			global::UnityEngine.Object.Destroy(screenInfo.screenObj);
			if (screenInfo.name.Equals(name))
			{
				if (this._popups.Count > 0)
				{
					ScreenManager.ScreenInfo screenInfo2 = this._popups.Pop();
					global::EB.Debug.Log("Popped popup from stack. _screens.Count = " + this._popups.Count, new object[0]);
					Util.SetLayerRecursive(screenInfo2.screenObj, base.gameObject.layer);
					this.OpenPopup(screenInfo2.name, screenInfo2.enableBlocker);
				}
				else if (this._popups.Count == 0 && this._social.Count > 0)
				{
					Vector3 localPosition = this.blockingUI.transform.localPosition;
					localPosition.z = -100f;
					this.blockingUI.transform.localPosition = localPosition;
				}
				this.UnBlockUiIfNeeded();
				return;
			}
		}
		global::EB.Debug.LogWarning("Warning: popup " + name + " is not in the stack!!!!", new object[0]);
		this.UnBlockUiIfNeeded();
	}

	// Token: 0x06000E02 RID: 3586 RVA: 0x0005BD2C File Offset: 0x00059F2C
	private void Update()
	{
		if (this._queuedPopups.Count > 0 && this.CanOpenQueuePopup())
		{
			ScreenManager.ScreenInfo screenInfo = this._queuedPopups.Dequeue();
			screenInfo.screenObj = this.OpenPopup(screenInfo.name, screenInfo.enableBlocker);
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (!this.BlockingOperationUIIsOpen)
			{
				if (!this.PopupOpen)
				{
					GameObject activeScreen = this.GetActiveScreen();
					if (activeScreen != null)
					{
						global::UnityEngine.Debug.Log(activeScreen.name);
						activeScreen.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
					}
				}
				else
				{
					GameObject activePopup = this.GetActivePopup();
					if (activePopup != null)
					{
						global::UnityEngine.Debug.Log(activePopup.name);
						string name = activePopup.name;
						switch (name)
						{
						case "StoryPopupUI":
						case "TutorialUI":
							activePopup.SendMessage("OnClick", SendMessageOptions.DontRequireReceiver);
							return;
						case "PurchaseConfirmUI":
							activePopup.SendMessage("OnOk", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ConfirmationUI":
							activePopup.SendMessage("OnCancel", SendMessageOptions.DontRequireReceiver);
							return;
						case "PinkSlipUI":
						case "ConfirmationWithTexutreUI":
						case "OnlineRaceWhileAwayUI":
							activePopup.SendMessage("OnBackClicked", SendMessageOptions.DontRequireReceiver);
							return;
						case "GachaResultsUI":
							activePopup.SendMessage("OnDoneClicked", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "LevelUpUI":
							activePopup.SendMessage("Claim", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "ErrorUI":
							activePopup.SendMessage("ClosePopup", SendMessageOptions.DontRequireReceiver);
							return;
						case "CarPurchasedUI":
							activePopup.SendMessage("OnYes", base.gameObject, SendMessageOptions.DontRequireReceiver);
							return;
						case "DownloadingUI":
							return;
						case "ChooseCarUI":
							return;
						}
						this.ClosePopup();
					}
				}
			}
		}
	}

	// Token: 0x06000E03 RID: 3587 RVA: 0x0000B241 File Offset: 0x00009441
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireCube(base.transform.position, new Vector3(1024f, 786f, 0.1f));
	}

	// Token: 0x06000E04 RID: 3588 RVA: 0x0000B267 File Offset: 0x00009467
	public GameObject GetActiveScreen()
	{
		return (this._screens.Count == 0) ? null : this._screens.Peek().screenObj;
	}

	// Token: 0x06000E05 RID: 3589 RVA: 0x0000B28F File Offset: 0x0000948F
	public GameObject GetActivePopup()
	{
		return (this._popups.Count == 0) ? null : this._popups.Peek().screenObj;
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0005BFBC File Offset: 0x0005A1BC
	public GameObject GetScreen(string screenName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._screens)
		{
			if (screenInfo.name.Equals(screenName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0005C030 File Offset: 0x0005A230
	public GameObject GetPopup(string popupName)
	{
		foreach (ScreenManager.ScreenInfo screenInfo in this._popups)
		{
			if (screenInfo.name.Equals(popupName))
			{
				return screenInfo.screenObj;
			}
		}
		return null;
	}

	// Token: 0x17000299 RID: 665
	// (get) Token: 0x06000E08 RID: 3592 RVA: 0x0000B2B7 File Offset: 0x000094B7
	public int TotalScreensOnStack
	{
		get
		{
			return this._screens.Count;
		}
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x0005C0A4 File Offset: 0x0005A2A4
	public void ShowError(string text, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ErrorUI", true);
		if (gameObject != null)
		{
			gameObject.GetComponent<ErrorUI>().ShowError(text, callback);
		}
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0000B2C4 File Offset: 0x000094C4
	public void ShowComingSoon(bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		this.ShowConfirmation("ID_UI_COMINGSOON_TITLE", "ID_UI_COMINGSOON_DESC", enableBlocker, callback);
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x0005C0D8 File Offset: 0x0005A2D8
	public void ShowConfirmation(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK, callback);
			}
		}
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x0005C11C File Offset: 0x0005A31C
	public void ShowConfirmationOkCancel(string title, string desc, bool enableBlocker, global::EB.Action<PopupScript.CALLBACK_BUTTON> callback)
	{
		GameObject gameObject = this.OpenPopup("ConfirmationUI", enableBlocker);
		if (gameObject != null)
		{
			ConfirmationUI component = gameObject.GetComponent<ConfirmationUI>();
			if (component != null)
			{
				component.SetParameters(title, desc, PopupScript.POPUP_TYPE.OK_CANCEL, callback);
			}
		}
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0005C160 File Offset: 0x0005A360
	public void ShowBlockingOperationUI(string title, string body)
	{
		global::EB.Debug.Log(string.Format("Showing BlockingOperationUI [{0}/{1}]", title, body), new object[0]);
		GameObject gameObject = this.AddPersistentScreen("BlockingOperationUI", 0f);
		gameObject.transform.localPosition = new Vector3(0f, 0f, -500f);
		BlockingOperationUI component = gameObject.GetComponent<BlockingOperationUI>();
		component.SetParameters(title, body);
		this.BlockingOperationUIIsOpen = true;
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x0000B2D8 File Offset: 0x000094D8
	public void HideBlockingOperationUI()
	{
		global::EB.Debug.Log("Hiding BlockingOperationUI", new object[0]);
		this.RmvPersistentScreen("BlockingOperationUI");
		this.BlockingOperationUIIsOpen = false;
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0005C1CC File Offset: 0x0005A3CC
	public void DebugStacks()
	{
		string text = "\n--------------------------- DebugStacks ---------------------------\n";
		text += "Popup stack:\n";
		for (int i = 0; i < this._popups.Count; i++)
		{
			text += string.Format("[{0}] {1}\n", i, this._popups[i].name);
		}
		text += "\nScreen stack:\n";
		for (int j = 0; j < this._screens.Count; j++)
		{
			text += string.Format("[{0}] {1}\n", j, this._screens[j].name);
		}
		text += "\n--------------------------- DebugStacks ---------------------------\n";
		global::EB.Debug.Log(text, new object[0]);
	}

	// Token: 0x06000E10 RID: 3600 RVA: 0x0005C298 File Offset: 0x0005A498
	private static string GenerateWebViewUrl(int page, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			text3 = string.Format("{0}/web?page={1}&stoken={2}", text, page, text2);
		}
		else
		{
			switch (page)
			{
			case 0:
				text3 = "http://www.example.com";
				break;
			case 1:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case 2:
				text3 = "http://www.iana.org/numbers";
				break;
			default:
				text3 = "http://www.iana.org/protocols";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E11 RID: 3601 RVA: 0x0005C34C File Offset: 0x0005A54C
	public static void FixWebViewTabs(Hashtable webViewTabs)
	{
		ArrayList arrayList = Dot.Array("tabs", webViewTabs, null);
		foreach (object obj in arrayList)
		{
			Hashtable hashtable = (Hashtable)obj;
			int num = Dot.Integer("UrlId", hashtable, 0);
			hashtable["Url"] = ScreenManager.GenerateWebViewUrl(num, false);
		}
	}

	// Token: 0x06000E12 RID: 3602 RVA: 0x0005C3D4 File Offset: 0x0005A5D4
	public static void GetWebviewTabsFromServer(global::EB.Action<Hashtable> cb)
	{
		Request request = Hub.Instance.ApiEndPoint.Get("/web/webViewTabs");
		Hub.Instance.ApiEndPoint.Service(request, delegate(Response result)
		{
			if (result.sucessful)
			{
				Hashtable hashtable = result.hashtable;
				if (hashtable.Count == 0)
				{
					cb(null);
				}
				else
				{
					ScreenManager.FixWebViewTabs(hashtable);
					cb(hashtable);
				}
			}
			else
			{
				cb(null);
			}
		});
	}

	// Token: 0x06000E13 RID: 3603 RVA: 0x0005C420 File Offset: 0x0005A620
	public static void GetWebviewTabs(global::EB.Action<Hashtable> cb)
	{
		Hashtable hashtable = Dot.Object("webViewTabs", Hub.Instance.LoginManager.LoginData, null);
		if (hashtable != null)
		{
			ScreenManager.FixWebViewTabs(hashtable);
			cb(hashtable);
		}
		else
		{
			ScreenManager.GetWebviewTabsFromServer(delegate(Hashtable hash)
			{
				cb(hash);
			});
		}
	}

	// Token: 0x06000E14 RID: 3604 RVA: 0x0005C484 File Offset: 0x0005A684
	public static void OpenWebView(ScreenManager.PageType page, bool debug = false)
	{
		ScreenManager.GetWebviewTabs(delegate(Hashtable config)
		{
			if (config == null)
			{
				global::EB.Debug.LogWarning("Couldn't get web view tab config from server, can't open web view", new object[0]);
				return;
			}
			string text = ScreenManager.GenerateWebViewUrl((int)page, debug);
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			if (androidJavaClass != null)
			{
				AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				if (@static != null)
				{
					bool flag = @static.Call<bool>("WebViewShowFullscreen", new object[]
					{
						text,
						JSON.Stringify(config)
					});
					if (flag)
					{
						global::UnityEngine.Debug.Log("!*!*!*OpenWebView: Success");
					}
					else
					{
						global::UnityEngine.Debug.LogError("!*!*!*OpenWebView Failed - OpenWebView returned false. Check FacebookIAP stream for more info");
					}
				}
				else
				{
					global::UnityEngine.Debug.LogError("!*!*!*OpenWebView Init: Failed - Could not get the currentActivity");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("!*!*!*OpenWebView Init: Failed - com.unity3d.player.UnityPlayer lookup failed");
			}
		});
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0000B2FC File Offset: 0x000094FC
	public void OpenWebPopup(ScreenManager.PopupType popup)
	{
		this.OpenWebPopup(popup, 0f, 0f, 1f, 1f, string.Empty);
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0005C4B8 File Offset: 0x0005A6B8
	private static string GenerateWebViewPopupUrl(ScreenManager.PopupType popup, string customurl, bool debug = false)
	{
		string text3;
		if (!debug)
		{
			string text = Hub.Instance.ApiEndPoint.Url.Replace("https://", "http://");
			string text2 = Hub.Instance.ApiEndPoint.GetData("stoken") ?? string.Empty;
			if (customurl.Equals(string.Empty))
			{
				text3 = string.Format("{0}/web?page={1}&stoken={2}", text, (int)popup, text2);
			}
			else
			{
				text3 = string.Format("{0}{1}?stoken={2}", text, customurl, text2);
			}
		}
		else
		{
			switch (popup)
			{
			case ScreenManager.PopupType.TournamentStarted:
				text3 = "http://www.example.com";
				break;
			case ScreenManager.PopupType.TournamentEnded:
				text3 = "http://www.iana.org/domains/reserved";
				break;
			case ScreenManager.PopupType.Message:
				text3 = "http://www.iana.org/protocols";
				break;
			default:
				text3 = "http://www.iana.org/numbers";
				break;
			}
		}
		return text3;
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x0005C590 File Offset: 0x0005A790
	public void OpenWebPopup(ScreenManager.PopupType popup, float x, float y, float width, float height, string customurl = "")
	{
		global::EB.Debug.Log("OpenWebPopup " + global::UnityEngine.Time.frameCount, new object[0]);
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				string text = ScreenManager.GenerateWebViewPopupUrl(popup, customurl, false);
				bool flag = @static.Call<bool>("WebViewPopup", new object[] { text, 1024, x, y, width, height });
				if (flag)
				{
					global::UnityEngine.Debug.Log("!*!*!*WebViewPopup: Success");
				}
				else
				{
					global::UnityEngine.Debug.LogError("!*!*!*WebViewPopup Failed - WebViewPopup returned false. Check FacebookIAP stream for more info");
				}
			}
			else
			{
				global::UnityEngine.Debug.LogError("!*!*!*WebViewPopup Init: Failed - Could not get the currentActivity");
			}
		}
		else
		{
			global::UnityEngine.Debug.LogError("!*!*!*WebViewPopup Init: Failed - com.unity3d.player.UnityPlayer lookup failed");
		}
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0005C670 File Offset: 0x0005A870
	public void CloseWebPopup()
	{
		AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		if (androidJavaClass != null)
		{
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			if (@static != null)
			{
				bool flag = @static.Call<bool>("WebViewPopupClose", new object[0]);
				if (flag)
				{
					global::EB.Debug.Log("!*!*!*WebViewClose: Success", new object[0]);
				}
				else
				{
					global::EB.Debug.LogError("!*!*!*WebViewClose Failed - WebViewClose returned false. Check FacebookIAP stream for more info", new object[0]);
				}
			}
			else
			{
				global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - Could not get the currentActivity", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("!*!*!*WebViewClose Init: Failed - com.unity3d.player.UnityPlayer lookup failed", new object[0]);
		}
	}

	// Token: 0x04000E2D RID: 3629
	public const float ZDepthPerLayer = 10f;

	// Token: 0x04000E2E RID: 3630
	public const int MaxScreensPerLayer = 10;

	// Token: 0x04000E2F RID: 3631
	public const float PersistentLayerZDepth = -200f;

	// Token: 0x04000E30 RID: 3632
	public const float SocialLayerZDepth = -100f;

	// Token: 0x04000E31 RID: 3633
	public const float PopupLayerZDepth = -300f;

	// Token: 0x04000E32 RID: 3634
	private static ScreenManager _this;

	// Token: 0x04000E33 RID: 3635
	private Stack<ScreenManager.ScreenInfo> _screens = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000E34 RID: 3636
	private Stack<ScreenManager.ScreenInfo> _social = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000E35 RID: 3637
	private Stack<ScreenManager.ScreenInfo> _popups = new Stack<ScreenManager.ScreenInfo>();

	// Token: 0x04000E36 RID: 3638
	private global::EB.Collections.Queue<ScreenManager.ScreenInfo> _queuedPopups = new global::EB.Collections.Queue<ScreenManager.ScreenInfo>();

	// Token: 0x04000E37 RID: 3639
	private Dictionary<string, GameObject> _persistent;

	// Token: 0x04000E38 RID: 3640
	private GameObject uiPanel;

	// Token: 0x04000E39 RID: 3641
	private GameObject blockingUI;

	// Token: 0x04000E3A RID: 3642
	private LoadingUI _loadingUI;

	// Token: 0x04000E3B RID: 3643
	private List<string> _loading = new List<string>();

	// Token: 0x02000236 RID: 566
	public enum SCREEN_TYPE
	{
		// Token: 0x04000E41 RID: 3649
		SCREEN,
		// Token: 0x04000E42 RID: 3650
		PERSISTENT_SCREEN,
		// Token: 0x04000E43 RID: 3651
		POPUP,
		// Token: 0x04000E44 RID: 3652
		SOCIAL
	}

	// Token: 0x02000237 RID: 567
	public class ScreenInfo
	{
		// Token: 0x04000E45 RID: 3653
		public string name;

		// Token: 0x04000E46 RID: 3654
		public GameObject screenObj;

		// Token: 0x04000E47 RID: 3655
		public bool enableBlocker;

		// Token: 0x04000E48 RID: 3656
		public List<string> openOnScreen = new List<string>();
	}

	// Token: 0x02000238 RID: 568
	public enum PageType
	{
		// Token: 0x04000E4A RID: 3658
		RaceWarsLeaderboard,
		// Token: 0x04000E4B RID: 3659
		TournamentInfo,
		// Token: 0x04000E4C RID: 3660
		TournamentLeaderboard,
		// Token: 0x04000E4D RID: 3661
		Prizes,
		// Token: 0x04000E4E RID: 3662
		Messages
	}

	// Token: 0x02000239 RID: 569
	public enum PopupType
	{
		// Token: 0x04000E50 RID: 3664
		TournamentStarted = 100,
		// Token: 0x04000E51 RID: 3665
		TournamentEnded,
		// Token: 0x04000E52 RID: 3666
		Message
	}
}
