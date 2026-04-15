using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000300 RID: 768
public class PauseUI : MonoBehaviour
{
	// Token: 0x060013D2 RID: 5074 RVA: 0x00082108 File Offset: 0x00080308
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonControls");
		NGUITools.SetActive(objectExactMatch, EBGamepad.Instance.GamepadType != EBGamepad.GAMEPAD_TYPE.NONE);
	}

	// Token: 0x060013D3 RID: 5075 RVA: 0x0008213C File Offset: 0x0008033C
	private void Start()
	{
		GameHud gameHud = Util.FindComponent<GameHud>(Util.GetObjectExactMatch(base.transform.parent.gameObject, "HudUI"));
		if (!gameHud._hasCompletedIntroAnim)
		{
			Util.GetObjectExactMatch(base.gameObject, "fader").transform.localPosition = new Vector3(0f, 0f, 0f);
		}
		this.musicSlider = Util.GetObjectExactMatch(base.gameObject, "MusicSlider");
		this.ms = Util.FindComponent<UISlider>(this.musicSlider);
		this.SFXSlider = Util.GetObjectExactMatch(base.gameObject, "SFXSlider");
		this.ss = Util.FindComponent<UISlider>(this.SFXSlider);
		this.ms.sliderValue = AudioControl.MusicLevel;
		this.ss.sliderValue = AudioControl.SFXLevel;
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPauseMenuOpened", typeof(SequenceEvent_GameEvent));
		AudioControl.Mute(true);
		RaceDB.RACE_MODE raceMode = RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId);
		this.ToggleRestartButton(raceMode != RaceDB.RACE_MODE.RACE_WARS && raceMode != RaceDB.RACE_MODE.DAILY && raceMode != RaceDB.RACE_MODE.ONLINE && Profile.Instance.LastCompletedTutorialId >= 16);
		if (Profile.Instance.LastCompletedTutorialId < 16)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "DisableForTutorials");
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
			BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
			foreach (BoxCollider boxCollider in componentsInChildren)
			{
				boxCollider.enabled = false;
			}
		}
	}

	// Token: 0x060013D4 RID: 5076 RVA: 0x000822D8 File Offset: 0x000804D8
	private void OnResume()
	{
		if (this.button == null)
		{
			GameObject[] objects = Util.GetObjects(base.transform.parent.gameObject, "PauseButton");
			foreach (GameObject gameObject in objects)
			{
				this.button = gameObject;
				PauseButton pauseButton = Util.FindComponent<PauseButton>(this.button);
				if (pauseButton.isPaused)
				{
					pauseButton.ButtonHit();
					return;
				}
			}
		}
		else
		{
			global::UnityEngine.Debug.LogWarning("button is not null! not doing anything here!!!");
		}
	}

	// Token: 0x060013D5 RID: 5077 RVA: 0x0000D394 File Offset: 0x0000B594
	private void OnPicture()
	{
		ScreenManager.Instance.ShowComingSoon(true, null);
	}

	// Token: 0x060013D6 RID: 5078 RVA: 0x00082364 File Offset: 0x00080564
	private void ToggleRestartButton(bool enable)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "RestartButton");
		if (enable)
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = 1f;
		}
		else
		{
			objectExactMatch.GetComponent<UIPanel>().alpha = Tuning.Instance.ButtonDisableAlpha;
		}
		BoxCollider[] componentsInChildren = objectExactMatch.GetComponentsInChildren<BoxCollider>();
		foreach (BoxCollider boxCollider in componentsInChildren)
		{
			boxCollider.enabled = enable;
		}
	}

	// Token: 0x060013D7 RID: 5079 RVA: 0x0000E317 File Offset: 0x0000C517
	private void OnBackClicked()
	{
		this.OnResume();
	}

	// Token: 0x060013D8 RID: 5080 RVA: 0x0000E31F File Offset: 0x0000C51F
	private void OnQuit()
	{
		DirectorInformation.Paused = false;
		ScreenManager.Instance.OpenPopup("QuitConfirmationUI", false);
	}

	// Token: 0x060013D9 RID: 5081 RVA: 0x000823E0 File Offset: 0x000805E0
	private void OnRestart()
	{
		if (PremiumAccountManager.Instance.IsMember() && Tuning.Instance.PremiumAccountIgnoresFuel)
		{
			this.DoRestart();
		}
		else
		{
			ScreenManager.Instance.ShowConfirmationOkCancel("ID_UI_PAUSE_CONFIRM_RESTART_TITLE", "ID_UI_PAUSE_CONFIRM_RESTART_DESC", true, delegate(PopupScript.CALLBACK_BUTTON callbackButton)
			{
				if (callbackButton == PopupScript.CALLBACK_BUTTON.OK)
				{
					this.DoRestart();
				}
			});
		}
	}

	// Token: 0x060013DA RID: 5082 RVA: 0x00082438 File Offset: 0x00080638
	private void DoRestart()
	{
		if (Profile.Instance.UseEnergy(1, Profile.Instance.CurrentRaceId))
		{
			this.StopDirectorCamera();
			DirectorInformation.Paused = false;
			ScreenManager.Instance.CloseScreen("HudUI");
			Setup.Instance.Restart();
		}
	}

	// Token: 0x060013DB RID: 5083 RVA: 0x00082484 File Offset: 0x00080684
	private void StopDirectorCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			Camera camera = gameObject.camera;
			if (camera != null)
			{
				camera.enabled = false;
			}
		}
	}

	// Token: 0x060013DC RID: 5084 RVA: 0x000824C4 File Offset: 0x000806C4
	private void OnMusicSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.musicSlider, "NoSoundIcon");
		if (this.ms.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.MusicLevel = this.ms.sliderValue;
	}

	// Token: 0x060013DD RID: 5085 RVA: 0x00082528 File Offset: 0x00080728
	private void OnSFXSliderChange()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(this.SFXSlider, "NoSoundIcon");
		if (this.ss.sliderValue <= 0f)
		{
			objectExactMatch.SetActive(true);
		}
		else if (objectExactMatch.activeSelf)
		{
			objectExactMatch.SetActive(false);
		}
		AudioControl.SFXLevel = this.ss.sliderValue;
	}

	// Token: 0x060013DE RID: 5086 RVA: 0x0000D1CD File Offset: 0x0000B3CD
	private void OnControlsClicked()
	{
		ScreenManager.Instance.OpenPopup("ControlsUI", true);
	}

	// Token: 0x0400152A RID: 5418
	private GameObject musicSlider;

	// Token: 0x0400152B RID: 5419
	private UISlider ms;

	// Token: 0x0400152C RID: 5420
	private GameObject SFXSlider;

	// Token: 0x0400152D RID: 5421
	private UISlider ss;

	// Token: 0x0400152E RID: 5422
	private GameObject button;
}
