using System;
using UnityEngine;

// Token: 0x02000037 RID: 55
public class CameraShake : MonoBehaviour
{
	// Token: 0x06000187 RID: 391 RVA: 0x0000332D File Offset: 0x0000152D
	private void Initialize(DragCameraController newDCC)
	{
		this._dcc = newDCC;
		if (this._dcc != null)
		{
			this._playerCar = this._dcc._playerCar;
			this._playerCarEngine = this._dcc._playerCarEngine;
		}
	}

	// Token: 0x06000188 RID: 392 RVA: 0x00018E00 File Offset: 0x00017000
	private void Update()
	{
		if (this._dcc != null && this._enabled)
		{
			this.timer += Time.deltaTime * 3.14159274f * this._damping;
			this._speedMultiplier = Mathf.Clamp01((this._playerCarEngine.Speed - this._minSpeedThreshold) / (this._maxSpeedThreshold - this._minSpeedThreshold));
			this._maxRandomRange = this._speedMultiplier;
			if (this.timer > 3.14159274f)
			{
				this.SetDamping();
				this.SetNewTargetPosition();
				this.SetNewTargetRotation();
				this.timer += -3.14159274f;
			}
			else
			{
				base.transform.localPosition = Vector3.Lerp(base.transform.localPosition, this._newTargetPosition, Time.deltaTime * this._damping);
				base.transform.localRotation = Quaternion.Lerp(base.transform.localRotation, Quaternion.Euler(this._newTargetRotation), Time.deltaTime * this._damping);
			}
		}
	}

	// Token: 0x06000189 RID: 393 RVA: 0x00018F18 File Offset: 0x00017118
	private void SetNewTargetPosition()
	{
		if (this._newTargetPosition.y > 0f)
		{
			this._newTargetPosition = global::UnityEngine.Random.insideUnitSphere * this._maxRandomRange * this._maxAmplitude;
			this._newTargetPosition = new Vector3(this._newTargetPosition.x * 0f, Mathf.Abs(this._newTargetPosition.y) * 1.25f, 0f);
		}
		else
		{
			this._newTargetPosition = global::UnityEngine.Random.insideUnitSphere * this._maxRandomRange * this._maxAmplitude;
			this._newTargetPosition = new Vector3(this._newTargetPosition.x * 0f, -Mathf.Abs(this._newTargetPosition.y) * 1.25f, 0f);
		}
	}

	// Token: 0x0600018A RID: 394 RVA: 0x00018FF0 File Offset: 0x000171F0
	private void SetNewTargetRotation()
	{
		this._newTargetRotation = new Vector3(global::UnityEngine.Random.Range(-this._maxRandomRange * this._maxRotation, this._maxRandomRange * this._maxRotation), global::UnityEngine.Random.Range(-this._maxRandomRange * this._maxRotation, this._maxRandomRange * this._maxRotation) * 0f, 0f);
	}

	// Token: 0x0600018B RID: 395 RVA: 0x00003369 File Offset: 0x00001569
	private void SetDamping()
	{
		this._damping = Mathf.Lerp(this._minDamping, this._maxDamping, this._speedMultiplier) + global::UnityEngine.Random.Range(-2.5f, 2.5f);
	}

	// Token: 0x0600018C RID: 396 RVA: 0x00003398 File Offset: 0x00001598
	public void Enable(bool isEnabled)
	{
		this._enabled = isEnabled;
	}

	// Token: 0x0400016C RID: 364
	private DragCameraController _dcc;

	// Token: 0x0400016D RID: 365
	private GameObject _playerCar;

	// Token: 0x0400016E RID: 366
	public CarEngine _playerCarEngine;

	// Token: 0x0400016F RID: 367
	private float _maxAmplitude;

	// Token: 0x04000170 RID: 368
	private float _maxRotation = 0.75f;

	// Token: 0x04000171 RID: 369
	private float _minDamping = 7.5f;

	// Token: 0x04000172 RID: 370
	private float _maxDamping = 12.5f;

	// Token: 0x04000173 RID: 371
	private float _minSpeedThreshold = 10f;

	// Token: 0x04000174 RID: 372
	private float _maxSpeedThreshold = 50f;

	// Token: 0x04000175 RID: 373
	private float _damping = 0.5f;

	// Token: 0x04000176 RID: 374
	private Vector3 _newTargetPosition = Vector3.zero;

	// Token: 0x04000177 RID: 375
	private Vector3 _newTargetRotation = Vector3.zero;

	// Token: 0x04000178 RID: 376
	private float timer;

	// Token: 0x04000179 RID: 377
	private float _speedMultiplier;

	// Token: 0x0400017A RID: 378
	private float _maxRandomRange;

	// Token: 0x0400017B RID: 379
	private bool _enabled = true;
}
