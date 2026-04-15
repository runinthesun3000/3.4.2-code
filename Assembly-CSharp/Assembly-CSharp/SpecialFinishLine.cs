using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000174 RID: 372
public class SpecialFinishLine : MonoBehaviour
{
	// Token: 0x060007E4 RID: 2020 RVA: 0x00036064 File Offset: 0x00034264
	private void Start()
	{
		this.SetupLocalPlayer();
		this.SetupAiPlayer();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "seconds_lbl");
		if (objectExactMatch != null)
		{
			this._checkPointText = objectExactMatch.GetComponent<UILabel>();
		}
		foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("_TintColor"));
			}
		}
		foreach (UILabel uilabel in base.gameObject.GetComponentsInChildren<UILabel>())
		{
			this._originalColors.Add(uilabel.gameObject, uilabel.color);
		}
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		this._raceType = raceDB.RaceType;
		if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			this._timeToBeat = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).heistGateTimes[0];
		}
		if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._cameraIcon = Util.GetObjectExactMatch(base.gameObject, "camera_icon");
			base.StartCoroutine("Blink");
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRAG || this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._lapTimes = raceDB.heistGateTimes;
			this._hideGate = true;
			this._timeToBeat = raceDB.heistGateTimes[0];
			this.HideGate();
		}
	}

	// Token: 0x060007E5 RID: 2021 RVA: 0x00036224 File Offset: 0x00034424
	private void SetupLocalPlayer()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._localPlayerController = gameObject.GetComponentInChildren<PlayerController>();
		if (this._localPlayerController != null && (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP) && this._lapTimes != null)
		{
			int num = this._lapTimes.Length;
			this._localPlayerController.LapTimes = new float[num];
		}
	}

	// Token: 0x060007E6 RID: 2022 RVA: 0x00036298 File Offset: 0x00034498
	private void SetupAiPlayer()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_AI");
		if (gameObject != null)
		{
			this._aiPlayerController = gameObject.GetComponentInChildren<PlayerController>();
			if (this._aiPlayerController != null && (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP) && this._lapTimes != null)
			{
				int num = this._lapTimes.Length;
				this._aiPlayerController.LapTimes = new float[num];
			}
		}
	}

	// Token: 0x060007E7 RID: 2023 RVA: 0x00036318 File Offset: 0x00034518
	private void Update()
	{
		if (this._localPlayerController == null)
		{
			this.SetupLocalPlayer();
			return;
		}
		if (this._hideGate && this._localPlayerController.TotalRaceTime > 4f && this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._hideGate = false;
			this.ShowGate();
		}
		else if (this._hideGate && this._localPlayerController.TotalRaceTime > 4f && this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this._hideGate = false;
		}
		if ((this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP || this._raceType == RaceDB.RACE_TYPE.DRAG) && this._localPlayerController == null)
		{
			this.SetupAiPlayer();
		}
		if (this._raceType == RaceDB.RACE_TYPE.WAREHOUSE || this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
			this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
			if (-this._timeDifference <= 0f)
			{
				if (!this._everythingRed && !this._everythingGreen)
				{
					this.EverythingRed();
				}
			}
			else if (-this._timeDifference < 3f && !this._blink)
			{
				base.StartCoroutine("Blink");
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP && this._cameraIcon != null && !this._raceFinished)
		{
			this._cameraBlink += global::UnityEngine.Time.deltaTime;
			if (this._cameraBlink > this._cameraBlinkTime)
			{
				this._cameraIcon.SetActive(!this._cameraIcon.activeSelf);
				this._cameraBlink = 0f;
			}
		}
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00036508 File Offset: 0x00034708
	private void HideGate()
	{
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Checkpoint");
		if (gameObject != null)
		{
			gameObject.SetActive(false);
		}
		else
		{
			gameObject = Util.GetObjectExactMatch(base.gameObject, "Gate_Speed_trap");
		}
		if (gameObject != null)
		{
			gameObject.SetActive(false);
		}
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00036564 File Offset: 0x00034764
	private void ShowGate()
	{
		GameObject gameObject = Util.GetObjectExactMatch(base.gameObject, "Checkpoint");
		if (gameObject != null)
		{
			gameObject.SetActive(true);
		}
		else
		{
			gameObject = Util.GetObjectExactMatch(base.gameObject, "Gate_Speed_trap");
		}
		if (gameObject != null)
		{
			gameObject.SetActive(true);
		}
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x000365C0 File Offset: 0x000347C0
	private IEnumerator Blink()
	{
		this._blink = true;
		Color originalColorLine = new Color(1f, 0.274509817f, 0f, 0.274509817f);
		Color originalColorGlow = new Color(1f, 0.4f, 0f, 0.274509817f);
		while (this._blink)
		{
			foreach (MeshRenderer r in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r != null)
				{
					r.material.SetColor("_TintColor", Color.yellow);
				}
			}
			foreach (UILabel lbl in base.gameObject.GetComponentsInChildren<UILabel>())
			{
				lbl.color = (Color)this._originalColors[lbl.gameObject];
			}
			yield return new WaitForSeconds(0.3f);
			foreach (MeshRenderer r2 in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r2 != null)
				{
					r2.material.SetColor("_TintColor", originalColorGlow);
				}
			}
			foreach (UILabel lbl2 in base.gameObject.GetComponentsInChildren<UILabel>())
			{
				lbl2.color = Color.yellow;
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x000365DC File Offset: 0x000347DC
	private void EverythingReset()
	{
		base.StopCoroutine("Blink");
		this._everythingRed = false;
		this._everythingGreen = false;
		foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				renderer.material.SetColor("_TintColor", (Color)this._originalColors[renderer.gameObject]);
			}
		}
		foreach (UILabel uilabel in base.gameObject.GetComponentsInChildren<UILabel>())
		{
			uilabel.color = (Color)this._originalColors[uilabel.gameObject];
		}
		this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
		this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x000366FC File Offset: 0x000348FC
	private void EverythingRed()
	{
		if (!this._everythingRed)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(1f, 0f, 0f, 0.274509817f);
			this._everythingRed = true;
			foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null)
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in base.gameObject.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.red;
			}
		}
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x000367BC File Offset: 0x000349BC
	private void EverythingGreen()
	{
		if (!this._everythingGreen)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(0f, 1f, 0f, 0.274509817f);
			this._everythingGreen = true;
			foreach (MeshRenderer renderer in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null)
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in base.gameObject.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.green;
			}
		}
	}

	// Token: 0x060007EE RID: 2030 RVA: 0x0003687C File Offset: 0x00034A7C
	public void FlipSpeedLabels()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Speed_Lbl");
		objectExactMatch.transform.localPosition = new Vector3(-10.3f, 1.94f, -0.135f);
		objectExactMatch.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Speed_Units");
		objectExactMatch2.transform.localPosition = new Vector3(-10.6f, 1.38f, -0.135f);
		objectExactMatch2.transform.localEulerAngles = new Vector3(0f, 180f, 0f);
	}

	// Token: 0x060007EF RID: 2031 RVA: 0x00036928 File Offset: 0x00034B28
	public void PlayerLapComplete()
	{
		if (this._raceType == RaceDB.RACE_TYPE.LAP)
		{
			if (this._localPlayerController.TotalRaceTime < this._timeToBeat)
			{
				float totalRaceTime = this._localPlayerController.TotalRaceTime;
				this._localPlayerController.LapTimes[this._localPlayerController.CurrentLap] = totalRaceTime;
				this._localPlayerController.CurrentLap++;
				if (this._localPlayerController.CurrentLap < this._lapTimes.Length)
				{
					this.EverythingReset();
					global::UnityEngine.Object[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(TJunctionDrift));
					for (int i = 0; i < array.Length; i++)
					{
						((TJunctionDrift)array[i]).Reset();
					}
					global::EB.Sequence.Component.Activate(this._localPlayerController.gameObject, "PlayerLapComplete", typeof(SequenceEvent_GameEvent));
					this._timeToBeat = this._lapTimes[this._localPlayerController.CurrentLap];
				}
				else
				{
					this._localPlayerController.SetFinishTime();
					this._localPlayerController.gameObject.GetComponent<CarEngine>().AutoShift = false;
					global::EB.Sequence.Component.Activate(this._localPlayerController.gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
				}
			}
			else
			{
				this._localPlayerController.SetFinishTime();
				this._localPlayerController.gameObject.GetComponent<CarEngine>().AutoShift = false;
				global::EB.Sequence.Component.Activate(this._localPlayerController.gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			float totalRaceTime2 = this._localPlayerController.TotalRaceTime;
			this._localPlayerController.LapTimes[this._localPlayerController.CurrentLap] = totalRaceTime2;
			this._localPlayerController.CurrentLap++;
			if (this._localPlayerController.CurrentLap < this._lapTimes.Length)
			{
				this.EverythingReset();
				global::UnityEngine.Object[] array2 = global::UnityEngine.Object.FindObjectsOfType(typeof(TJunctionDrift));
				for (int j = 0; j < array2.Length; j++)
				{
					((TJunctionDrift)array2[j]).Reset();
				}
				global::EB.Sequence.Component.Activate(this._localPlayerController.gameObject, "PlayerLapComplete", typeof(SequenceEvent_GameEvent));
				this._timeToBeat = this._lapTimes[this._localPlayerController.CurrentLap];
			}
			else
			{
				this._localPlayerController.SetFinishTime();
				this._localPlayerController.gameObject.GetComponent<CarEngine>().AutoShift = false;
				global::EB.Sequence.Component.Activate(this._localPlayerController.gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
			}
		}
		else if (this._raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._raceFinished = true;
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Speed_Lbl");
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Speed_Units");
			if (objectExactMatch != null)
			{
				objectExactMatch.SetActive(true);
				objectExactMatch.GetComponent<UILabel>().text = this._localPlayerController.Speed.ToString("0");
			}
			if (objectExactMatch2 != null)
			{
				objectExactMatch2.SetActive(true);
				objectExactMatch2.GetComponent<UILabel>().text = ((!Options.UseImperial) ? "ID_UI_HUD_SPDTYPE_KMH" : "ID_UI_HUD_SPDTYPE_MPH");
			}
			this._localPlayerController.SpeedTrapTopSpeed = this._localPlayerController.Speed;
			this._localPlayerController.SpeedTrapTopSpeedMph = this._localPlayerController.CurrentSpeedInMilesPerHour;
			this._localPlayerController.SpeedTrapTopSpeedKph = this._localPlayerController.CurrentSpeedInKilometersPerHour;
			float num = Mathf.Round(RaceManager.Instance.LocalPlayerController.SpeedTrapTopSpeed);
			float num2 = (float)GameHud.GetTargetSpeedInPreferredUnits();
			if (num >= num2)
			{
				this.EverythingGreen();
			}
			else
			{
				this.EverythingRed();
			}
			if (this._cameraIcon != null)
			{
				this._cameraIcon.SetActive(false);
			}
		}
	}

	// Token: 0x060007F0 RID: 2032 RVA: 0x00036D00 File Offset: 0x00034F00
	public void AiLapComplete()
	{
		if (this._aiPlayerController == null)
		{
			this.SetupAiPlayer();
		}
		if (this._aiPlayerController.CurrentLap < this._lapTimes.Length - 1)
		{
			float totalRaceTime = this._aiPlayerController.TotalRaceTime;
			this._aiPlayerController.LapTimes[this._aiPlayerController.CurrentLap] = totalRaceTime;
			this._aiPlayerController.CurrentLap++;
		}
		else
		{
			this._aiPlayerController.SetFinishTime();
			this._aiPlayerController.gameObject.GetComponent<CarEngine>().AutoShift = false;
			global::EB.Sequence.Component.Activate(this._aiPlayerController.gameObject, "AIFinishedRace", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x040007E0 RID: 2016
	private PlayerController _localPlayerController;

	// Token: 0x040007E1 RID: 2017
	private PlayerController _aiPlayerController;

	// Token: 0x040007E2 RID: 2018
	private UILabel _checkPointText;

	// Token: 0x040007E3 RID: 2019
	private bool _blink;

	// Token: 0x040007E4 RID: 2020
	private bool _everythingRed;

	// Token: 0x040007E5 RID: 2021
	private bool _everythingGreen;

	// Token: 0x040007E6 RID: 2022
	public float _timeToBeat;

	// Token: 0x040007E7 RID: 2023
	private float _timeDifference;

	// Token: 0x040007E8 RID: 2024
	private float[] _lapTimes;

	// Token: 0x040007E9 RID: 2025
	private Hashtable _originalColors = new Hashtable();

	// Token: 0x040007EA RID: 2026
	private GameObject _cameraIcon;

	// Token: 0x040007EB RID: 2027
	private float _cameraBlink;

	// Token: 0x040007EC RID: 2028
	private float _cameraBlinkTime = 0.3f;

	// Token: 0x040007ED RID: 2029
	private bool _raceFinished;

	// Token: 0x040007EE RID: 2030
	private RaceDB.RACE_TYPE _raceType;

	// Token: 0x040007EF RID: 2031
	private bool _hideGate;
}
