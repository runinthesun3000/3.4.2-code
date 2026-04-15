using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class GlobalSettings : MonoBehaviour
{
	// Token: 0x0600021B RID: 539 RVA: 0x0001AAE4 File Offset: 0x00018CE4
	public static void SetUpGlobalGameSettingsGameObject()
	{
		if (null == GlobalSettings.s_GlobalSettingsGameObject)
		{
			GlobalSettings.s_GlobalSettingsGameObject = new GameObject("GlobalSettings");
			GlobalSettings.s_GlobalSettingsGameObject.AddComponent<Persistent>();
			GlobalSettings globalSettings = GlobalSettings.s_GlobalSettingsGameObject.AddComponent<GlobalSettings>();
			globalSettings.RegisterMessageHandlers();
			globalSettings.m_InitialScreenWidth = Screen.width;
			globalSettings.m_InitialScreenHeight = Screen.height;
			globalSettings.CachePlayerPrefs();
			globalSettings.SetFullScreen(globalSettings.GetCachedPlayerPref("IsFullScreen"));
			globalSettings.MuteAudio(globalSettings.GetCachedPlayerPref("IsAudioMuted"));
			globalSettings.MuteMusic(globalSettings.GetCachedPlayerPref("IsMusicMuted"));
		}
	}

	// Token: 0x0600021C RID: 540 RVA: 0x000066EB File Offset: 0x000048EB
	public static GameObject GetGlobalSettingsGameObject()
	{
		if (null == GlobalSettings.s_GlobalSettingsGameObject)
		{
			GlobalSettings.SetUpGlobalGameSettingsGameObject();
		}
		return GlobalSettings.s_GlobalSettingsGameObject;
	}

	// Token: 0x0600021D RID: 541 RVA: 0x000055D5 File Offset: 0x000037D5
	public void Awake()
	{
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00006707 File Offset: 0x00004907
	public void OnDestroy()
	{
		this.UnregisterMessageHandlers();
	}

	// Token: 0x0600021F RID: 543 RVA: 0x0001AB7C File Offset: 0x00018D7C
	private void RegisterMessageHandlers()
	{
		if (!this.m_AreMessageHandlersRegistered)
		{
			Messenger.AddListener(base.gameObject, "ToggleIsFullScreen", new Callback(this.OnToggleIsFullScreen));
			Messenger<bool>.AddListener(base.gameObject, "GetIsFullScreen", new Callback<bool>(this.OnGetIsFullScreen));
			Messenger<bool>.AddListener(base.gameObject, "SetIsFullScreen", new Callback<bool>(this.OnSetIsFullScreen));
			Messenger.AddListener(base.gameObject, "ToggleIsAudioMuted", new Callback(this.OnToggleIsAudioMuted));
			Messenger<bool>.AddListener(base.gameObject, "GetIsAudioMuted", new Callback<bool>(this.OnGetIsAudioMuted));
			Messenger.AddListener(base.gameObject, "ToggleIsMusicMuted", new Callback(this.OnToggleIsMusicMuted));
			Messenger<bool>.AddListener(base.gameObject, "GetIsMusicMuted", new Callback<bool>(this.OnGetIsMusicMuted));
			this.m_AreMessageHandlersRegistered = true;
		}
	}

	// Token: 0x06000220 RID: 544 RVA: 0x0001AC60 File Offset: 0x00018E60
	private void UnregisterMessageHandlers()
	{
		if (this.m_AreMessageHandlersRegistered)
		{
			Messenger.RemoveListener(base.gameObject, "ToggleIsFullScreen", new Callback(this.OnToggleIsFullScreen));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsFullScreen", new Callback<bool>(this.OnGetIsFullScreen));
			Messenger<bool>.RemoveListener(base.gameObject, "SetIsFullScreen", new Callback<bool>(this.OnSetIsFullScreen));
			Messenger.RemoveListener(base.gameObject, "ToggleIsAudioMuted", new Callback(this.OnToggleIsAudioMuted));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsAudioMuted", new Callback<bool>(this.OnGetIsAudioMuted));
			Messenger.RemoveListener(base.gameObject, "ToggleIsMusicMuted", new Callback(this.OnToggleIsMusicMuted));
			Messenger<bool>.RemoveListener(base.gameObject, "GetIsMusicMuted", new Callback<bool>(this.OnGetIsMusicMuted));
			this.m_AreMessageHandlersRegistered = false;
		}
	}

	// Token: 0x06000221 RID: 545 RVA: 0x0000670F File Offset: 0x0000490F
	private void OnToggleIsFullScreen()
	{
		this.SetFullScreen(!this.GetCachedPlayerPref("IsFullScreen"));
	}

	// Token: 0x06000222 RID: 546 RVA: 0x00006725 File Offset: 0x00004925
	private void OnGetIsFullScreen(ref bool IsFullScreen)
	{
		IsFullScreen = this.GetCachedPlayerPref("IsFullScreen");
	}

	// Token: 0x06000223 RID: 547 RVA: 0x00006734 File Offset: 0x00004934
	private void OnSetIsFullScreen(ref bool DoIsFullScreen)
	{
		this.SetFullScreen(DoIsFullScreen);
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000673E File Offset: 0x0000493E
	private void OnToggleIsAudioMuted()
	{
		this.MuteAudio(!this.GetCachedPlayerPref("IsAudioMuted"));
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00006754 File Offset: 0x00004954
	private void OnGetIsAudioMuted(ref bool IsAudioMuted)
	{
		IsAudioMuted = this.GetCachedPlayerPref("IsAudioMuted");
	}

	// Token: 0x06000226 RID: 550 RVA: 0x00006763 File Offset: 0x00004963
	private void OnToggleIsMusicMuted()
	{
		this.MuteMusic(!this.GetCachedPlayerPref("IsMusicMuted"));
	}

	// Token: 0x06000227 RID: 551 RVA: 0x00006779 File Offset: 0x00004979
	private void OnGetIsMusicMuted(ref bool IsMusicMuted)
	{
		IsMusicMuted = this.GetCachedPlayerPref("IsMusicMuted");
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0001AD44 File Offset: 0x00018F44
	private void CachePlayerPrefs()
	{
		this.SetCachedPlayerPref("IsFullScreen", this.GetPlayerPref("IsFullScreen", false));
		this.SetCachedPlayerPref("IsAudioMuted", this.GetPlayerPref("IsAudioMuted", false));
		this.SetCachedPlayerPref("IsMusicMuted", this.GetPlayerPref("IsMusicMuted", false));
	}

	// Token: 0x06000229 RID: 553 RVA: 0x00006788 File Offset: 0x00004988
	private bool GetCachedPlayerPref(string Key)
	{
		return this.m_CachedPlayerPrefs[Key];
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00006796 File Offset: 0x00004996
	private void SetCachedPlayerPref(string Key, bool Value)
	{
		this.m_CachedPlayerPrefs[Key] = Value;
	}

	// Token: 0x0600022B RID: 555 RVA: 0x000067A5 File Offset: 0x000049A5
	private bool GetPlayerPref(string Key, bool Default)
	{
		return PlayerPrefs.GetInt(Key, (!Default) ? 0 : 1) == 1;
	}

	// Token: 0x0600022C RID: 556 RVA: 0x000067C7 File Offset: 0x000049C7
	private void SetPlayerPref(string Key, bool Pref)
	{
		if (Pref != this.GetCachedPlayerPref(Key))
		{
			PlayerPrefs.SetInt(Key, (!Pref) ? 0 : 1);
			this.SetCachedPlayerPref(Key, Pref);
		}
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0001AD98 File Offset: 0x00018F98
	private void SetFullScreen(bool DoFullScreen)
	{
		if (DoFullScreen != Screen.fullScreen)
		{
			int num;
			int num2;
			if (DoFullScreen)
			{
				num = Screen.resolutions[Screen.resolutions.Length - 1].width;
				num2 = Screen.resolutions[Screen.resolutions.Length - 1].height;
			}
			else
			{
				num = this.m_InitialScreenWidth;
				num2 = this.m_InitialScreenHeight;
			}
			Screen.SetResolution(num, num2, DoFullScreen);
		}
		this.SetPlayerPref("IsFullScreen", DoFullScreen);
	}

	// Token: 0x0600022E RID: 558 RVA: 0x000067F1 File Offset: 0x000049F1
	private void MuteAudio(bool DoMuteAudio)
	{
		if (DoMuteAudio)
		{
			AudioListener.volume = 0.0001f;
		}
		else
		{
			AudioListener.volume = 1f;
		}
		this.SetPlayerPref("IsAudioMuted", DoMuteAudio);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0001AE14 File Offset: 0x00019014
	private void MuteMusic(bool DoMuteMusic)
	{
		bool flag = true;
		Messenger<bool, bool>.BroadcastToAllListeners("MuteAudioJukebox", ref DoMuteMusic, ref flag);
		this.SetPlayerPref("IsMusicMuted", DoMuteMusic);
	}

	// Token: 0x040001AE RID: 430
	private const string s_GameObjectName = "GlobalSettings";

	// Token: 0x040001AF RID: 431
	private const string s_IsFullScreenPlayerPrefsKey = "IsFullScreen";

	// Token: 0x040001B0 RID: 432
	private const string s_IsAudioMutedPlayerPrefsKey = "IsAudioMuted";

	// Token: 0x040001B1 RID: 433
	private const string s_IsMusicMutedPlayerPrefsKey = "IsMusicMuted";

	// Token: 0x040001B2 RID: 434
	private const bool s_DefaultIsFullScreenPlayerPref = false;

	// Token: 0x040001B3 RID: 435
	private const bool s_DefaultIsAudioMutedPlayerPref = false;

	// Token: 0x040001B4 RID: 436
	private const bool s_DefaultIsMusicMutedPlayerPref = false;

	// Token: 0x040001B5 RID: 437
	private static GameObject s_GlobalSettingsGameObject;

	// Token: 0x040001B6 RID: 438
	private bool m_AreMessageHandlersRegistered;

	// Token: 0x040001B7 RID: 439
	private int m_InitialScreenWidth;

	// Token: 0x040001B8 RID: 440
	private int m_InitialScreenHeight;

	// Token: 0x040001B9 RID: 441
	private Dictionary<string, bool> m_CachedPlayerPrefs = new Dictionary<string, bool>();
}
