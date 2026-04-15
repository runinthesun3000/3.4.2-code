using System;
using EB;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class UVScroll : MonoBehaviour
{
	// Token: 0x06000133 RID: 307 RVA: 0x00017EBC File Offset: 0x000160BC
	private void Start()
	{
		if (base.renderer != null)
		{
			this._mat = base.renderer.material;
		}
		else
		{
			global::EB.Debug.Log("OBJECT HAS NO RENDERER!", new object[0]);
		}
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			this._playerCar = gameObject.GetComponentInChildren<CarEngine>();
		}
	}

	// Token: 0x06000134 RID: 308 RVA: 0x00017F24 File Offset: 0x00016124
	private void Update()
	{
		if (this._mat != null && this._playerCar != null && !this._paused && this._playerCar.EngineOn)
		{
			this._mat.mainTextureOffset += new Vector2(this._animSpeedX * global::UnityEngine.Time.deltaTime, this._animSpeedY * global::UnityEngine.Time.deltaTime);
		}
	}

	// Token: 0x06000135 RID: 309 RVA: 0x00002F59 File Offset: 0x00001159
	public void TogglePause(bool paused)
	{
		this._paused = paused;
	}

	// Token: 0x06000136 RID: 310 RVA: 0x00002F62 File Offset: 0x00001162
	public void SetSpeed(Vector2 newSpeed)
	{
		this._animSpeedX = newSpeed.x;
		this._animSpeedY = newSpeed.y;
	}

	// Token: 0x04000120 RID: 288
	public float _animSpeedX = 1f;

	// Token: 0x04000121 RID: 289
	public float _animSpeedY;

	// Token: 0x04000122 RID: 290
	private Material _mat;

	// Token: 0x04000123 RID: 291
	private CarEngine _playerCar;

	// Token: 0x04000124 RID: 292
	private bool _paused;
}
