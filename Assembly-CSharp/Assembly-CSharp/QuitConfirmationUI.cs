using System;
using UnityEngine;

// Token: 0x0200031A RID: 794
public class QuitConfirmationUI : MonoBehaviour
{
	// Token: 0x060014A4 RID: 5284 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x060014A5 RID: 5285 RVA: 0x000888B4 File Offset: 0x00086AB4
	private void OnYes()
	{
		if (!this._closing)
		{
			this._closing = true;
			this.StopDirectorCamera();
			DebugSettings.DemoRaceType = DebugSettings.DEBUG_SETTING_NONE;
			Time.timeScale = 1f;
			Profile.Instance.AddRaceLost(Profile.Instance.CurrentRaceId);
			Profile.Instance.JustFinishedRaceId = Profile.Instance.CurrentRaceId;
			ScreenManager.Instance.ClosePopup();
			Setup.Instance.LoadMainScene();
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.RACE_WARS)
			{
				RaceWarsManager.Instance.ReportResult(false);
			}
		}
	}

	// Token: 0x060014A6 RID: 5286 RVA: 0x0000E955 File Offset: 0x0000CB55
	private void OnCancel()
	{
		if (!this._closing)
		{
			this._closing = true;
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x060014A7 RID: 5287 RVA: 0x00082484 File Offset: 0x00080684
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

	// Token: 0x040015EE RID: 5614
	private bool _closing;
}
