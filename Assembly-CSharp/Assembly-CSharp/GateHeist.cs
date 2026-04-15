using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000259 RID: 601
public class GateHeist : MonoBehaviour
{
	// Token: 0x06000EEE RID: 3822 RVA: 0x0005F908 File Offset: 0x0005DB08
	private void Start()
	{
		this.SetupLocalPlayer();
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			this._distanceBetweenFlipCarAndTrigger = Mathf.Abs(this._flipCar.transform.localPosition.z - Util.GetObjectExactMatch(base.gameObject, "OnFlipCarFail").transform.localPosition.z);
			this._timeToStartDriving = this._distanceBetweenFlipCarAndTrigger / this._speed;
			global::EB.Sequence.Component.Activate(null, "OnFlipCarSequenceStart", typeof(SequenceEvent_GameEvent));
		}
		this._checkPoint = Util.GetObjectExactMatch(base.gameObject, "Checkpoint");
		this._checkPointText = Util.GetObjectExactMatch(this._checkPoint, "seconds_lbl").GetComponent<UILabel>();
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				this._originalColors.Add(renderer.gameObject, renderer.material.GetColor("_TintColor"));
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			this._originalColors.Add(uilabel.gameObject, uilabel.color);
		}
	}

	// Token: 0x170002BF RID: 703
	// (get) Token: 0x06000EEF RID: 3823 RVA: 0x0000BA2E File Offset: 0x00009C2E
	public float GateDistance
	{
		get
		{
			return this._gateDistance;
		}
	}

	// Token: 0x170002C0 RID: 704
	// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x0000BA3F File Offset: 0x00009C3F
	// (set) Token: 0x06000EF0 RID: 3824 RVA: 0x0000BA36 File Offset: 0x00009C36
	public float TimeToBeat
	{
		get
		{
			return this._timeToBeat;
		}
		set
		{
			this._timeToBeat = value;
		}
	}

	// Token: 0x170002C1 RID: 705
	// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x0000BA50 File Offset: 0x00009C50
	// (set) Token: 0x06000EF2 RID: 3826 RVA: 0x0000BA47 File Offset: 0x00009C47
	public float DistanceFromStartLine
	{
		get
		{
			return this._distanceFromStartLine;
		}
		set
		{
			this._distanceFromStartLine = value;
		}
	}

	// Token: 0x06000EF4 RID: 3828 RVA: 0x0000BA58 File Offset: 0x00009C58
	public void ActivateSecurity()
	{
		if (!this._carHasReachedOnGateStartTrigger)
		{
			this.PlayGateAnimation();
		}
		if (this._currentState == GateHeist.GateState.WAITING)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
	}

	// Token: 0x06000EF5 RID: 3829 RVA: 0x0000BA7D File Offset: 0x00009C7D
	public void OnStraightaway()
	{
		this._onStraightaway = true;
	}

	// Token: 0x06000EF6 RID: 3830 RVA: 0x0005FA7C File Offset: 0x0005DC7C
	public void OnGateOver(GameObject gameObject)
	{
		if (gameObject.transform.root.tag != "Player" || this._localPlayerController == null)
		{
			return;
		}
		if (!this._localPlayerController.GetComponent<CarEngine>().EngineOn)
		{
			return;
		}
		if (this.failClose)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		else if (this.failSuccessClose)
		{
			this._timeDifference = 0.5f;
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateOver", typeof(SequenceEvent_GameEvent));
		if (DebugSettings.InSimulation)
		{
			DebugSettings.GateTimeString += string.Format("{0:0.00}, ", gameObject.transform.parent.GetComponent<PlayerController>().TotalRaceTime);
		}
		if (this._currentState == GateHeist.GateState.WAITING || this._currentState == GateHeist.GateState.SUCCESS)
		{
			if (this._timeDifference > 0f)
			{
				this._timeDifference = -0.001f;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.SUCCESS;
			this.SendHudMessage(this._timeDifference.ToString("0.000") + "s EARLY!", Color.green, 2f);
			if (this._timeDifference < -1f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccess", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			else if (this._timeDifference < 0f)
			{
				this.EverythingGreen();
				global::EB.Sequence.Component.Activate(base.gameObject, "OnGateSuccessClose", typeof(SequenceEvent_GameEvent));
				this._currentState = GateHeist.GateState.OVER;
			}
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
		}
		else if (this._currentState == GateHeist.GateState.FAIL)
		{
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
			AchievementManager.AddHeistLost(this._gateType);
		}
	}

	// Token: 0x06000EF7 RID: 3831 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
	public void OnCheckWin(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag == "Player" && this._currentState != GateHeist.GateState.OVER)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			if (num2 > this._timeDifference)
			{
				this._currentState = GateHeist.GateState.SUCCESS;
				return;
			}
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Debug.Log(string.Concat(new object[]
			{
				"Actual time: ",
				this._localPlayerController.TotalRaceTime,
				" --- Adding: ",
				num2
			}), new object[0]);
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailClose", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(this._gateType);
			this._currentState = GateHeist.GateState.OVER;
			this.EverythingRed();
			this._checkPointText.text = "0.000";
			global::EB.Sequence.Component.Activate(base.gameObject, "OnCheckWin", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000EF8 RID: 3832 RVA: 0x0000BA86 File Offset: 0x00009C86
	public void OnGateCleared(GameObject gameObject)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnGateCleared", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EF9 RID: 3833 RVA: 0x0005FE78 File Offset: 0x0005E078
	public void OnGateStart(GameObject collisionObject)
	{
		if (collisionObject.transform.root.tag != "Player")
		{
			return;
		}
		this._carHasReachedOnGateStartTrigger = true;
		if (this.failEarly)
		{
			this._currentState = GateHeist.GateState.FAIL;
		}
		if (this._currentState == GateHeist.GateState.FAIL)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "OnGateOver");
			float halfCarLength = collisionObject.transform.root.GetComponentInChildren<PlayerController>().HalfCarLength;
			float num = objectExactMatch.transform.InverseTransformPoint(collisionObject.transform.position).z + halfCarLength + objectExactMatch.GetComponent<BoxCollider>().size.z * 0.5f;
			float num2 = num / collisionObject.transform.root.gameObject.GetComponentInChildren<CarEngine>().Speed;
			this._localPlayerController.TotalRaceTime += Mathf.Abs(num2);
			global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			RaceManager.Instance.LocalPlayerController.CompletedRaceSuccessfully = false;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateFailEarly", typeof(SequenceEvent_GameEvent));
			this._currentState = GateHeist.GateState.OVER;
		}
		else
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnGateStart", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000EFA RID: 3834 RVA: 0x0005FFD0 File Offset: 0x0005E1D0
	private void SetupLocalPlayer()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		this._localPlayerController = gameObject.GetComponentInChildren<PlayerController>();
	}

	// Token: 0x06000EFB RID: 3835 RVA: 0x0005FFF4 File Offset: 0x0005E1F4
	private void PlayGateAnimation()
	{
		if (!this._animsPlayed && this._gateType != GateHeist.HEIST_GATE_TYPE.FLIP_CAR)
		{
			foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
			{
				if (animation.gameObject.name == "bollards_anim")
				{
					if (animation["bollards_activate_01"] != null)
					{
						animation["bollards_activate_01"].speed = 1f;
					}
					else
					{
						global::EB.Debug.LogError("BOLLARDS NO LONGER CONTAIN ANIMATION: bollards_activate_01", new object[0]);
					}
				}
				animation.Play();
			}
			this._animsPlayed = true;
		}
	}

	// Token: 0x06000EFC RID: 3836 RVA: 0x000600A4 File Offset: 0x0005E2A4
	private IEnumerator DisplayText(string text, Color color)
	{
		this._displayingText = true;
		this.SendHudMessage(text, color, 1f);
		yield return new WaitForSeconds(1f);
		this._displayingText = false;
		yield break;
	}

	// Token: 0x06000EFD RID: 3837 RVA: 0x000600DC File Offset: 0x0005E2DC
	private void SendHudMessage(string message, Color color, float duration)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = new SequenceEvent_HudMessage.HudMessageSETarget(message, color, duration);
		global::EB.Sequence.Component.Activate(base.gameObject, hudMessageSETarget, typeof(SequenceEvent_HudMessage));
	}

	// Token: 0x06000EFE RID: 3838 RVA: 0x00060108 File Offset: 0x0005E308
	private void FlipCarStart()
	{
		this._flipCarDriveInStartTime = global::UnityEngine.Time.time;
		this._flipCarDriveInEndTime = global::UnityEngine.Time.time + 2f;
		this._flipCarDriveInAnimStarted = true;
		Util.GetObjectExactMatch(this._flipCar, "Model").animation["flipcar_driving_in"].speed = 1f;
	}

	// Token: 0x06000EFF RID: 3839 RVA: 0x0000BAA2 File Offset: 0x00009CA2
	private void OnFlipCarEnter(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarEnter", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F00 RID: 3840 RVA: 0x00060164 File Offset: 0x0005E364
	private void OnFlipCarSuccess(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player" && !this._failedFlipCar && !this._flipCarSuccess)
		{
			if (this._timeDifference >= 0f)
			{
				this._failedFlipCar = true;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
				global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
			}
			else
			{
				this._flipCarSuccess = true;
				global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarSuccess", typeof(SequenceEvent_GameEvent));
				global::EB.Sequence.Component.Activate(base.gameObject, "OnResetGateTime", typeof(SequenceEvent_GameEvent));
			}
		}
	}

	// Token: 0x06000F01 RID: 3841 RVA: 0x00002A75 File Offset: 0x00000C75
	public void OnFlipCarFail(GameObject collisionObject)
	{
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x00060228 File Offset: 0x0005E428
	public void OnFlipCarCollision(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player")
		{
			RaceManager.Instance.FlipCarFail = true;
			this._failedFlipCar = true;
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarFail", typeof(SequenceEvent_GameEvent));
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarCollision", typeof(SequenceEvent_GameEvent));
			AchievementManager.AddHeistLost(GateHeist.HEIST_GATE_TYPE.FLIP_CAR);
		}
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0000BAD3 File Offset: 0x00009CD3
	public void OnFlipCarPlaySound(GameObject collisionObject)
	{
		if (collisionObject.tag == "Player" && this._failedFlipCar)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "OnFlipCarPlaySound", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000F04 RID: 3844 RVA: 0x00060298 File Offset: 0x0005E498
	public void Update()
	{
		if (this._localPlayerController == null)
		{
			this.SetupLocalPlayer();
			return;
		}
		if (this._overrideCheckpointTime)
		{
			return;
		}
		if (!this._everythingRed && !this._everythingGreen && this._currentState != GateHeist.GateState.SUCCESS && this._currentState != GateHeist.GateState.OVER)
		{
			this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
			this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
		}
		if (-this._timeDifference <= 0f)
		{
			if (!this._everythingRed && !this._everythingGreen)
			{
				this.EverythingRed();
				this.ActivateSecurity();
			}
		}
		else if (-this._timeDifference < 3f && !this._blink)
		{
			base.StartCoroutine("Blink");
		}
		if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._timeDifference > -this._timeToStartDriving - 2f && this._onStraightaway && !this._flipCarDriveInAnimStarted && !this._driving)
		{
			this.FlipCarStart();
		}
		else if (this._gateType == GateHeist.HEIST_GATE_TYPE.FLIP_CAR && this._flipCarDriveInAnimStarted && global::UnityEngine.Time.time > this._flipCarDriveInEndTime)
		{
			this._driving = true;
		}
		if (this._driving)
		{
			if (this._flipCarSuccess)
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed * Tuning.Instance.FlipCarSuccessSpeedMultiplier));
			}
			else
			{
				this._flipCar.transform.Translate(new Vector3(0f, 0f, global::UnityEngine.Time.deltaTime * this._speed));
			}
		}
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x00060498 File Offset: 0x0005E698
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
					if (r.name == "street_glow")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
					else if (r.name == "gate_line")
					{
						r.material.SetColor("_TintColor", Color.yellow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
			foreach (MeshRenderer r2 in base.gameObject.GetComponentsInChildren<MeshRenderer>())
			{
				if (r2 != null)
				{
					if (r2.name == "street_glow")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
					else if (r2.name == "gate_line")
					{
						r2.material.SetColor("_TintColor", originalColorGlow);
					}
				}
			}
			yield return new WaitForSeconds(0.3f);
		}
		yield break;
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x000604B4 File Offset: 0x0005E6B4
	private void EverythingReset()
	{
		this._everythingRed = false;
		this._everythingGreen = false;
		foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
		{
			if (renderer != null && renderer.name != "gate_bg")
			{
				renderer.material.SetColor("_TintColor", (Color)this._originalColors[renderer.gameObject]);
			}
		}
		foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
		{
			uilabel.color = (Color)this._originalColors[uilabel.gameObject];
		}
		this._timeDifference = this._localPlayerController.TotalRaceTime - this._timeToBeat;
		this._checkPointText.text = Mathf.Clamp(-this._timeDifference, 0f, 99f).ToString("0.000");
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x000605CC File Offset: 0x0005E7CC
	private void EverythingRed()
	{
		if (!this._everythingRed)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(1f, 0f, 0f, 0.274509817f);
			this._everythingRed = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.red;
			}
		}
	}

	// Token: 0x06000F08 RID: 3848 RVA: 0x000606A0 File Offset: 0x0005E8A0
	private void EverythingGreen()
	{
		if (!this._everythingGreen)
		{
			base.StopCoroutine("Blink");
			Color color = new Color(0f, 1f, 0f, 0.274509817f);
			this._everythingGreen = true;
			foreach (MeshRenderer renderer in this._checkPoint.GetComponentsInChildren<MeshRenderer>())
			{
				if (renderer != null && renderer.name != "gate_bg")
				{
					renderer.material.SetColor("_TintColor", color);
				}
			}
			foreach (UILabel uilabel in this._checkPoint.GetComponentsInChildren<UILabel>())
			{
				uilabel.color = Color.green;
			}
		}
	}

	// Token: 0x06000F09 RID: 3849 RVA: 0x0000BB0F File Offset: 0x00009D0F
	private void ForceCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, false));
	}

	// Token: 0x06000F0A RID: 3850 RVA: 0x0000BB2B File Offset: 0x00009D2B
	private void ForcePauseCheckpointTime(float time)
	{
		base.StopCoroutine("OverrideCheckpointTime");
		base.StartCoroutine(this.OverrideCheckpointTime(time, true));
	}

	// Token: 0x06000F0B RID: 3851 RVA: 0x00060774 File Offset: 0x0005E974
	private IEnumerator OverrideCheckpointTime(float setTime, bool paused)
	{
		this._overrideCheckpointTime = true;
		float startTime = global::UnityEngine.Time.time;
		float displayedTime = setTime;
		while (this._overrideCheckpointTime)
		{
			if (!paused)
			{
				displayedTime = setTime - (global::UnityEngine.Time.time - startTime);
				displayedTime = Mathf.Clamp(displayedTime, 0f, 100f);
			}
			this._checkPointText.text = displayedTime.ToString("0.000");
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000F0C RID: 3852 RVA: 0x000607AC File Offset: 0x0005E9AC
	private void ForcePlayAnimation()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Play();
		}
		this.EverythingRed();
	}

	// Token: 0x06000F0D RID: 3853 RVA: 0x000607EC File Offset: 0x0005E9EC
	private void ForceReset()
	{
		foreach (Animation animation in base.gameObject.GetComponentsInChildren<Animation>())
		{
			animation.Stop();
		}
		base.StopCoroutine("OverrideCheckpointTime");
		this._overrideCheckpointTime = false;
		this.EverythingReset();
	}

	// Token: 0x04000EF1 RID: 3825
	public bool failEarly;

	// Token: 0x04000EF2 RID: 3826
	public bool failClose;

	// Token: 0x04000EF3 RID: 3827
	public bool failSuccessClose;

	// Token: 0x04000EF4 RID: 3828
	public GateHeist.HEIST_GATE_TYPE _gateType;

	// Token: 0x04000EF5 RID: 3829
	public GameObject _gateObject;

	// Token: 0x04000EF6 RID: 3830
	public GameObject _flipCar;

	// Token: 0x04000EF7 RID: 3831
	public float _gateDistance;

	// Token: 0x04000EF8 RID: 3832
	private float _distanceFromStartLine;

	// Token: 0x04000EF9 RID: 3833
	public float _timeToBeat;

	// Token: 0x04000EFA RID: 3834
	private float _timeDifference;

	// Token: 0x04000EFB RID: 3835
	private GateHeist.GateState _currentState;

	// Token: 0x04000EFC RID: 3836
	private bool _animsPlayed;

	// Token: 0x04000EFD RID: 3837
	private bool _displayingText;

	// Token: 0x04000EFE RID: 3838
	private bool _driving;

	// Token: 0x04000EFF RID: 3839
	private bool _flipCarDriveInAnimStarted;

	// Token: 0x04000F00 RID: 3840
	private float _flipCarDriveInStartTime;

	// Token: 0x04000F01 RID: 3841
	private float _flipCarDriveInEndTime = 999f;

	// Token: 0x04000F02 RID: 3842
	private float _speed = 44.44f;

	// Token: 0x04000F03 RID: 3843
	private float _distanceBetweenFlipCarAndTrigger;

	// Token: 0x04000F04 RID: 3844
	private float _timeToStartDriving;

	// Token: 0x04000F05 RID: 3845
	private bool _failedFlipCar;

	// Token: 0x04000F06 RID: 3846
	private bool _flipCarSuccess;

	// Token: 0x04000F07 RID: 3847
	private bool _carHasReachedOnGateStartTrigger;

	// Token: 0x04000F08 RID: 3848
	private PlayerController _localPlayerController;

	// Token: 0x04000F09 RID: 3849
	private GameObject _checkPoint;

	// Token: 0x04000F0A RID: 3850
	private UILabel _checkPointText;

	// Token: 0x04000F0B RID: 3851
	private bool _blink;

	// Token: 0x04000F0C RID: 3852
	private bool _everythingRed;

	// Token: 0x04000F0D RID: 3853
	private bool _everythingGreen;

	// Token: 0x04000F0E RID: 3854
	private bool _overrideCheckpointTime;

	// Token: 0x04000F0F RID: 3855
	private bool _onStraightaway;

	// Token: 0x04000F10 RID: 3856
	private Hashtable _originalColors = new Hashtable();

	// Token: 0x0200025A RID: 602
	public enum HEIST_GATE_TYPE
	{
		// Token: 0x04000F12 RID: 3858
		TIRE_SPIKE,
		// Token: 0x04000F13 RID: 3859
		BOLLARD,
		// Token: 0x04000F14 RID: 3860
		FLIP_CAR
	}

	// Token: 0x0200025B RID: 603
	public enum GateState
	{
		// Token: 0x04000F16 RID: 3862
		WAITING,
		// Token: 0x04000F17 RID: 3863
		FAIL,
		// Token: 0x04000F18 RID: 3864
		SUCCESS,
		// Token: 0x04000F19 RID: 3865
		OVER
	}
}
