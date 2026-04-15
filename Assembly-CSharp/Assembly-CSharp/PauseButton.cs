using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020002FF RID: 767
public class PauseButton : MonoBehaviour
{
	// Token: 0x060013CD RID: 5069 RVA: 0x0000E2F0 File Offset: 0x0000C4F0
	private void Update()
	{
		if (FastGamepad.Instance.Paused() && base.collider.enabled)
		{
			this.ButtonHit();
		}
	}

	// Token: 0x060013CE RID: 5070 RVA: 0x00081ED0 File Offset: 0x000800D0
	public void ButtonHit()
	{
		global::EB.Debug.Log("PAUSED HIT", new object[0]);
		this.isPaused = !this.isPaused;
		if (this.isPaused && RaceManager.Instance.LocalPlayerController.FinishTime == 0f)
		{
			this.DoPause();
		}
		else
		{
			if (RaceManager.Instance.LocalPlayerController.TotalRaceTime == 0f || this._lastTimeScale < 1f)
			{
				global::UnityEngine.Time.timeScale = 1f;
				foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
				{
					gameObject.GetComponent<Director>().Resume();
				}
				RaceManager.EnablePlayerEngine(true);
				RaceManager.EnableAIEngine(true);
				AudioControl.Mute(false);
				PauseManager.ResumeAll();
				FPSHUD.Instance.ToggleCaptureAverageRaceFps(true);
			}
			else
			{
				global::EB.Sequence.Component.Activate(null, "OnGamePlayResume", typeof(SequenceEvent_GameEvent));
			}
			ScreenManager.Instance.CloseAllPopups();
			ScreenManager.Instance.CloseScreen("PauseUI");
		}
	}

	// Token: 0x060013CF RID: 5071 RVA: 0x00081FE4 File Offset: 0x000801E4
	private void OnApplicationPause(bool paused)
	{
		if (!paused && !this.isPaused && !RaceManager.Instance.RaceEnded && RaceManager.Instance.HUDManager != null)
		{
			if (RaceManager.Instance.HUDManager.CountdownStarted() && global::UnityEngine.Time.timeScale > 0f && RaceManager.Instance.LocalPlayerCarEngine.EngineOn)
			{
				this.DoPause();
			}
			else if (RaceManager.Instance.HUDManager._gameHud.Resuming)
			{
				this.DoPause();
			}
		}
	}

	// Token: 0x060013D0 RID: 5072 RVA: 0x00082084 File Offset: 0x00080284
	private void DoPause()
	{
		this.isPaused = true;
		this._lastTimeScale = global::UnityEngine.Time.timeScale;
		global::UnityEngine.Time.timeScale = 0f;
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("Director"))
		{
			gameObject.GetComponent<Director>().Pause();
		}
		RaceManager.EnablePlayerEngine(false);
		RaceManager.EnableAIEngine(false);
		PauseManager.PauseAll();
		FPSHUD.Instance.ToggleCaptureAverageRaceFps(false);
		ScreenManager.Instance.OpenScreen("PauseUI", true);
	}

	// Token: 0x04001528 RID: 5416
	internal bool isPaused;

	// Token: 0x04001529 RID: 5417
	private float _lastTimeScale = 1f;
}
