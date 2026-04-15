using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000039 RID: 57
public class DragCameraController : MonoBehaviour
{
	// Token: 0x17000040 RID: 64
	// (get) Token: 0x06000192 RID: 402 RVA: 0x000033AA File Offset: 0x000015AA
	public static DragCameraController Instance
	{
		get
		{
			return DragCameraController._instance;
		}
	}

	// Token: 0x06000193 RID: 403 RVA: 0x000033B1 File Offset: 0x000015B1
	private void Awake()
	{
		DragCameraController._instance = this;
		this.layerMaskToggled = 1 << LayerMask.NameToLayer("blur");
	}

	// Token: 0x06000194 RID: 404 RVA: 0x00019144 File Offset: 0x00017344
	private void SetupPlayer(GameObject newPlayerCar)
	{
		Debug.Log("SETTING UP THE PLAYER");
		this._playerCar = newPlayerCar;
		this._playerCarEngine = this._playerCar.GetComponentInChildren<CarEngine>();
		this._directorGO = GameObject.Find("Director Camera");
		this._directorCam = this._directorGO.GetComponentInChildren<Camera>();
		this._directorCam.enabled = true;
		this._directorCam.fov = this._startingFOV;
		this._directorCam.far = this._startingFAR;
		if (!this.ignoreDirectors)
		{
			this._directorGO.transform.parent = this._playerCar.transform;
			this._directorCam.enabled = true;
		}
		this._playerStartPos = this._playerCar.transform.position;
		this._playerSet = true;
		this._directorCam.SendMessage("Initialize", this);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00019224 File Offset: 0x00017424
	private void SetupAI(GameObject newAICar)
	{
		if (newAICar.name == "NullAICar")
		{
			global::UnityEngine.Object.Destroy(newAICar);
			return;
		}
		this._aiCar = newAICar;
		this._aiStartPos = this._aiCar.transform.position;
		this._aiSet = true;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x000033CE File Offset: 0x000015CE
	private void FixedUpdate()
	{
		if (!(this._directorCam != null) || this._directorGO != null)
		{
		}
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00019274 File Offset: 0x00017474
	public void OnDirectorControl()
	{
		if (!this.ignoreDirectors && this._directorGO != null)
		{
			this._directorGO.transform.parent = GameObject.Find("LOCATOR_PLAYER").transform.GetComponentInChildren<CarEngine>().transform;
			this._lookAtCar = false;
			this.controlledByDirector = true;
			this._directorGO.gameObject.active = true;
			this._directorCam.fov = 45f;
			this._directorCam.far = this._startingFAR;
			this.controlledByDirector = true;
		}
		this._directorCam.far = 175f;
	}

	// Token: 0x06000198 RID: 408 RVA: 0x000033F2 File Offset: 0x000015F2
	public void OnDirectorRelease()
	{
		if (!this.ignoreDirectors)
		{
			if (this._directorCam != null)
			{
				this._directorGO.gameObject.active = false;
			}
			this.controlledByDirector = false;
		}
	}

	// Token: 0x06000199 RID: 409 RVA: 0x00019320 File Offset: 0x00017520
	public void DirectorLookAtCar()
	{
		if (!this.ignoreDirectors)
		{
			this._lookAtCar = true;
			this._directorGO.transform.LookAt(this._carFocus.position);
			this._lookAtPosition = this._directorGO.transform.position;
		}
	}

	// Token: 0x0600019A RID: 410 RVA: 0x00003428 File Offset: 0x00001628
	public void DirectorNoLookAt()
	{
		this._lookAtCar = false;
	}

	// Token: 0x0600019B RID: 411 RVA: 0x00003431 File Offset: 0x00001631
	public void UpdateDirectorLookAt()
	{
		if (this._lookAtCar && !this.ignoreDirectors)
		{
			this._directorGO.transform.LookAt(this._carFocus.position);
		}
	}

	// Token: 0x0600019C RID: 412 RVA: 0x00002A75 File Offset: 0x00000C75
	public void ShiftEffect()
	{
	}

	// Token: 0x0600019D RID: 413 RVA: 0x00019370 File Offset: 0x00017570
	private IEnumerator WaitForShiftEnd()
	{
		yield return new WaitForSeconds(0.1f);
		yield break;
	}

	// Token: 0x0400017D RID: 381
	public bool ignoreDirectors;

	// Token: 0x0400017E RID: 382
	public GameObject _playerCar;

	// Token: 0x0400017F RID: 383
	public GameObject _aiCar;

	// Token: 0x04000180 RID: 384
	public CarEngine _playerCarEngine;

	// Token: 0x04000181 RID: 385
	public GameObject _cameraLocs;

	// Token: 0x04000182 RID: 386
	private float _playerDist;

	// Token: 0x04000183 RID: 387
	private Vector3 _playerStartPos = Vector3.zero;

	// Token: 0x04000184 RID: 388
	private float _aiDist;

	// Token: 0x04000185 RID: 389
	private Vector3 _aiStartPos = Vector3.zero;

	// Token: 0x04000186 RID: 390
	private bool _playerSet;

	// Token: 0x04000187 RID: 391
	private bool _aiSet;

	// Token: 0x04000188 RID: 392
	private GameObject _directorGO;

	// Token: 0x04000189 RID: 393
	private Camera _directorCam;

	// Token: 0x0400018A RID: 394
	private float _startingFOV = 45f;

	// Token: 0x0400018B RID: 395
	private float _startingFAR = 150f;

	// Token: 0x0400018C RID: 396
	private bool _lookAtCar;

	// Token: 0x0400018D RID: 397
	public float _lookAtDamping = 10f;

	// Token: 0x0400018E RID: 398
	public float _positionDamping = 0.25f;

	// Token: 0x0400018F RID: 399
	private float _amt;

	// Token: 0x04000190 RID: 400
	private float percent;

	// Token: 0x04000191 RID: 401
	private Vector3 _newPosition = Vector3.zero;

	// Token: 0x04000192 RID: 402
	private Vector3 _previousPosition = Vector3.zero;

	// Token: 0x04000193 RID: 403
	private Transform _carFocus;

	// Token: 0x04000194 RID: 404
	private Vector3 _targetFocus = Vector3.zero;

	// Token: 0x04000195 RID: 405
	public Vector3 LastPosition = Vector3.zero;

	// Token: 0x04000196 RID: 406
	public Quaternion LastRotation = Quaternion.identity;

	// Token: 0x04000197 RID: 407
	private bool _shifting;

	// Token: 0x04000198 RID: 408
	private static DragCameraController _instance;

	// Token: 0x04000199 RID: 409
	public bool controlledByDirector;

	// Token: 0x0400019A RID: 410
	private int layerMaskToggled;

	// Token: 0x0400019B RID: 411
	public DragCameraController.State CurrentState;

	// Token: 0x0400019C RID: 412
	private Vector3 camPositionLerped;

	// Token: 0x0400019D RID: 413
	private Vector3 newCamPosition;

	// Token: 0x0400019E RID: 414
	private Vector3 _lookAtPosition = Vector3.zero;

	// Token: 0x0200003A RID: 58
	public enum State
	{
		// Token: 0x040001A0 RID: 416
		Start,
		// Token: 0x040001A1 RID: 417
		Drag,
		// Token: 0x040001A2 RID: 418
		Drift,
		// Token: 0x040001A3 RID: 419
		PostDrift,
		// Token: 0x040001A4 RID: 420
		Finish
	}
}
