using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000354 RID: 852
public class SelectLanguageUI : MonoBehaviour
{
	// Token: 0x06001678 RID: 5752 RVA: 0x00098EF0 File Offset: 0x000970F0
	private void Start()
	{
		LanguageItem[] componentsInChildren = base.gameObject.GetComponentsInChildren<LanguageItem>();
		foreach (LanguageItem languageItem in componentsInChildren)
		{
			this._languageItemList[languageItem._language] = languageItem;
		}
		Language language = ((Profile.Instance.Language != Language.Unknown) ? Profile.Instance.Language : global::EB.Version.GetDefaultLanguageFromLanguageCode());
		this._languageItemList[language].Select();
	}

	// Token: 0x06001679 RID: 5753 RVA: 0x00098F6C File Offset: 0x0009716C
	private void OnContinue()
	{
		if (Profile.Instance.Language != this._curSelectedLanguage)
		{
			Language language = Profile.Instance.Language;
			Profile.Instance.Language = this._curSelectedLanguage;
			Localizer.Clear();
			Localizer.LoadAllFromResouces(this._curSelectedLanguage, true);
			NameDB.Initialize();
			if (language == Language.Unknown)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			}
			else
			{
				ScreenManager.Instance.CloseAllScreens();
				Setup.Instance.LoadMainScene();
			}
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnLanguageSelected", typeof(SequenceEvent_GameEvent));
			if (ScreenManager.Instance.GetScreen("OptionsUI") != null)
			{
				ScreenManager.Instance.CloseScreen();
			}
		}
	}

	// Token: 0x0600167A RID: 5754 RVA: 0x0000E62A File Offset: 0x0000C82A
	private void OnBackClicked()
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x0600167B RID: 5755 RVA: 0x0000F810 File Offset: 0x0000DA10
	private void OnLanguageItemClicked(Language selectedLanguage)
	{
		global::UnityEngine.Debug.Log("New Language Selected: " + selectedLanguage);
		this._curSelectedLanguage = selectedLanguage;
	}

	// Token: 0x04001851 RID: 6225
	private Language _curSelectedLanguage = Language.English;

	// Token: 0x04001852 RID: 6226
	private Dictionary<Language, LanguageItem> _languageItemList = new Dictionary<Language, LanguageItem>();
}
