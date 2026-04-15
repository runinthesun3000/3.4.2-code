using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000362 RID: 866
public class StoryPopupUI : MonoBehaviour
{
	// Token: 0x060016E4 RID: 5860 RVA: 0x0000FBF2 File Offset: 0x0000DDF2
	private void Awake()
	{
		this._popupList = new List<StoryPopupItem>();
		this._activePopups = new List<StoryPopupItem>();
	}

	// Token: 0x060016E5 RID: 5861 RVA: 0x0000FC0A File Offset: 0x0000DE0A
	private void Start()
	{
		global::UnityEngine.Debug.Log("Parsing car strings");
		AudioControl.Pause(true);
		this.ParseCarStrings();
		this.InitGrid();
	}

	// Token: 0x060016E6 RID: 5862 RVA: 0x0009B5BC File Offset: 0x000997BC
	private void ParseCarStrings()
	{
		foreach (string text in this.delimitedCarStrings)
		{
			string[] array2 = text.Split(new char[] { ';' });
			if (array2.Length == 2)
			{
				StoryPopupUI.CharacterCar characterCar = new StoryPopupUI.CharacterCar();
				characterCar.characterName = array2[0];
				characterCar.carAssetName = array2[1];
				this._carAssets.Add(characterCar);
			}
		}
	}

	// Token: 0x170003A1 RID: 929
	// (get) Token: 0x060016E7 RID: 5863 RVA: 0x0000FC28 File Offset: 0x0000DE28
	public List<StoryPopupItem> ActivePopups
	{
		get
		{
			return this._activePopups;
		}
	}

	// Token: 0x060016E8 RID: 5864 RVA: 0x0000FC30 File Offset: 0x0000DE30
	private void InitGrid()
	{
		this.SetupStoryPopupInfo();
		if (this._storyPopupInfoList.Count == 0)
		{
			this.CloseStoryPopup();
			return;
		}
		this.CreateStoryPopupItems();
		this.DisplayNextItem();
	}

