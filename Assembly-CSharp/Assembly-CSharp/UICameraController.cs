using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class UICameraController : MonoBehaviour
{
	// Token: 0x17000024 RID: 36
	// (get) Token: 0x060000CF RID: 207 RVA: 0x00002B4A File Offset: 0x00000D4A
	public static UICameraController Instance
	{
		get
		{
			return UICameraController._instance;
		}
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x0001387C File Offset: 0x00011A7C
	private void Awake()
	{
		UICameraController._instance = this;
		this._audioEmitter = base.gameObject.AddComponent<AudioEmitter>();
		foreach (object obj in Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)))
		{
			CarDB.VISUAL_UPGRADE_CATEGORY visual_UPGRADE_CATEGORY = (CarDB.VISUAL_UPGRADE_CATEGORY)((int)obj);
			if (visual_UPGRADE_CATEGORY != CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL && visual_UPGRADE_CATEGORY != CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL)
			{
				this._visualUpgradeLocatorList[visual_UPGRADE_CATEGORY] = Util.GetObjectExactMatch(base.gameObject, "Locator_" + visual_UPGRADE_CATEGORY.ToString());
			}
		}
		DirectorInformation.Paused = false;
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00013940 File Offset: 0x00011B40
	private IEnumerator Start()
	{
		while (Assets.IsLoadingScene)
		{
			yield return 1;
		}
		this.Setup();
		yield break;
	}

	// Token: 0x17000025 RID: 37
	// (get) Token: 0x060000D2 RID: 210 RVA: 0x00002B51 File Offset: 0x00000D51
	public float CameraTransitionProgress
	{
		get
		{
			return this._progress;
		}
	}

	// Token: 0x17000026 RID: 38
	// (get) Token: 0x060000D3 RID: 211 RVA: 0x00002B59 File Offset: 0x00000D59
	public float ZoomProgress
	{
		get
		{
			return this._zoomProgress;
		}
	}

	// Token: 0x17000027 RID: 39
	// (get) Token: 0x060000D4 RID: 212 RVA: 0x00002B61 File Offset: 0x00000D61
	public bool IsReadyForNewTrackPiece
	{
		get
		{
			return this._isReadyForNewTrackPiece;
		}
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x0001395C File Offset: 0x00011B5C
	private void Setup()
	{
		this._homePosition = GameObject.Find(this.Screens[0].TriggerName + "_LOCATOR").transform.position;
		this._homeFocus = GameObject.Find(this.Screens[0].TriggerName + "_FOCUS").transform;
		this._currentDegreesOfFreedom = this.Screens[0].DegreesOfFreedom;
		this._currentFocus = GameObject.Find("CameraContainer").transform;
		this._currentFocus.position = this._homeFocus.position;
		this._targetFocus = this._homeFocus.position;
		this._targetPosition = this._homePosition;
		this._mainCamera = GameObject.Find("Main Camera");
		this._mainCamera.transform.parent = this._currentFocus;
		this._mainCamera.transform.position = this._targetPosition;
		this._mainCamera.transform.LookAt(this._currentFocus);
		this._mainCamera.GetComponentInChildren<CameraRotation>().UI = this;
		this._currentSelection = this.Screens[0].TriggerName;
		this._progress = 1f;
		this._mapMaterials = GameObject.Find("LOCATOR_MAP").GetComponentsInChildren<Renderer>();
		this._locator_player = GameObject.Find("LOCATOR_PLAYER");
		this._locatorStart = GameObject.Find("LOCATOR_START");
		this.CurrentScreen = UICameraController.ScreenType.GarageMain;
		this._mainCamera.camera.fov = 40f;
		MapManager.Instance.ShowMap(false);
		this._locator_garage = GameObject.Find("LOCATOR_GARAGE").transform.GetChild(0).gameObject;
		this._initialized = true;
		global::EB.Sequence.Component.Activate(null, "OnUICameraControllerSetupComplete", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x00013B30 File Offset: 0x00011D30
	private void Update()
	{
		if (this._raceLoading)
		{
			return;
		}
		if (this._mainCamera != null && this._initialized)
		{
			if (this._progress < 1f)
			{
				if (this.CurrentScreen == UICameraController.ScreenType.Visual)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 5f;
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus);
					if (this._progress > 1f)
					{
						this.ProgressComplete();
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && this._raceHit)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 1.5f;
					foreach (Renderer renderer in this._mapMaterials)
					{
						foreach (Material material in renderer.materials)
						{
							if (material.HasProperty("_TintColor"))
							{
								material.SetColor("_TintColor", new Color(material.GetColor("_TintColor").r, material.GetColor("_TintColor").g, material.GetColor("_TintColor").b, 1f - this._progress));
							}
						}
					}
					if (this._progress > 1f)
					{
						global::EB.Debug.Log("UICameraController Update: MapUI.Instance.LoadRace", new object[0]);
						if (MapUI.Instance != null)
						{
							MapUI.Instance.LoadRace();
							this._raceLoading = true;
							this._inputEnabled = false;
						}
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && !this._newMapFocus)
				{
					if (this._progress == 0f)
					{
						this._startingCameraPosition = this._mainCamera.transform.position;
						GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(false);
					}
					if (this._previousSelection == "MY_CARS")
					{
						this.StopCameraMovement();
						if (MapManager.Instance.gameObject != null)
						{
							MapManager.Instance.ShowMap(true);
						}
						this.ProgressComplete();
						this._newMapFocus = false;
					}
					else if (this._progress < 0.25f)
					{
						this._progress += global::UnityEngine.Time.deltaTime * 0.5f;
						this._mainCamera.transform.position = Vector3.Lerp(this._startingCameraPosition, new Vector3(0f, 6f, -1f), this._progress * 4f);
						this._mainCamera.transform.LookAt(this._currentFocus);
						if (this._progress > 0.25f)
						{
							this._startingCameraPosition = this._mainCamera.transform.position;
							global::EB.Debug.Log("UICameraController Update: GO TO MAP", new object[0]);
							if (MapManager.Instance.gameObject != null)
							{
								MapManager.Instance.ShowMap(true);
							}
							GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
							if (objectExactMatch != null)
							{
								objectExactMatch.SetActive(false);
							}
							if (this._locator_garage != null)
							{
								this._locator_garage.SetActive(false);
							}
						}
					}
					else
					{
						this._progress += global::UnityEngine.Time.deltaTime * 0.5f;
						Vector3 vector = Vector3.Lerp(new Vector3(0f, this.MAP_MIN_CAMERA_HEIGHT * 2f, -1f), new Vector3(this._currentFocus.position.x, this.MAP_MIN_CAMERA_HEIGHT, this._currentFocus.position.z - 750f), (this._progress - 0.25f) / 0.75f);
						this._mainCamera.transform.position = Vector3.Lerp(this._startingCameraPosition, vector, (this._progress - 0.25f) / 0.75f);
						this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
						this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, (this._progress - 0.25f) / 0.75f);
						if (this._progress > 1f)
						{
							this.ProgressComplete();
							global::EB.Debug.Log("UICameraController Update: UpdateMapUI", new object[0]);
							this.SetDefaultPositions();
							if (Profile.Instance.Recipe != null)
							{
								int num = (int)(Profile.Instance.Recipe.CarClass + 1);
								int @class = (int)MapManager.GetClass(Profile.Instance.CurrentMapId);
								bool flag = RaceDB.RACE_MODE.RACE_WARS == RaceDB.GetRaceMode(Profile.Instance.CurrentMapId);
								if ((num != @class || flag) && Profile.Instance != null && Profile.Instance.CurrentMapId != null && CarManager.Instance.OwnedCars.Count > 0)
								{
									string text = string.Empty;
									if (Profile.Instance.Recipe.CarClass > CarClass.CAR_CLASS.FIVE)
									{
										text = MapManager.GetClassPrefix((MapManager.Class)num) + "_drag_challenge_01";
									}
									else
									{
										text = MapManager.GetClassPrefix((MapManager.Class)num) + "_story_01";
									}
									global::EB.Debug.Log(string.Concat(new object[]
									{
										"UICameraController Update: carTier = ",
										num,
										", currentMissionTier = ",
										@class,
										", Changing CurrentMapId from ",
										Profile.Instance.CurrentMapId,
										" to ",
										text
									}), new object[0]);
									Profile.Instance.CurrentMapId = text;
								}
								if (MapManager.Instance.gameObject != null)
								{
									this.UpdateMapUI(MapManager.Instance.FindChild(Profile.Instance.CurrentMapId), true);
								}
							}
						}
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map && this._newMapFocus)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 2f;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress * this._progress);
					this.ProcessInput();
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: MAP SELECTION MADE", new object[0]);
						this._newMapFocus = false;
					}
				}
				else if ((this._previousSelection == "MAP" || this._previousSelection == "MY_CARS") && this.CurrentScreen == UICameraController.ScreenType.GarageMain)
				{
					global::EB.Debug.Log("UICameraController Update: RETURN TO GARAGE FROM MAP", new object[0]);
					this.StopCameraMovement();
					if (MapManager.Instance.gameObject != null)
					{
						MapManager.Instance.ShowMap(false);
					}
					GameObject objectExactMatch2 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
					if (objectExactMatch2 != null)
					{
						objectExactMatch2.SetActive(true);
					}
					if (this._locator_garage != null)
					{
						this._locator_garage.SetActive(true);
					}
					this._mainCamera.camera.fov = this._targetFOV;
					this._mainCamera.transform.position = this._targetPosition;
					this._currentFocus.position = this._targetFocus;
					this._mainCamera.transform.LookAt(this._currentFocus);
					this._newMapFocus = false;
					this._progress = 1f;
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.CameraMode)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 2f;
					this._deltaPosition = Vector2.zero;
					this.SetupTargetsForCameraMode();
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, this._targetPosition, this._progress);
					this._currentFocus.transform.position = Vector3.Lerp(this._currentFocus.transform.position, this._targetFocus, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus.position + new Vector3(0f, (this._mainCamera.transform.localPosition.y >= 1.5f) ? 0f : (Mathf.Clamp01(Mathf.Pow(1f - this._mainCamera.transform.localPosition.y / 1.5f, 2f)) * 0.5f)));
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: CAMERA MODE SELECTION", new object[0]);
					}
				}
				else if (this.CurrentScreen == UICameraController.ScreenType.Map)
				{
					this._progress += global::UnityEngine.Time.deltaTime * 0.75f;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress);
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
					if (this._progress > 1f)
					{
						this.ProgressComplete();
						global::EB.Debug.Log("UICameraController Update: MAP SELECTION", new object[0]);
					}
				}
				else
				{
					this._progress += global::UnityEngine.Time.deltaTime;
					this._currentFocus.position = Vector3.Lerp(this._currentFocus.position, this._targetFocus, this._progress);
					this._currentFocus.transform.rotation = Quaternion.Euler(Vector3.zero);
					this._mainCamera.camera.fov = Mathf.Lerp(this._mainCamera.camera.fov, this._targetFOV, this._progress);
					this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, this._targetPosition, this._progress);
					this._mainCamera.transform.LookAt(this._currentFocus);
					if (this._progress >= 1f)
					{
						if (this.CurrentScreen != UICameraController.ScreenType.GarageMain)
						{
							this.ProgressComplete();
						}
						else
						{
							this._progress = 1f;
						}
						global::EB.Debug.Log("UICameraController Update: OTHER SELECTION", new object[0]);
					}
				}
			}
			else
			{
				if (!this._positionSet)
				{
					this.SetDefaultPositions();
				}
				this.ProcessInput();
			}
		}
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x0001471C File Offset: 0x0001291C
	public void MoveCameraToVisualUpgradeLocator(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL)
		{
			return;
		}
		this._targetPosition = this._visualUpgradeLocatorList[visualUpgradeCategory].transform.position;
		this._mainCamera.transform.LookAt(this._currentFocus);
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY)
		{
			this._targetFOV = 30f;
		}
		else
		{
			this._targetFOV = 40f;
		}
		this.ResetProgress();
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00014794 File Offset: 0x00012994
	private void SetDefaultPositions()
	{
		global::UnityEngine.Debug.LogWarning("Setting default position");
		this._currentFocus.transform.eulerAngles = Vector3.zero;
		this._mainCamera.transform.parent = this._currentFocus;
		this._defaultCamPosition = this._mainCamera.transform.localPosition;
		this._positionSet = true;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x000147F4 File Offset: 0x000129F4
	private void ProcessInput()
	{
		if (!this._inputEnabled || Camera.main == null)
		{
			return;
		}
		bool flag = false;
		Vector3 vector = Vector3.zero;
		if (Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began)
		{
			vector = Input.GetTouch(0).position;
			flag = true;
		}
		else if (Input.GetMouseButtonDown(0))
		{
			vector = Input.mousePosition;
			flag = true;
		}
		else if (FastGamepad.ActivateButtonPressed())
		{
			vector = ControllerCursor.CursorPosition;
			flag = true;
		}
		if (flag)
		{
			if (this.CurrentScreen != UICameraController.ScreenType.Map)
			{
				Ray ray = Camera.main.ScreenPointToRay(vector);
				this.MakeSelection(ray);
			}
			else if (vector.y > Util.ScreenSize.y * 0.3f)
			{
				if (vector.x < this._mapPrevButtonPositionX || vector.x > this._mapNextButtonPositionX || (vector.y > Util.ScreenSize.y * 0.36f && this._isRaceSelectorUp))
				{
					Ray ray2 = Camera.main.ScreenPointToRay(vector);
					this.MakeSelection(ray2);
				}
				else if (!this._isRaceSelectorUp)
				{
					Ray ray3 = Camera.main.ScreenPointToRay(vector);
					this.MakeSelection(ray3);
				}
			}
		}
		if (this._positionSet)
		{
			if (Input.touchCount > 0)
			{
				if (Input.GetTouch(0).phase == TouchPhase.Began)
				{
					this._touchDownPosition = Input.GetTouch(0).position;
					this._lastPosition = Input.GetTouch(0).position;
				}
				if (!this._zoomingIn && !this._zoomingOut && !this._newMapFocus)
				{
					this._deltaPosition = Input.GetTouch(0).deltaPosition / (float)Screen.height;
					if (Input.GetTouch(0).deltaTime > 0f)
					{
						this._deltaPosition *= global::UnityEngine.Time.deltaTime / Input.GetTouch(0).deltaTime;
					}
					this._currentPosition = Input.GetTouch(0).position;
					this._lastPosition = Input.GetTouch(0).position;
				}
			}
			else if (FastGamepad.ActivateButtonDown())
			{
				if (FastGamepad.ActivateButtonPressed())
				{
					this._touchDownPosition = vector;
					this._lastPosition = vector;
				}
				if (!this._zoomingIn && !this._zoomingOut && !this._newMapFocus)
				{
					this._deltaPosition = (ControllerCursor.CursorPosition - this._lastPosition) / (float)Screen.height;
					global::UnityEngine.Debug.Log("Delta " + this._deltaPosition);
					this._currentPosition = ControllerCursor.CursorPosition;
					this._lastPosition = ControllerCursor.CursorPosition;
				}
			}
			else
			{
				this._lastPosition = Vector3.zero;
				this._deltaPosition = Vector3.zero;
				this._currentPosition = Vector3.zero;
			}
			switch (this.CurrentScreen)
			{
			case UICameraController.ScreenType.GarageMain:
			case UICameraController.ScreenType.MyCars:
			case UICameraController.ScreenType.Customize:
			case UICameraController.ScreenType.Performance:
			case UICameraController.ScreenType.MyCrew:
				if (this._lastPosition != Vector2.zero && this._touchDownPosition != Vector2.zero)
				{
					this._heightToAdd = Mathf.Lerp(this._heightToAdd, this._currentDegreesOfFreedom * Mathf.Clamp(-(this._lastPosition.y - this._touchDownPosition.y) / (float)Screen.height * 0.5f, -0.25f, 1f), global::UnityEngine.Time.deltaTime);
					this._sideAmountToMove = Mathf.Lerp(this._sideAmountToMove, this._currentDegreesOfFreedom * Mathf.Clamp(-(this._lastPosition.x - this._touchDownPosition.x) / (float)Screen.width * 0.5f, -1f, 1f), global::UnityEngine.Time.deltaTime);
				}
				else
				{
					this._heightToAdd = Mathf.Lerp(this._heightToAdd, 0f, global::UnityEngine.Time.deltaTime);
					this._sideAmountToMove = Mathf.Lerp(this._sideAmountToMove, 0f, global::UnityEngine.Time.deltaTime);
				}
				this._mainCamera.transform.localPosition = this._defaultCamPosition + this._mainCamera.transform.right * this._sideAmountToMove;
				this._mainCamera.transform.localPosition += new Vector3(0f, this._heightToAdd, 0f);
				this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, 0.1f, 10f), this._mainCamera.transform.position.z);
				this._mainCamera.transform.LookAt(this._currentFocus);
				break;
			case UICameraController.ScreenType.Map:
				if (!this._zoomingIn && !this._zoomingOut)
				{
					if (this._lastPosition.y > Util.ScreenSize.y * 0.43f && this._mainCamera.transform.position.y < this.MAP_MAX_CAMERA_HEIGHT && this._deltaPosition != Vector2.zero)
					{
						this._translationAmount = new Vector3(-1000f * this._deltaPosition.x, 0f, -1000f * this._deltaPosition.y);
					}
					this._translationAmount = Vector3.Lerp(this._translationAmount, Vector3.zero, global::UnityEngine.Time.deltaTime * this.Damping);
					Vector3 vector2 = this._currentFocus.position + this._translationAmount;
					Bounds mapBounds = MapManager.Instance.GetMapBounds();
					if (vector2.x < mapBounds.min.x)
					{
						this._translationAmount.x = Mathf.Max(0f, this._translationAmount.x);
					}
					else if (vector2.x > mapBounds.max.x)
					{
						this._translationAmount.x = Mathf.Min(0f, this._translationAmount.x);
					}
					if (vector2.z < mapBounds.min.z)
					{
						this._translationAmount.z = Mathf.Max(0f, this._translationAmount.z);
					}
					else if (vector2.z > mapBounds.max.z)
					{
						this._translationAmount.z = Mathf.Min(0f, this._translationAmount.z);
					}
					this._targetFocus += this._translationAmount;
					this._currentFocus.position += this._translationAmount;
					if (this._positionSet && !this._zoomingIn && !this._zoomingOut)
					{
						this._mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._currentFocus.position.x, 400f, this._currentFocus.position.z - 750f), global::UnityEngine.Time.deltaTime * 8f);
						this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, this.MAP_MIN_CAMERA_HEIGHT, this.MAP_MAX_CAMERA_HEIGHT), this._mainCamera.transform.position.z);
						this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
						this._mainCamera.transform.eulerAngles = new Vector3(45f, 0f, 0f);
					}
				}
				break;
			case UICameraController.ScreenType.CameraMode:
			{
				if (this._deltaPosition.x != 0f)
				{
					this._rotationAmount = this._deltaPosition.x * 50f;
				}
				else
				{
					this._rotationAmount = Mathf.Lerp(this._rotationAmount, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
				}
				if (this._deltaPosition.y != 0f)
				{
					this._cameraHeightToAdd = -this._deltaPosition.y * 5f;
				}
				else
				{
					this._cameraHeightToAdd = Mathf.Lerp(this._cameraHeightToAdd, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
				}
				if (this.UpdateFOV())
				{
					this._rotationAmount = 0f;
					this._cameraHeightToAdd = 0f;
				}
				this._mainCamera.transform.position += new Vector3(0f, this._cameraHeightToAdd, 0f);
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, -this.CAMERA_MODE_PULLED_OUT_DISTANCE - this.CAMERA_MODE_AMOUNT_TO_PULL_IN * (1f - (this._mainCamera.camera.fov - this._camera_min_used_fov) / (this._camera_max_used_fov - this._camera_min_used_fov)));
				this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, this.CAMERA_MODE_MIN_HEIGHT, this.CAMERA_MODE_MAX_HEIGHT), this._mainCamera.transform.position.z);
				this._currentFocus.Rotate(new Vector3(0f, this._rotationAmount, 0f));
				if (this._locator_player == null)
				{
					this._locator_player = GameObject.Find("LOCATOR_PLAYER");
				}
				float num = 0f;
				if (this._locator_player != null)
				{
					float num2 = this._locator_player.transform.eulerAngles.y + 360f - this._currentFocus.transform.eulerAngles.y;
					num2 %= 360f;
					if (num2 < 90f)
					{
						float num3;
						if (num2 < 90f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = num2 / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						else
						{
							num3 = (90f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 180f)
					{
						float num3;
						if (num2 < 90f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 90f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						else
						{
							num3 = (180f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 270f)
					{
						float num3;
						if (num2 < 270f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 180f) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						else
						{
							num3 = (270f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
					else if (num2 < 360f)
					{
						float num3;
						if (num2 < 270f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
						{
							num3 = (num2 - 270f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
						}
						else
						{
							num3 = (360f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
						}
						num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
						num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
					}
				}
				this._currentFocus.transform.position = this._locator_player.transform.position + Vector3.Scale(new Vector3(num, num, num), this._locator_player.transform.forward);
				this._currentFocus.transform.position = new Vector3(this._currentFocus.transform.position.x, 0.5f, this._currentFocus.transform.position.z);
				this._mainCamera.transform.LookAt(this._currentFocus.position + new Vector3(0f, (this._mainCamera.transform.localPosition.y >= 1.5f) ? 0f : (Mathf.Clamp01(Mathf.Pow(1f - this._mainCamera.transform.localPosition.y / 1.5f, 2f)) * 0.5f)));
				this._mainCamera.transform.position = new Vector3(this._mainCamera.transform.position.x, Mathf.Clamp(this._mainCamera.transform.position.y, 0.1f, 10f), this._mainCamera.transform.position.z);
				break;
			}
			}
		}
		else
		{
			this._heightToAdd = 0f;
			this._sideAmountToMove = 0f;
		}
	}

	// Token: 0x060000DA RID: 218 RVA: 0x00015714 File Offset: 0x00013914
	private void MakeSelection(Ray ray)
	{
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 10000f))
		{
			if (raycastHit.collider.gameObject.tag == MapElement.GetTag())
			{
				this.UpdateMapUI(raycastHit.collider.transform.parent.GetComponent<MapElement>(), true);
			}
			else
			{
				foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
				{
					if (raycastHit.collider.gameObject.name == screenInfo.TriggerName)
					{
						this.SelectionMade(screenInfo.TriggerName);
					}
				}
			}
		}
	}

	// Token: 0x060000DB RID: 219 RVA: 0x000157C4 File Offset: 0x000139C4
	public void RaceHit()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
		if (objectExactMatch != null)
		{
			objectExactMatch.SetActive(true);
		}
		else
		{
			global::EB.Debug.LogWarning("Cannot find player locator!", new object[0]);
		}
		this._raceHit = true;
		this._locatorStart.transform.position = new Vector3(this._targetFocus.x, 0f, this._targetFocus.z);
		this._locatorStart.transform.eulerAngles = this._trackRotation;
		this.ResetProgress();
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00015864 File Offset: 0x00013A64
	private bool PinkSlipDone()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.BOSS_PINK_SLIP && (global::EB.Time.Now >= Profile.Instance.GetBossPinkSlipExpiryTime(MapManager.GetClass(Profile.Instance.CurrentMapId)) || Profile.Instance.IsRaceWon(RaceDB.GetRaceIds(RaceDB.GetClass(Profile.Instance.CurrentMapId), RaceDB.RACE_MODE.BOSS_PINK_SLIP)[0]));
	}

	// Token: 0x060000DD RID: 221 RVA: 0x00002B69 File Offset: 0x00000D69
	private bool DailyRaceDone()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.DAILY && DailyRaceManager.Instance.TodaysRacesComplete();
	}

	// Token: 0x060000DE RID: 222 RVA: 0x000158D4 File Offset: 0x00013AD4
	private bool LadderDone(MapElement selectedME)
	{
		if (RaceDB.GetRaceMode(selectedME._mapId) == RaceDB.RACE_MODE.LADDER)
		{
			MapManager.Instance.SelectedMapId = selectedME._mapId;
			MapDBObject.MapInfo selectedMapInfo = MapManager.Instance.SelectedMapInfo;
			if (selectedMapInfo != null && selectedMapInfo.raceIDList.Count > 0)
			{
				string text = selectedMapInfo.raceIDList[selectedMapInfo.raceIDList.Count - 1];
				if (Profile.Instance.IsRaceWon(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060000DF RID: 223 RVA: 0x00015950 File Offset: 0x00013B50
	private bool TestTrackOff(MapElement selectedMap)
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.TEST_TRACK && !selectedMap.Visible && (TournamentManager.Instance.Latest == null || (!TournamentManager.Instance.Latest.isTestTrackEvent || (TournamentManager.Instance.Latest.isTestTrackEvent && !TournamentManager.Instance.Latest.IsActive())));
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00002B8D File Offset: 0x00000D8D
	private bool OnlineRaceOff()
	{
		return RaceDB.GetRaceMode(Profile.Instance.CurrentMapId) == RaceDB.RACE_MODE.ONLINE && (RaceWarsManager.Instance != null && RaceWarsManager.Instance.RaceWarsOn);
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00002BC8 File Offset: 0x00000DC8
	public void RefreshMap()
	{
		this.UpdateMapUI(MapManager.Instance.FindChild(Profile.Instance.CurrentMapId), true);
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x000159D0 File Offset: 0x00013BD0
	private void UpdateMapUI(MapElement selectedMap, bool updateCamera)
	{
		if (selectedMap == null || this.CurrentScreen != UICameraController.ScreenType.Map)
		{
			return;
		}
		if (MapManager.Instance == null)
		{
			global::EB.Debug.LogWarning("MapManager is null!", new object[0]);
			return;
		}
		if (!ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			global::EB.Debug.LogWarning("MapUI is closed!", new object[0]);
			return;
		}
		if (Hub.Instance.State != HubState.Connected)
		{
			return;
		}
		if (this.PinkSlipDone() || this.DailyRaceDone() || this.LadderDone(selectedMap) || this.TestTrackOff(selectedMap) || this.OnlineRaceOff())
		{
			RaceDB.RACE_MODE race_MODE = RaceDB.RACE_MODE.STORY;
			int num = (int)(Profile.Instance.Recipe.CarClass + 1);
			if (num == 6)
			{
				race_MODE = RaceDB.RACE_MODE.CHALLENGE;
			}
			Profile.Instance.CurrentMapId = MapManager.GetMapId(MapManager.GetClass(Profile.Instance.CurrentMapId), race_MODE, RaceDB.RACE_TYPE.DRAG);
			MapManager.Instance.SelectedMapId = Profile.Instance.CurrentMapId;
			if (Profile.Instance.CurrentMapId != null)
			{
				global::EB.Debug.Log("MAP ID RIGHT NOW IS " + Profile.Instance.CurrentMapId, new object[0]);
			}
			selectedMap = MapManager.Instance.FindChild(Profile.Instance.CurrentMapId);
			if (selectedMap == null)
			{
				global::EB.Debug.Log("CANNOT FIND THE MAP ID! THIS IS A PROBLEM!", new object[0]);
			}
		}
		else if (selectedMap != null)
		{
			MapManager.Instance.SelectedMapId = selectedMap._mapId;
			Profile.Instance.CurrentMapId = selectedMap._mapId;
		}
		if (selectedMap != null)
		{
			foreach (MapElement mapElement in MapManager.Instance.gameObject.GetComponentsInChildren<MapElement>())
			{
				if (mapElement._mapId != selectedMap._mapId)
				{
					mapElement.GetComponentInChildren<MapIcon>().Select(false);
				}
				else
				{
					mapElement.GetComponentInChildren<MapIcon>().Select(true);
				}
			}
		}
		if (MapUI.Instance != null)
		{
			if (MapManager.Instance.SelectedMapInfo != null)
			{
				MapUI.Instance.UpdateInfoPanel(MapManager.Instance.SelectedMapInfo);
			}
			else
			{
				global::EB.Debug.LogError("SelectedMapInfo is null!", new object[0]);
			}
		}
		else
		{
			global::EB.Debug.LogError("MapUI.Instance is null!", new object[0]);
		}
		if (updateCamera)
		{
			this.SetMapFocus(selectedMap.transform);
		}
	}

	// Token: 0x060000E3 RID: 227 RVA: 0x00002BE5 File Offset: 0x00000DE5
	private void StopCameraMovement()
	{
		base.StopCoroutine("Zoom");
		base.StopCoroutine("Pan");
		this._deltaPosition = Vector2.zero;
		this._translationAmount = Vector3.zero;
	}

	// Token: 0x060000E4 RID: 228 RVA: 0x00015C44 File Offset: 0x00013E44
	private IEnumerator DoZoom(MapManager.Class _class)
	{
		this.StopCameraMovement();
		GameObject.Find("TopBarUI").GetComponent<TopBarUI>().ToggleEnableBackButton(false);
		this._zoomProgress = 0f;
		if (this._zoomingOut)
		{
			AnimatePosition.Do(this._currentFocus.gameObject, EZAnimation.ANIM_MODE.To, new Vector3(100f, 0f, 280f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			AnimateRotation.Do(this._mainCamera, EZAnimation.ANIM_MODE.To, new Vector3(90f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			while (this._zoomProgress < 1f)
			{
				this._zoomProgress += global::UnityEngine.Time.deltaTime;
				this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, new Vector3(0f, this.MAP_MAX_CAMERA_HEIGHT - this._currentFocus.position.y, 0f), Mathf.Pow(this._zoomProgress, 2f));
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
				if (this._zoomProgress > 0.5f)
				{
					MapManager.Instance.LerpRegionColors(true, (this._zoomProgress - 0.5f) / 0.5f);
				}
				yield return new WaitForEndOfFrame();
			}
		}
		else if (this._zoomingIn)
		{
			MapElement _selectedMapElement = null;
			if (_class != MapManager.Class.SIX)
			{
				MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetClassPrefix(_class) + "_story_01");
				if (mapInfo != null)
				{
					_selectedMapElement = mapInfo.mapElement.GetComponent<MapElement>();
				}
			}
			else
			{
				MapDBObject.MapInfo mapInfo2 = MapManager.Instance.MapDB.GetMapInfo(MapManager.GetClassPrefix(_class) + "_drag_challenge_01");
				if (mapInfo2 != null)
				{
					_selectedMapElement = mapInfo2.mapElement.GetComponent<MapElement>();
				}
			}
			if (_selectedMapElement == null)
			{
				global::UnityEngine.Debug.LogError("We may have bad data, unable to find a map element to zoom in on!");
				this._zoomProgress = 1f;
				this.ProgressComplete();
				yield break;
			}
			bool _updatedInfoPanel = false;
			AnimatePosition.Do(this._currentFocus.gameObject, EZAnimation.ANIM_MODE.To, _selectedMapElement.transform.position, new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			AnimateRotation.Do(this._mainCamera, EZAnimation.ANIM_MODE.To, new Vector3(45f, 0f, 0f), new EZAnimation.Interpolator(EZAnimation.sinusInOut), 0.5f, 0f, null, null);
			while (this._zoomProgress < 1f)
			{
				this._zoomProgress += global::UnityEngine.Time.deltaTime;
				this._mainCamera.transform.localPosition = Vector3.Lerp(this._mainCamera.transform.localPosition, new Vector3(0f, this.MAP_MIN_CAMERA_HEIGHT - this._currentFocus.position.y, -750f), this._zoomProgress);
				this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
				MapManager.Instance.LerpRegionColors(false, this._zoomProgress);
				if (this._zoomProgress > 0.5f && !_updatedInfoPanel)
				{
					_updatedInfoPanel = true;
				}
				yield return new WaitForEndOfFrame();
			}
			this.UpdateMapUI(_selectedMapElement, false);
			this._mainCamera.transform.localPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, this._mainCamera.transform.localPosition.z);
			this._zoomingIn = false;
			this._zoomingOut = false;
		}
		this._zoomProgress = 1f;
		this.ProgressComplete();
		yield break;
	}

	// Token: 0x060000E5 RID: 229 RVA: 0x00002A75 File Offset: 0x00000C75
	private void UpdateMapZoom()
	{
	}

	// Token: 0x060000E6 RID: 230 RVA: 0x00015C70 File Offset: 0x00013E70
	public void SetMapFocus(Transform newFocus)
	{
		if (this.CurrentScreen == UICameraController.ScreenType.Map)
		{
			this.StopCameraMovement();
			this._targetPosition = new Vector3(newFocus.position.x, 400f, newFocus.position.z - 750f);
			this._targetFocus = newFocus.position;
			this._trackRotation = newFocus.transform.eulerAngles;
			this._audioEmitter.Play(this._cameraMapTransit);
		}
		this._progress = 0f;
		this._newMapFocus = true;
	}

	// Token: 0x060000E7 RID: 231 RVA: 0x00015D04 File Offset: 0x00013F04
	private void ResetProgress()
	{
		this._progress = 0f;
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null)
		{
			gameObject.GetComponent<TopBarUI>().ToggleEnableBackButton(false);
		}
	}

	// Token: 0x060000E8 RID: 232 RVA: 0x00015D40 File Offset: 0x00013F40
	private void ProgressComplete()
	{
		this._progress = 1f;
		GameObject gameObject = GameObject.Find("TopBarUI");
		if (gameObject != null && TutorialManager.Instance.IsTutorialCompleted())
		{
			gameObject.GetComponent<TopBarUI>().ToggleEnableBackButton(true);
		}
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x00002C13 File Offset: 0x00000E13
	public void ZoomIn(MapManager.Class _class)
	{
		this._zoomingIn = true;
		this._zoomingOut = false;
		this._zoomTime = 0f;
		base.StartCoroutine(this.DoZoom(_class));
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00002C3C File Offset: 0x00000E3C
	public void ZoomOut()
	{
		this._zoomingIn = false;
		this._zoomingOut = true;
		this._zoomTime = 0f;
		base.StartCoroutine(this.DoZoom(MapManager.Class.ONE));
	}

	// Token: 0x060000EB RID: 235 RVA: 0x00015D8C File Offset: 0x00013F8C
	private bool UpdateFOV()
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
		{
			if (Input.touchCount == 2)
			{
				if (Input.GetTouch(1).phase == TouchPhase.Began)
				{
					this._startTouchDistance = Vector3.Magnitude(Input.GetTouch(0).position - Input.GetTouch(1).position);
					this._startingFOV = this._mainCamera.camera.fov;
				}
				this._currentTouchApartDistance = Vector3.Magnitude(Input.GetTouch(0).position - Input.GetTouch(1).position);
				this._fovChange = (this._camera_max_used_fov - this._camera_min_used_fov) * (this._currentTouchApartDistance - this._startTouchDistance) / (float)Screen.height;
			}
			else
			{
				this._fovChange = 0f;
				this._currentTouchApartDistance = 0f;
				this._lastTouchApartDistance = 0f;
				this._deltaTouchApartDistance = 0f;
				this._startingFOV = this._mainCamera.camera.fov;
			}
			this._targetFOV = Mathf.Clamp(this._startingFOV + this._fovChange, this._camera_min_used_fov, this._camera_max_used_fov);
			this._mainCamera.camera.fov = this._targetFOV;
			return this._fovChange != 0f;
		}
		return false;
	}

	// Token: 0x060000EC RID: 236 RVA: 0x00015F08 File Offset: 0x00014108
	public void SetNewCameraPosition(Vector3 newPosition)
	{
		this._targetPosition = new Vector3(newPosition.x, this._mainCamera.transform.position.y, newPosition.z);
		this._isReadyForNewTrackPiece = false;
		this._movingToNewTrackPiece = true;
		this.ResetProgress();
	}

	// Token: 0x060000ED RID: 237 RVA: 0x00015F5C File Offset: 0x0001415C
	public void SelectionMade(string objectName)
	{
		if (this._currentSelection == objectName)
		{
			return;
		}
		if (this._currentSelection == "VISUAL" || this._currentSelection == "MY_CARS" || this._currentSelection == "CAMERA" || this._currentSelection == "MY_CREW")
		{
			return;
		}
		if (objectName != "HOME")
		{
			this._selectionLevel++;
		}
		this._previousSelection = this._currentSelection;
		this._currentSelection = objectName;
		this._positionSet = false;
		foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
		{
			if (screenInfo.TriggerName == objectName)
			{
				if (objectName == "MY_CARS")
				{
					GameObject gameObject = GameObject.Find(screenInfo.TriggerName + "_LOCATOR");
					if (!(gameObject != null))
					{
						global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_LOCATOR", new object[0]);
						return;
					}
					this._targetPosition = gameObject.transform.position;
					Transform transform = GameObject.Find(screenInfo.TriggerName + "_FOCUS").transform;
					if (!(transform != null))
					{
						global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_FOCUS", new object[0]);
						return;
					}
					this._targetFocus = transform.position;
				}
				this._currentDegreesOfFreedom = screenInfo.DegreesOfFreedom;
				if (screenInfo.TargetFOV == 0f)
				{
					this._targetFOV = 40f;
				}
				else
				{
					this._targetFOV = screenInfo.TargetFOV;
				}
				this._mainCamera.transform.parent = null;
			}
		}
		this.ResetProgress();
		if (objectName == "HOME")
		{
			this.ProgressComplete();
			this.CurrentScreen = UICameraController.ScreenType.GarageMain;
		}
		else if (objectName == "MY_CARS")
		{
			this.ProgressComplete();
			this.CurrentScreen = UICameraController.ScreenType.MyCars;
		}
		else if (objectName == "MAP")
		{
			this.CurrentScreen = UICameraController.ScreenType.Map;
			this._zoomingOut = false;
			this._zoomingIn = false;
		}
		else if (objectName == "MY_CREW")
		{
			ScreenManager.Instance.OpenScreen("MyCrewUI", false);
			this.CurrentScreen = UICameraController.ScreenType.MyCrew;
		}
		else if (objectName == "CUSTOMIZE")
		{
			if (this._previousSelection == "HOME")
			{
				ScreenManager.Instance.OpenScreen("CustomizeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Customize;
		}
		else if (objectName == "PERFORMANCE")
		{
			this.ProgressComplete();
			if (this._previousSelection == "CUSTOMIZE")
			{
				ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Performance;
		}
		else if (objectName == "VISUAL")
		{
			if (this._previousSelection == "CUSTOMIZE")
			{
				ScreenManager.Instance.OpenScreen("VisualUpgradeUI", false);
			}
			this.CurrentScreen = UICameraController.ScreenType.Visual;
		}
		else if (objectName == "CAMERA")
		{
			this.CurrentScreen = UICameraController.ScreenType.CameraMode;
			this._collider = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Collider");
			float z = this._collider.transform.localScale.z;
			this._camera_min_used_fov = this.CAMERA_MIN_FOV - (5.3f - z) * 10f;
			this._camera_max_used_fov = this.CAMERA_MAX_FOV - (5.3f - z) * 12.5f;
			global::EB.Debug.Log(string.Concat(new object[] { "MIN FOV: ", this._camera_min_used_fov, " ... MAX FOV: ", this._camera_max_used_fov }), new object[0]);
		}
	}

	// Token: 0x060000EE RID: 238 RVA: 0x00016378 File Offset: 0x00014578
	private void SetupTargetsForCameraMode()
	{
		this._mainCamera.transform.parent = this._currentFocus;
		if (this._deltaPosition.x != 0f)
		{
			this._rotationAmount = this._deltaPosition.x * 50f;
		}
		else
		{
			this._rotationAmount = Mathf.Lerp(this._rotationAmount, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
		}
		if (this._deltaPosition.y != 0f)
		{
			this._cameraHeightToAdd = -this._deltaPosition.y * 5f;
		}
		else
		{
			this._cameraHeightToAdd = Mathf.Lerp(this._cameraHeightToAdd, 0f, global::UnityEngine.Time.deltaTime * this.Damping * 3f);
		}
		this._rotationAmount = 0f;
		this._cameraHeightToAdd = 0f;
		this._rotationAmount = 0f;
		this._cameraHeightToAdd = 0f;
		this._targetPosition = new Vector3(0f, this._mainCamera.transform.localPosition.y, -this.CAMERA_MODE_PULLED_OUT_DISTANCE - this.CAMERA_MODE_AMOUNT_TO_PULL_IN * (1f - (this._mainCamera.camera.fov - this._camera_min_used_fov) / (this._camera_max_used_fov - this._camera_min_used_fov)));
		this._targetPosition += new Vector3(0f, this._cameraHeightToAdd, 0f);
		this._targetPosition = new Vector3(this._targetPosition.x, Mathf.Clamp(this._targetPosition.y, this.CAMERA_MODE_MIN_HEIGHT, this.CAMERA_MODE_MAX_HEIGHT), this._targetPosition.z);
		this._currentFocus.Rotate(new Vector3(0f, this._rotationAmount, 0f));
		if (this._locator_player == null)
		{
			this._locator_player = GameObject.Find("LOCATOR_PLAYER");
		}
		float num = 0f;
		if (this._locator_player != null)
		{
			float num2 = this._locator_player.transform.eulerAngles.y + 360f - this._currentFocus.transform.eulerAngles.y;
			num2 %= 360f;
			if (num2 < 90f)
			{
				float num3;
				if (num2 < 90f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = num2 / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				else
				{
					num3 = (90f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 180f)
			{
				float num3;
				if (num2 < 90f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 90f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				else
				{
					num3 = (180f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 270f)
			{
				float num3;
				if (num2 < 270f - this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 180f) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				else
				{
					num3 = (270f - num2) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
			else if (num2 < 360f)
			{
				float num3;
				if (num2 < 270f + this.CAMERA_ANGLE_FOR_MAX_BIAS)
				{
					num3 = (num2 - 270f) / this.CAMERA_ANGLE_FOR_MAX_BIAS;
				}
				else
				{
					num3 = (360f - num2) / (90f - this.CAMERA_ANGLE_FOR_MAX_BIAS);
				}
				num3 = (Mathf.Sin(4.712389f + 3.14159274f * num3) + 1f) / 2f;
				num = -this.CAMERA_ROTATE_BIAS_AMOUNT * num3;
			}
		}
		this._targetFocus = this._locator_player.transform.position + Vector3.Scale(new Vector3(num, num, num), this._locator_player.transform.forward);
		this._targetFocus = new Vector3(this._targetFocus.x, 0.5f, this._targetFocus.z);
		this._targetPosition = new Vector3(this._targetPosition.x, Mathf.Clamp(this._targetPosition.y, 0.1f, 10f), this._targetPosition.z);
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00002C65 File Offset: 0x00000E65
	private void NextSelected()
	{
		this.SelectionMade("MAP");
	}

	// Token: 0x060000F0 RID: 240 RVA: 0x00002C72 File Offset: 0x00000E72
	private void BackSelectedParam(object opts)
	{
		this._backSelectedOptions = opts;
		this.BackSelected();
	}

	// Token: 0x060000F1 RID: 241 RVA: 0x00016844 File Offset: 0x00014A44
	private void BackSelected()
	{
		if (this._progress < 1f)
		{
			return;
		}
		this._selectionLevel--;
		Hashtable hashtable = null;
		if (this._backSelectedOptions != null)
		{
			hashtable = this._backSelectedOptions as Hashtable;
		}
		if (this._selectionLevel == 0 && this.CurrentScreen != UICameraController.ScreenType.Map)
		{
			this._currentSelection = "HOME";
		}
		else if (this.CurrentScreen == UICameraController.ScreenType.MyCars && this._previousSelection == "MAP" && hashtable != null && hashtable.ContainsKey("CarSelected") && (bool)hashtable["CarSelected"])
		{
			this._selectionLevel = 0;
			this._previousSelection = "MY_CARS";
			this._currentSelection = "HOME";
		}
		else if (this.CurrentScreen == UICameraController.ScreenType.Map && this._previousSelection == "MY_CARS")
		{
			this._previousSelection = this._currentSelection;
			this._currentSelection = "HOME";
		}
		else
		{
			string currentSelection = this._currentSelection;
			this._currentSelection = this._previousSelection;
			this._previousSelection = currentSelection;
		}
		foreach (UICameraController.ScreenInfo screenInfo in this.Screens)
		{
			if (screenInfo.TriggerName == this._currentSelection)
			{
				GameObject gameObject = GameObject.Find(screenInfo.TriggerName + "_LOCATOR");
				if (!(gameObject != null))
				{
					global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_LOCATOR", new object[0]);
					return;
				}
				this._targetPosition = gameObject.transform.position;
				Transform transform = GameObject.Find(screenInfo.TriggerName + "_FOCUS").transform;
				if (!(transform != null))
				{
					global::EB.Debug.LogError("CANNOT FIND: " + screenInfo.TriggerName + "_FOCUS", new object[0]);
					return;
				}
				this._targetFocus = transform.position;
				this._currentDegreesOfFreedom = screenInfo.DegreesOfFreedom;
				if (screenInfo.TargetFOV == 0f)
				{
					this._targetFOV = 40f;
				}
				else
				{
					this._targetFOV = screenInfo.TargetFOV;
				}
				this._mainCamera.transform.parent = null;
			}
		}
		if (this._currentSelection == "HOME")
		{
			this.CurrentScreen = UICameraController.ScreenType.GarageMain;
			if (Camera.mainCamera != null)
			{
				Camera.mainCamera.SendMessage("EnableInput");
			}
		}
		else if (this._currentSelection == "MY_CARS")
		{
			this.CurrentScreen = UICameraController.ScreenType.MyCars;
		}
		else if (this._currentSelection == "MAP")
		{
			this.CurrentScreen = UICameraController.ScreenType.Map;
		}
		else if (this._currentSelection == "MY_CREW")
		{
			this.CurrentScreen = UICameraController.ScreenType.MyCrew;
		}
		else if (this._currentSelection == "CUSTOMIZE")
		{
			this.CurrentScreen = UICameraController.ScreenType.Customize;
		}
		else if (this._currentSelection == "PERFORMANCE")
		{
			this.CurrentScreen = UICameraController.ScreenType.Performance;
		}
		else if (this._currentSelection == "VISUAL")
		{
			this.CurrentScreen = UICameraController.ScreenType.Visual;
		}
		this._backSelectedOptions = null;
		this._positionSet = false;
		this.ResetProgress();
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x00002C81 File Offset: 0x00000E81
	public void ToggleEnableInput(bool enableTouch)
	{
		this._inputEnabled = enableTouch;
	}

	// Token: 0x0400006F RID: 111
	private static UICameraController _instance;

	// Token: 0x04000070 RID: 112
	public float Damping = 1f;

	// Token: 0x04000071 RID: 113
	public float MAP_MAX_CAMERA_HEIGHT = 615f;

	// Token: 0x04000072 RID: 114
	public float MAP_MIN_CAMERA_HEIGHT = 175f;

	// Token: 0x04000073 RID: 115
	public float MAP_CAMERA_ANGLE = 16f;

	// Token: 0x04000074 RID: 116
	public float CAMERA_MODE_MIN_HEIGHT = 0.5f;

	// Token: 0x04000075 RID: 117
	public float CAMERA_MODE_MAX_HEIGHT = 6f;

	// Token: 0x04000076 RID: 118
	public float CAMERA_MODE_PULLED_OUT_DISTANCE = 3.5f;

	// Token: 0x04000077 RID: 119
	public float CAMERA_MODE_AMOUNT_TO_PULL_IN = 3f;

	// Token: 0x04000078 RID: 120
	public float CAMERA_MAX_FOV = 70f;

	// Token: 0x04000079 RID: 121
	public float CAMERA_MIN_FOV = 45f;

	// Token: 0x0400007A RID: 122
	public float CAMERA_ROTATE_BIAS_AMOUNT = 3f;

	// Token: 0x0400007B RID: 123
	public float CAMERA_ANGLE_FOR_MAX_BIAS = 60f;

	// Token: 0x0400007C RID: 124
	private float _camera_max_used_fov;

	// Token: 0x0400007D RID: 125
	private float _camera_min_used_fov;

	// Token: 0x0400007E RID: 126
	private GameObject _collider;

	// Token: 0x0400007F RID: 127
	public UICameraController.ScreenInfo[] Screens;

	// Token: 0x04000080 RID: 128
	public AudioEvent _cameraMapTransit;

	// Token: 0x04000081 RID: 129
	private GameObject _mainCamera;

	// Token: 0x04000082 RID: 130
	private Transform _currentFocus;

	// Token: 0x04000083 RID: 131
	private Vector3 _homePosition = Vector3.zero;

	// Token: 0x04000084 RID: 132
	private Transform _homeFocus;

	// Token: 0x04000085 RID: 133
	private Vector3 _targetPosition = Vector3.zero;

	// Token: 0x04000086 RID: 134
	private Vector3 _targetFocus = Vector3.zero;

	// Token: 0x04000087 RID: 135
	private Vector3 _trackRotation = Vector3.zero;

	// Token: 0x04000088 RID: 136
	private Vector3 _defaultCamPosition = Vector3.zero;

	// Token: 0x04000089 RID: 137
	private bool _positionSet;

	// Token: 0x0400008A RID: 138
	private float _currentDegreesOfFreedom;

	// Token: 0x0400008B RID: 139
	private bool _initialized;

	// Token: 0x0400008C RID: 140
	private float _progress;

	// Token: 0x0400008D RID: 141
	private float _zoomProgress = 1f;

	// Token: 0x0400008E RID: 142
	public string _currentSelection = string.Empty;

	// Token: 0x0400008F RID: 143
	public string _previousSelection = string.Empty;

	// Token: 0x04000090 RID: 144
	public int _selectionLevel;

	// Token: 0x04000091 RID: 145
	private float _targetFOV = 40f;

	// Token: 0x04000092 RID: 146
	private bool _newMapFocus;

	// Token: 0x04000093 RID: 147
	private bool _raceHit;

	// Token: 0x04000094 RID: 148
	private Renderer[] _mapMaterials;

	// Token: 0x04000095 RID: 149
	private GameObject _locatorStart;

	// Token: 0x04000096 RID: 150
	private bool _isReadyForNewTrackPiece;

	// Token: 0x04000097 RID: 151
	private bool _movingToNewTrackPiece;

	// Token: 0x04000098 RID: 152
	private GameObject _locator_garage;

	// Token: 0x04000099 RID: 153
	private GameObject _locator_player;

	// Token: 0x0400009A RID: 154
	private Vector2 _touchDownPosition = Vector3.zero;

	// Token: 0x0400009B RID: 155
	private Vector2 _lastPosition = Vector3.zero;

	// Token: 0x0400009C RID: 156
	private Vector2 _currentPosition = Vector3.zero;

	// Token: 0x0400009D RID: 157
	private Vector2 _deltaPosition = Vector3.zero;

	// Token: 0x0400009E RID: 158
	private float _heightToAdd;

	// Token: 0x0400009F RID: 159
	private float _sideAmountToMove;

	// Token: 0x040000A0 RID: 160
	private float _rotationAmount;

	// Token: 0x040000A1 RID: 161
	private Vector3 _translationAmount = Vector3.zero;

	// Token: 0x040000A2 RID: 162
	private float _currentTouchApartDistance;

	// Token: 0x040000A3 RID: 163
	private float _lastTouchApartDistance;

	// Token: 0x040000A4 RID: 164
	private float _deltaTouchApartDistance;

	// Token: 0x040000A5 RID: 165
	private Vector3 _startingCameraPosition = Vector3.zero;

	// Token: 0x040000A6 RID: 166
	private float _cameraHeightToAdd;

	// Token: 0x040000A7 RID: 167
	private float _biasedFocus;

	// Token: 0x040000A8 RID: 168
	private Vector3 _cameraModeFocus = Vector3.zero;

	// Token: 0x040000A9 RID: 169
	private bool _inputEnabled = true;

	// Token: 0x040000AA RID: 170
	private bool _raceLoading;

	// Token: 0x040000AB RID: 171
	private object _backSelectedOptions;

	// Token: 0x040000AC RID: 172
	private AudioEmitter _audioEmitter;

	// Token: 0x040000AD RID: 173
	internal float _mapNextButtonPositionX;

	// Token: 0x040000AE RID: 174
	internal float _mapPrevButtonPositionX;

	// Token: 0x040000AF RID: 175
	internal bool _isRaceSelectorUp;

	// Token: 0x040000B0 RID: 176
	private Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, GameObject> _visualUpgradeLocatorList = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, GameObject>();

	// Token: 0x040000B1 RID: 177
	public GameObject _mapBG;

	// Token: 0x040000B2 RID: 178
	public UICameraController.ScreenType CurrentScreen;

	// Token: 0x040000B3 RID: 179
	private float _zoomAmount;

	// Token: 0x040000B4 RID: 180
	private bool _zoomingOut;

	// Token: 0x040000B5 RID: 181
	private bool _zoomingIn;

	// Token: 0x040000B6 RID: 182
	private float _zoomTime;

	// Token: 0x040000B7 RID: 183
	private float _fovChange;

	// Token: 0x040000B8 RID: 184
	private float _startTouchDistance;

	// Token: 0x040000B9 RID: 185
	private float _maxFOVChange;

	// Token: 0x040000BA RID: 186
	private float _startingFOV = 40f;

	// Token: 0x0200001D RID: 29
	[global::System.Serializable]
	public class ScreenInfo
	{
		// Token: 0x040000BB RID: 187
		public string Title = string.Empty;

		// Token: 0x040000BC RID: 188
		public string TriggerName = string.Empty;

		// Token: 0x040000BD RID: 189
		public float DegreesOfFreedom;

		// Token: 0x040000BE RID: 190
		public float TargetFOV;
	}

	// Token: 0x0200001E RID: 30
	public enum ScreenType
	{
		// Token: 0x040000C0 RID: 192
		GarageMain,
		// Token: 0x040000C1 RID: 193
		MyCars,
		// Token: 0x040000C2 RID: 194
		Customize,
		// Token: 0x040000C3 RID: 195
		Visual,
		// Token: 0x040000C4 RID: 196
		Performance,
		// Token: 0x040000C5 RID: 197
		MyCrew,
		// Token: 0x040000C6 RID: 198
		Map,
		// Token: 0x040000C7 RID: 199
		CameraMode
	}
}
