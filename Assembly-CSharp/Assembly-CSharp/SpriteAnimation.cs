using System;
using UnityEngine;

// Token: 0x02000027 RID: 39
public class SpriteAnimation : MonoBehaviour
{
	// Token: 0x06000122 RID: 290 RVA: 0x00017918 File Offset: 0x00015B18
	private void Start()
	{
		this._columnOffset = 1f / (float)this._numberOfColumns;
		this._rowOffset = 1f / (float)this._numberOfRows;
		base.renderer.material.mainTextureScale = new Vector2(this._columnOffset, this._rowOffset);
		this._frameTime = 1f / (float)this._FPS;
		if (this._randomStartFrame)
		{
			this._currentFrame = global::UnityEngine.Random.Range(0, this._numberOfFrames);
			this.SetFrame(this._currentFrame);
		}
		else
		{
			this._currentFrame = 0;
		}
	}

	// Token: 0x06000123 RID: 291 RVA: 0x000179B4 File Offset: 0x00015BB4
	private void Update()
	{
		this._timer += Time.deltaTime;
		if (this._timer > this._frameTime && !this._stopped)
		{
			this._currentFrame++;
			this.SetFrame(this._currentFrame % this._numberOfFrames);
			this._timer = 0f;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			this._stopped = !this._stopped;
			this._currentFrame = 0;
			this.SetFrame(this._currentFrame);
		}
		if (this._stopped)
		{
			if (Input.GetKeyDown(KeyCode.W))
			{
				this._currentFrame--;
				this.SetFrame(this._currentFrame);
			}
			else if (Input.GetKeyDown(KeyCode.E))
			{
				this._currentFrame++;
				this.SetFrame(this._currentFrame);
			}
		}
	}

	// Token: 0x06000124 RID: 292 RVA: 0x00017AA8 File Offset: 0x00015CA8
	private void SetFrame(int frameNumber)
	{
		int num = frameNumber / this._numberOfColumns;
		int num2 = frameNumber % this._numberOfColumns;
		base.renderer.material.mainTextureOffset = new Vector2(this._columnOffset * (float)num2, -this._rowOffset * (float)num);
	}

	// Token: 0x06000125 RID: 293 RVA: 0x00002E55 File Offset: 0x00001055
	public void TogglePause(bool paused)
	{
		this._stopped = paused;
	}

	// Token: 0x040000F4 RID: 244
	public int _numberOfColumns;

	// Token: 0x040000F5 RID: 245
	public int _numberOfRows;

	// Token: 0x040000F6 RID: 246
	public int _numberOfFrames;

	// Token: 0x040000F7 RID: 247
	public int _FPS;

	// Token: 0x040000F8 RID: 248
	public bool _randomStartFrame;

	// Token: 0x040000F9 RID: 249
	private float _xOffset;

	// Token: 0x040000FA RID: 250
	private float _yOffset;

	// Token: 0x040000FB RID: 251
	private float _columnOffset;

	// Token: 0x040000FC RID: 252
	private float _rowOffset;

	// Token: 0x040000FD RID: 253
	private float _timer;

	// Token: 0x040000FE RID: 254
	private float _frameTime;

	// Token: 0x040000FF RID: 255
	private int _currentFrame;

	// Token: 0x04000100 RID: 256
	private bool _stopped;
}