	// Token: 0x060016E9 RID: 5865 RVA: 0x0009B62C File Offset: 0x0009982C
	private void CreateStoryPopupItems()
	{
		bool flag = false;
		string text = string.Empty;
		for (int i = 0; i < this._storyPopupInfoList.Count; i++)
		{
			if (this._storyPopupInfoList[i]._size.ToLower().Equals("large"))
			{
				GameObject gameObject = NGUITools.AddChild(base.gameObject, this._storyPopupBigItem);
				StoryPopupItem component = gameObject.GetComponent<StoryPopupItem>();
				component.Init(this._storyPopupInfoList[i]);
				this._popupList.Add(component);
				component.ToggleVisible(false);
			}
			else
			{
				GameObject gameObject2 = NGUITools.AddChild(base.gameObject, this._storyPopupSmallItem);
				StoryPopupItem component2 = gameObject2.GetComponent<StoryPopupItem>();
				component2.Init(this._storyPopupInfoList[i]);
				this._popupList.Add(component2);
				if (component2.ScreenInfo._spriteName != text)
				{
					flag = !flag;
				}
				text = component2.ScreenInfo._spriteName;
				if (flag)
				{
					component2.SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT, -1.14f);
				}
				else
				{
					component2.SetAnchorType(StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.RIGHT, -1.14f);
				}
				component2.ToggleVisible(false);
			}
		}
		global::UnityEngine.Debug.LogWarning("Init story popup items! popup list size = " + this._popupList.Count);
		foreach (StoryPopupItem storyPopupItem in this._popupList)
		{
			global::UnityEngine.Debug.LogWarning(storyPopupItem.ScreenInfo._text);
		}
	}

	// Token: 0x060016EA RID: 5866 RVA: 0x0000FC5B File Offset: 0x0000DE5B
	private void OnClick()
	{
		base.StartCoroutine("DoDisplayNextItem");
	}

	// Token: 0x060016EB RID: 5867 RVA: 0x0009B7E4 File Offset: 0x000999E4
	private void DoOnClick()
	{
		base.StopCoroutine("WaitForTypeWriter");
		base.StopCoroutine("WaitToGoNext");
		if (this._popupList.Count >= this._currentItemIndex && this._popupList.Count != 0)
		{
			if (this._popupList[this._currentItemIndex - 1]._isAnimating)
			{
				return;
			}
			GameObject gameObject = this._popupList[this._currentItemIndex - 1].gameObject;
			TypewriterEffect[] componentsInChildren = gameObject.GetComponentsInChildren<TypewriterEffect>();
			if (componentsInChildren != null && componentsInChildren.Length > 0)
			{
				foreach (TypewriterEffect typewriterEffect in componentsInChildren)
				{
					if (typewriterEffect != null)
					{
						typewriterEffect.Complete();
					}
				}
				return;
			}
		}
		this.DisplayNextItem();
	}

	// Token: 0x060016EC RID: 5868 RVA: 0x0009B8B4 File Offset: 0x00099AB4
	private IEnumerator DoDisplayNextItem()
	{
		this.DoOnClick();
		yield break;
	}

	// Token: 0x060016ED RID: 5869 RVA: 0x0009B8D0 File Offset: 0x00099AD0
	private IEnumerator WaitForTypeWriter()
	{
		yield return new WaitForSeconds(1f);
		this._waitingForTypeWriter = true;
		GameObject item = this._popupList[this._currentItemIndex - 1].gameObject;
		TypewriterEffect[] typewriters = null;
		while (this._waitingForTypeWriter)
		{
			if (item != null)
			{
				typewriters = item.GetComponentsInChildren<TypewriterEffect>();
				if (typewriters.Length > 0)
				{
					yield return new WaitForEndOfFrame();
				}
				else
				{
					this._waitingForTypeWriter = false;
					base.StartCoroutine("WaitToGoNext");
				}
			}
		}
		yield break;
	}

	// Token: 0x060016EE RID: 5870 RVA: 0x0009B8EC File Offset: 0x00099AEC
	private IEnumerator WaitToGoNext()
	{
		yield return new WaitForSeconds(Tuning.Instance.TimeToDisplayStoryPopups);
		this.DisplayNextItem();
		yield break;
	}

	// Token: 0x060016EF RID: 5871 RVA: 0x0009B908 File Offset: 0x00099B08
	private void DisplayNextItem()
	{
		global::UnityEngine.Debug.LogWarning("DisplayNextItem: smallPopupsAreHidden? " + this._smallPopupsAreHidden);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "fader");
		if (this._currentItemIndex == this._popupList.Count && this._popupList.Count != 0)
		{
			for (int i = 0; i < this._popupList.Count; i++)
			{
				if (this._popupList[i] != null)
				{
					StoryPopupItem component = this._popupList[i].GetComponent<StoryPopupItem>();
					component.ToggleVisible(false);
				}
			}
			this.CloseStoryPopup();
			return;
		}
		if (this._popupList.Count == 0)
		{
			global::UnityEngine.Debug.LogWarning("Trying to display next story popup item, but popup count is 0?!?");
			return;
		}
		if (this._currentItemIndex > 0 && this._popupList[this._currentItemIndex - 1] != null && this._popupList[this._currentItemIndex - 1].GetComponent<StoryPopupItem>().ScreenInfo._size.ToLower().Equals("large"))
		{
			this._popupList[this._currentItemIndex - 1].AnimateOutBig();
		}
		float num = 0f;
		if (!this._storyPopupInfoList[this._currentItemIndex]._size.ToLower().Equals("large"))
		{
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].ToggleVisible(true, num);
			}
			if (this._smallPopupsAreHidden)
			{
				num = 0.5f;
				foreach (StoryPopupItem storyPopupItem in this._activePopups)
				{
					if (storyPopupItem != null && storyPopupItem.gameObject.name.Contains("BigItem"))
					{
						global::UnityEngine.Debug.Log("Hiding big item");
						AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, -1500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.25f, 0f, null, null);
					}
				}
			}
			this.MoveToPosition(num);
			float num2 = -1.15f;
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].SetYOffset(num2);
				this._popupList[this._currentItemIndex].CurrentPosition = this._popupList[this._currentItemIndex].transform.localPosition;
			}
			this._smallItemIndex++;
			this._smallPopupsAreHidden = false;
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("new popup is large, hiding small ones. Delay = " + num);
			this._smallPopupsAreHidden = true;
			foreach (StoryPopupItem storyPopupItem2 in this._activePopups)
			{
				if (storyPopupItem2 != null)
				{
					AnimatePosition.Do(storyPopupItem2.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 1500f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, num, null, null);
					storyPopupItem2.AfterBigItem = true;
				}
			}
			if (this._popupList[this._currentItemIndex] != null)
			{
				this._popupList[this._currentItemIndex].ToggleVisible(true, num);
			}
		}
		this._currentItemIndex++;
		base.StartCoroutine("WaitForTypeWriter");
	}

	// Token: 0x060016F0 RID: 5872 RVA: 0x0009BD10 File Offset: 0x00099F10
	private void MoveToPosition(float delay)
	{
		foreach (StoryPopupItem storyPopupItem in this._activePopups)
		{
			if (storyPopupItem != null)
			{
				if (storyPopupItem.GetComponent<UIAnchor>() != null)
				{
					storyPopupItem.GetComponent<UIAnchor>().enabled = false;
				}
				if (storyPopupItem.CurrentAnchorType == StoryPopupItem.STORY_POPUP_ANCHOR_TYPE.LEFT && !storyPopupItem.HasMovedToPosition && !storyPopupItem.AfterBigItem)
				{
					storyPopupItem.transform.localPosition = new Vector3(0f, storyPopupItem.transform.localPosition.y, storyPopupItem.transform.localPosition.z);
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 0f, -1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				else if (!storyPopupItem.HasMovedToPosition)
				{
					storyPopupItem.transform.localPosition = new Vector3(0f, storyPopupItem.transform.localPosition.y, storyPopupItem.transform.localPosition.z);
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.FromTo, new Vector3(0f, 0f, -1f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				else
				{
					AnimatePosition.Do(storyPopupItem.gameObject, EZAnimation.ANIM_MODE.By, new Vector3(0f, 268.8f, 10f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, delay, null, null);
				}
				storyPopupItem.HasMovedToPosition = true;
			}
		}
	}

	// Token: 0x060016F1 RID: 5873 RVA: 0x0009BEEC File Offset: 0x0009A0EC
	private void CloseStoryPopup()
	{
		base.StopAllCoroutines();
		if (RaceManager.Instance.RaceStarted)
		{
			ScreenManager.Instance.DisplayLoadingScreen(true, "ResetGarage");
			global::EB.Sequence.Runtime.Event.Activate(null, "OnEndRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
		}
		else
		{
			global::EB.Sequence.Runtime.Event.Activate(null, "OnStartRacePopupDisplayed", typeof(SequenceEvent_GameEvent));
			ScreenManager.Instance.ClosePopup("StoryPopupUI");
		}
	}

	// Token: 0x060016F2 RID: 5874 RVA: 0x0009BF5C File Offset: 0x0009A15C
	private void SetupStoryPopupInfo()
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		string[] array = ((!RaceManager.Instance.RaceStarted) ? raceDB.popupStartRace.Split(new char[] { '&' }) : raceDB.popupEndRace.Split(new char[] { '&' }));
		for (int i = 0; i < array.Length; i++)
		{
			global::UnityEngine.Debug.Log("ITEM: " + array[i]);
			string[] array2 = array[i].Split(new char[] { '|' });
			if (array2.Length >= 4)
			{
				RaceDB.STORY_POPUP_TYPES story_POPUP_TYPES = (RaceDB.STORY_POPUP_TYPES)((int)Enum.Parse(typeof(RaceDB.STORY_POPUP_TYPES), array2[0]));
				if (this.ShouldShowPopup(story_POPUP_TYPES))
				{
					string text = string.Empty;
					string text2 = string.Empty;
					string text3 = string.Empty;
					string text4 = string.Empty;
					if (story_POPUP_TYPES == RaceDB.STORY_POPUP_TYPES.LSG)
					{
						text = "Small";
						text2 = "Tej";
						text3 = "ID_UI_RESULTS_UPGRADE_REMINDER";
					}
					else
					{
						text = array2[1];
						text2 = array2[2];
						text3 = array2[3];
					}
					if (text.ToLower().Equals("large") && !string.IsNullOrEmpty(text2))
					{
						foreach (StoryPopupUI.CharacterCar characterCar in this._carAssets)
						{
							if (characterCar.characterName.ToLower().Equals(text2.ToLower()))
							{
								text4 = characterCar.carAssetName;
								break;
							}
						}
					}
					StoryPopupItem.StoryPopupInfo storyPopupInfo = default(StoryPopupItem.StoryPopupInfo);
					string text5 = string.Empty;
					CarDB.CarMetaData storyCar = Profile.Instance.GetStoryCar(raceDB.raceID);
					if (storyCar != null)
					{
						text5 = storyCar.friendlyName;
					}
					storyPopupInfo._text = Localizer.Format(text3, new object[]
					{
						Hub.Instance.LoginManager.LocalUser.Name,
						text5
					});
					storyPopupInfo._spriteName = "story_actorpopup_" + text.ToLower() + "_" + text2;
					storyPopupInfo._size = text;
					storyPopupInfo._name = text2;
					storyPopupInfo._thumbnailName = text4;
					storyPopupInfo._callBackGameObj = base.gameObject;
					global::UnityEngine.Debug.Log(string.Concat(new string[] { "popupInfo: ", storyPopupInfo._text, ", StoryPopup", text, text2, ", ", storyPopupInfo._spriteName }));
					this._storyPopupInfoList.Add(storyPopupInfo);
				}
			}
		}
	}

	// Token: 0x060016F3 RID: 5875 RVA: 0x0009C20C File Offset: 0x0009A40C
	private bool ShouldShowPopup(RaceDB.STORY_POPUP_TYPES popupType)
	{
		if (!RaceManager.Instance.RaceStarted)
		{
			if (popupType == RaceDB.STORY_POPUP_TYPES.SA)
			{
				return true;
			}
			if (popupType != RaceDB.STORY_POPUP_TYPES.SUF)
			{
				global::UnityEngine.Debug.LogError("You are using a tag that should not be used for pre-race popups. Tag used: " + popupType);
				return false;
			}
			return Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) <= 1;
		}
		else
		{
			switch (popupType)
			{
			case RaceDB.STORY_POPUP_TYPES.WSA:
				global::UnityEngine.Debug.Log("IN WSA - CHECKING IF PLAYER HAS WON: " + RaceManager.Instance.HasPlayerWon());
				return RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.WSO:
				return Profile.Instance.TotalWon(Profile.Instance.CurrentRaceId) == 1 && RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSA:
				return !RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSO:
				return Profile.Instance.TotalLost(Profile.Instance.CurrentRaceId) == 1 && !RaceManager.Instance.HasPlayerWon();
			case RaceDB.STORY_POPUP_TYPES.LSG:
				return Profile.Instance.TotalLost(Profile.Instance.CurrentRaceId) > 1 && !RaceManager.Instance.HasPlayerWon();
			default:
				global::UnityEngine.Debug.LogError("You are using a tag that should not be used for post-race popups. Tag used: " + popupType);
				return false;
			}
		}
	}

	// Token: 0x060016F4 RID: 5876 RVA: 0x0000FC69 File Offset: 0x0000DE69
	private void OnBackClicked()
	{
		base.StopAllCoroutines();
		ScreenManager.Instance.CloseScreen();
		UICameraController.Instance.SendMessage("BackSelected");
	}

	// Token: 0x060016F5 RID: 5877 RVA: 0x0000FC8A File Offset: 0x0000DE8A
	private void OnDestroy()
	{
		AudioControl.Pause(false);
	}

	// Token: 0x040018CF RID: 6351
	public GameObject _storyPopupBigItem;

	// Token: 0x040018D0 RID: 6352
	public GameObject _storyPopupSmallItem;

	// Token: 0x040018D1 RID: 6353
	public List<StoryPopupUI.CharacterCar> _carAssets = new List<StoryPopupUI.CharacterCar>();

	// Token: 0x040018D2 RID: 6354
	public string[] delimitedCarStrings;

	// Token: 0x040018D3 RID: 6355
	private List<StoryPopupItem.StoryPopupInfo> _storyPopupInfoList = new List<StoryPopupItem.StoryPopupInfo>();

	// Token: 0x040018D4 RID: 6356
	private List<StoryPopupItem> _popupList;

	// Token: 0x040018D5 RID: 6357
	private int _currentItemIndex;

	// Token: 0x040018D6 RID: 6358
	private int _smallItemIndex;

	// Token: 0x040018D7 RID: 6359
	private List<StoryPopupItem> _activePopups;

	// Token: 0x040018D8 RID: 6360
	private bool _smallPopupsAreHidden;

	// Token: 0x040018D9 RID: 6361
	private float timer;

	// Token: 0x040018DA RID: 6362
	private bool _waitingForTypeWriter;

	// Token: 0x02000363 RID: 867
	public class CharacterCar
	{
		// Token: 0x040018DB RID: 6363
		public string characterName;

		// Token: 0x040018DC RID: 6364
		public string carAssetName;
	}
}
