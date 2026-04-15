using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200015F RID: 351
public class LaunchController : MonoBehaviour
{
	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060006D5 RID: 1749 RVA: 0x000075B2 File Offset: 0x000057B2
	// (set) Token: 0x060006D6 RID: 1750 RVA: 0x000075BA File Offset: 0x000057BA
	public UserSettings.DIFFICULTY Difficulty { get; set; }

	// Token: 0x060006D7 RID: 1751 RVA: 0x000075C3 File Offset: 0x000057C3
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		this._playerController = base.gameObject.GetComponent<PlayerController>();
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060006D8 RID: 1752 RVA: 0x000075F8 File Offset: 0x000057F8
	public bool Skidding
	{
		get
		{
			return this._skidding;
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00007600 File Offset: 0x00005800
	// (set) Token: 0x060006DA RID: 1754 RVA: 0x00007608 File Offset: 0x00005808
	public bool CountdownStarted
	{
		get
		{
			return this._countdownStarted;
		}
		set
		{
			this._countdownStarted = value;
		}
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x00033BC4 File Offset: 0x00031DC4
	public bool Launch(float countDownTime)
	{
		if (this._launched)
		{
			return false;
		}
		if (this._carEngine.Gear != 0)
		{
			return false;
		}
		if (!this._countdownStarted)
		{
			return false;
		}
		this._carEngine.ShiftUp();
		this._carEngine.ForceToggleSkidding(true);
		this._carEngine.ToggleAdditionalBrakingForce(false);
		if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.EARLY;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GOOD;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.GREAT;
		}
		else if (countDownTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT))
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.PERFECT;
			this._carEngine.ForceToggleSkidding(false);
			if (this._playerController.IsAI && (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRAG || RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP))
			{
				Debug.Log("CHECKING IF I'M IN THE LIST");
				char[] array = new char[] { '&' };
				string[] array2 = Tuning.Instance.CarsThatWheelie.Split(array, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array2)
				{
					Debug.Log("Checking Name: " + text);
					if (this._playerController.GetComponent<CarData>().FriendlyName.Equals(text) && (this._playerController.name.ToLower().Contains("ff6") || this._playerController.name.ToLower().Contains("ff4")))
					{
						Debug.Log("Found name: " + text);
						AiDragDriver component = this._playerController.GetComponent<AiDragDriver>();
						if (component.Difficulty == UserSettings.DIFFICULTY.EXPERT)
						{
							EB.Sequence.Component.Activate(null, "PlayWheelieAnimationAI", typeof(SequenceEvent_GameEvent));
						}
					}
				}
			}
		}
		else
		{
			this._playerController.StartShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;
			this._carEngine.ForceToggleSkidding(false);
			this._carEngine.StartRace(2f, this._carEngine.PerfectShiftRPM);
		}
		EB.Sequence.Component.Activate(null, "OnPlayerCarLaunched", typeof(SequenceEvent_GameEvent));
		this._launched = true;
		if (!this._playerController.IsAI && this._raceStarted)
		{
			EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
		return true;
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00033E48 File Offset: 0x00032048
	public void StartRace()
	{
		this._raceStarted = true;
		switch (this._playerController.StartShiftQuality)
		{
		case PlayerController.START_SHIFT_QUALITY.EARLY:
		case PlayerController.START_SHIFT_QUALITY.GOOD:
		case PlayerController.START_SHIFT_QUALITY.GREAT:
			this._timeToStopSkidding = PlayerController.GetTotalSkiddingTime(this._playerController.StartShiftQuality);
			this._skidding = true;
			this._carEngine.ForceToggleSkidding(true);
			this._carEngine.ToggleAdditionalBrakingForce(true);
			break;
		case PlayerController.START_SHIFT_QUALITY.PERFECT:
			this._carEngine.ForceToggleSkidding(false);
			if (this.Difficulty == UserSettings.DIFFICULTY.EXPERT || !this._playerController.IsAI)
			{
				int carClass = (int)RaceManager.Instance.PlayerCarRecipe.CarClass;
				this._carEngine.CarNOS.ApplyBoost(Tuning.Instance.PerfectLaunchBoostDuration, Tuning.Instance.PerfectLaunchBoostTorque[carClass] + Tuning.Instance.PerfectLaunchBoostTorque[carClass] * this._carEngine.CarNOS.PerfectLaunchBoostIncPercentage);
			}
			break;
		case PlayerController.START_SHIFT_QUALITY.LATE:
			this._carEngine.ForceToggleSkidding(false);
			break;
		}
		if (!this._playerController.IsAI && this._carEngine.Gear > 0)
		{
			EB.Sequence.Component.Activate(null, "PlayerCarStartedMoving", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00033F8C File Offset: 0x0003218C
	public void UpdateCountdown(float remainingTime)
	{
		if (!this._playerController.IsAI)
		{
			return;
		}
		switch (this.Difficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
		case UserSettings.DIFFICULTY.EASY:
			if (remainingTime > PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GOOD) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.EARLY))
			{
				this.Launch(remainingTime);
			}
			break;
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
			if (remainingTime >= PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.PERFECT) && remainingTime < PlayerController.GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY.GREAT))
			{
				this.Launch(remainingTime);
			}
			break;
		}
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x00034034 File Offset: 0x00032234
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (!this._raceStarted && this._countdownStarted)
		{
			if ((float)this._carEngine.Gear > 0f)
			{
				this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			}
			else
			{
				if (this._carEngine.RPM > this._carEngine.CarTorque.PerfectShiftRPM(0))
				{
					this._rpmOscillating = true;
				}
				if (this._rpmOscillating)
				{
					this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
				else
				{
					this._carEngine.RevEngine(200f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
				}
			}
		}
		if (this._raceStarted && this.Skidding)
		{
			this._carEngine.RevEngine(this._carEngine.CarTorque._revRPMIncAmount, this._carEngine.CarTorque._minRevRPM, this._carEngine.CarTorque._maxRevRPM);
			if (this._playerController.TotalRaceTime >= this._timeToStopSkidding)
			{
				this._skidding = false;
				this._carEngine.ForceToggleSkidding(false);
			}
			else
			{
				float num = 1f - this._playerController.TotalRaceTime / this._timeToStopSkidding;
				this._carEngine.AdditionalBrakingForceMultiplier = num - num * this._carEngine.CarBrake.LaunchBrakingForceDecPercentage;
			}
		}
		if (this._raceStarted && this._carEngine.Gear == 0)
		{
			this._carEngine.RevEngine(20f, this._carEngine.CarTorque.PerfectShiftRPM(0) - 40f, this._carEngine.CarTorque.PerfectShiftRPM(0));
		}
	}

	// Token: 0x0400073B RID: 1851
	private CarEngine _carEngine;

	// Token: 0x0400073C RID: 1852
	private CarController _carController;

	// Token: 0x0400073D RID: 1853
	private PlayerController _playerController;

	// Token: 0x0400073E RID: 1854
	private float _timeToStopSkidding;

	// Token: 0x0400073F RID: 1855
	private bool _skidding;

	// Token: 0x04000740 RID: 1856
	private bool _countdownStarted;

	// Token: 0x04000741 RID: 1857
	private bool _raceStarted;

	// Token: 0x04000742 RID: 1858
	private bool _rpmOscillating;

	// Token: 0x04000743 RID: 1859
	private bool _launched;
}
