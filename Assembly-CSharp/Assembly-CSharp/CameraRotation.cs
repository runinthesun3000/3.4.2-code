using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000035 RID: 53
public class CameraRotation : MonoBehaviour
{
	// Token: 0x1700003D RID: 61
	// (get) Token: 0x06000175 RID: 373 RVA: 0x00003299 File Offset: 0x00001499
	// (set) Token: 0x06000176 RID: 374 RVA: 0x000032A1 File Offset: 0x000014A1
	public UICameraController UI
	{
		get
		{
			return this._uiCameraController;
		}
		set
		{
			this._uiCameraController = value;
		}
	}

	// Token: 0x06000177 RID: 375 RVA: 0x000188F0 File Offset: 0x00016AF0
	private IEnumerator Start()
	{
		while (this._uiCameraController == null)
		{
			this._uiCameraController = UICameraController.Instance;
			yield return new WaitForSeconds(0.5f);
		}
		yield break;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x0001890C File Offset: 0x00016B0C
	private void Update()
	{
		if (!this._inputEnabled)
		{
			return;
		}
		if (Input.touchCount > 0 && Input.GetTouch(0).position.y > this._touchYCutoff)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Moved && touch.deltaPosition.x != 0f && touch.deltaTime > 0f)
			{
				this._rotateByAmount = new Vector3(0f, -touch.deltaPosition.x * (global::UnityEngine.Time.deltaTime / touch.deltaTime) * 360f / (float)Screen.width);
			}
		}
		this._rotateByAmount += new Vector3(0f, FastGamepad.Instance.GetCarRotation() * -3f, 0f);
		if (this._uiCameraController != null)
		{
			if (this._uiCameraController.CurrentScreen == UICameraController.ScreenType.Visual && this._animatingForVisualUpgradeSelection)
			{
				this._animationProgress += global::UnityEngine.Time.deltaTime * 5f;
				float num = Mathf.Lerp(this._origRotation, this._targetRotation, this._animationProgress);
				if (this._uiCameraController.CurrentScreen != UICameraController.ScreenType.CameraMode)
				{
					foreach (GameObject gameObject in this._objectsToRotate)
					{
						gameObject.transform.eulerAngles = new Vector3(gameObject.transform.eulerAngles.x, num, gameObject.transform.eulerAngles.z);
					}
				}
				if (this._animationProgress >= 1f)
				{
					this._animatingForVisualUpgradeSelection = false;
					this._rotateByAmount = Vector3.zero;
				}
			}
			else if (this._uiCameraController.CurrentScreen == UICameraController.ScreenType.GarageMain || this._uiCameraController.CurrentScreen == UICameraController.ScreenType.MyCars || this._uiCameraController.CurrentScreen == UICameraController.ScreenType.Visual)
			{
				this._rotateByAmount = Vector3.Lerp(this._rotateByAmount, Vector3.zero, global::UnityEngine.Time.deltaTime * 5f);
				if (this._uiCameraController.CurrentScreen != UICameraController.ScreenType.CameraMode)
				{
					foreach (GameObject gameObject2 in this._objectsToRotate)
					{
						gameObject2.transform.Rotate(this._rotateByAmount);
					}
				}
			}
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00018BD0 File Offset: 0x00016DD0
	public void FindPlatform()
	{
		this._objectsToRotate = new List<GameObject>
		{
			this._objectsToRotate[0],
			Util.GetObjectExactMatch(GameObject.Find("LOCATOR_GARAGE"), "garage_platform")
		};
	}

	// Token: 0x0600017A RID: 378 RVA: 0x000032AA File Offset: 0x000014AA
	public void ToggleEnableInput(bool enableTouch)
	{
		this._inputEnabled = enableTouch;
		if (this._uiCameraController != null)
		{
			this._uiCameraController.ToggleEnableInput(enableTouch);
		}
	}

	// Token: 0x0600017B RID: 379 RVA: 0x000032D0 File Offset: 0x000014D0
	public void DisableInput()
	{
		this.ToggleEnableInput(false);
	}

	// Token: 0x0600017C RID: 380 RVA: 0x000032D9 File Offset: 0x000014D9
	public void DisableRender()
	{
		if (base.camera)
		{
			if (this._cullFlags == 0)
			{
				this._cullFlags = base.camera.cullingMask;
			}
			base.camera.cullingMask = 0;
		}
	}

	// Token: 0x0600017D RID: 381 RVA: 0x00003313 File Offset: 0x00001513
	public void EnableInput()
	{
		this.ToggleEnableInput(true);
	}

	// Token: 0x0600017E RID: 382 RVA: 0x00018C18 File Offset: 0x00016E18
	public void EnableRender()
	{
		if (base.camera && base.camera.cullingMask == 0)
		{
			if (this._cullFlags == 0)
			{
				base.camera.cullingMask = -1;
			}
			else
			{
				base.camera.cullingMask = this._cullFlags;
			}
		}
	}

	// Token: 0x0600017F RID: 383 RVA: 0x00018C74 File Offset: 0x00016E74
	public void RotateCarToVisualUpgradeAngle(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory)
	{
		if (!this._inputEnabled)
		{
			return;
		}
		if (visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL || visualUpgradeCategory == CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER_MATERIAL)
		{
			return;
		}
		this._rotateByAmount = -this._objectsToRotate[0].transform.eulerAngles;
		this._animatingForVisualUpgradeSelection = true;
		this._animationProgress = 0f;
		this._origRotation = this._objectsToRotate[0].transform.eulerAngles.y;
		this._targetRotation = this._visualUpgradeLocatorList[visualUpgradeCategory];
	}

	// Token: 0x0400015D RID: 349
	public float _touchYCutoff;

	// Token: 0x0400015E RID: 350
	public List<GameObject> _objectsToRotate;

	// Token: 0x0400015F RID: 351
	private Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, float> _visualUpgradeLocatorList = new Dictionary<CarDB.VISUAL_UPGRADE_CATEGORY, float>
	{
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.BODY,
			130f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY,
			120f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD,
			196f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.VINYL,
			255f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW,
			215f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER,
			20f
		},
		{
			CarDB.VISUAL_UPGRADE_CATEGORY.RIM,
			135f
		}
	};

	// Token: 0x04000160 RID: 352
	private float lastX;

	// Token: 0x04000161 RID: 353
	private Vector3 _rotateByAmount = Vector3.zero;

	// Token: 0x04000162 RID: 354
	private UICameraController _uiCameraController;

	// Token: 0x04000163 RID: 355
	private bool _animatingForVisualUpgradeSelection;

	// Token: 0x04000164 RID: 356
	private float _origRotation;

	// Token: 0x04000165 RID: 357
	private float _targetRotation;

	// Token: 0x04000166 RID: 358
	private float _animationProgress;

	// Token: 0x04000167 RID: 359
	private int _cullFlags;

	// Token: 0x04000168 RID: 360
	private bool _inputEnabled = true;
}
