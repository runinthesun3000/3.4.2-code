using System;
using System.Collections;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000D0 RID: 208
[MenuItem(Path = "Actions/Race Start Transition")]
public class SequenceAction_RaceStartTransition : EB.Sequence.Runtime.Action
{
	// Token: 0x06000523 RID: 1315 RVA: 0x0002B6F8 File Offset: 0x000298F8
	[Entry]
	public void StartTransition()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			if (gameObject.transform.root.name.ToLower().Contains("start") || gameObject.transform.root.name.ToLower().Contains("interior"))
			{
				this._startTrackProxies.Add(gameObject);
			}
			else
			{
				this._nonStartTrackProxies.Add(gameObject);
			}
		}
		this.Activate();
		this._findDC = true;
	}

	// Token: 0x06000524 RID: 1316 RVA: 0x00005C72 File Offset: 0x00003E72
	[Entry]
	public void FlickerEnvironment()
	{
		this._flickering = true;
	}

	// Token: 0x06000525 RID: 1317 RVA: 0x00005C7B File Offset: 0x00003E7B
	[Entry]
	public void Finish()
	{
		this.InstantFinish();
	}

	// Token: 0x06000526 RID: 1318 RVA: 0x0002B7A0 File Offset: 0x000299A0
	public void InstantFinish()
	{
		this._beginDestruction = false;
		this.ShowEnvironment(true);
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackProxy"))
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._flickering = false;
		this._fading = false;
		this._finished = true;
		this.Finished.Invoke();
	}

	// Token: 0x06000527 RID: 1319 RVA: 0x0002B804 File Offset: 0x00029A04
	private void ScaleUpTrackProxy()
	{
		foreach (GameObject gameObject in GameObject.FindGameObjectsWithTag("TrackPiece"))
		{
			Transform transform = gameObject.transform.FindChild("3dRoadProxy_buildings");
			if (transform != null)
			{
				AnimateScale.Do(transform.gameObject, EZAnimation.ANIM_MODE.To, Vector3.one, new EZAnimation.Interpolator(EZAnimation.sinusOut), 0.4f, global::UnityEngine.Random.Range(0f, 0.1f), null, null);
			}
		}
	}

	// Token: 0x06000528 RID: 1320 RVA: 0x0002B888 File Offset: 0x00029A88
	private void ShowEnvironment(bool show)
	{
		if (this._directorCamera != null)
		{
			if (show)
			{
				this._directorCamera.cullingMask |= this._layerMaskToggled;
			}
			else
			{
				this._directorCamera.cullingMask &= ~this._layerMaskToggled;
			}
		}
	}

	// Token: 0x06000529 RID: 1321 RVA: 0x0002B8E4 File Offset: 0x00029AE4
	private void SetupCamera()
	{
		GameObject gameObject = GameObject.Find("DC");
		if (gameObject != null)
		{
			this._directorCamera = gameObject.camera;
			this._layerMaskToggled = (1 << LayerMask.NameToLayer("environment")) | (1 << LayerMask.NameToLayer("props")) | (1 << LayerMask.NameToLayer("fx")) | (1 << LayerMask.NameToLayer("light_blooms")) | (1 << LayerMask.NameToLayer("road_decal"));
			this.ShowEnvironment(false);
			this.ScaleUpTrackProxy();
			this._findDC = false;
		}
	}

	// Token: 0x0600052A RID: 1322 RVA: 0x0002B980 File Offset: 0x00029B80
	public override bool Update()
	{
		if (this._findDC)
		{
			this.SetupCamera();
		}
		else
		{
			if (this._finished)
			{
				this.InstantFinish();
				return false;
			}
			if (this._flickering)
			{
				if (this._flickerCount < this._numFlickers)
				{
					if (this._flickerTime == 0f)
					{
						this._flickerTime = global::UnityEngine.Random.Range(this._minTimeBetweenFlickers, this._maxTimeBetweenFlickers);
					}
					this._timer += Time.deltaTime;
					if (this._timer > this._flickerTime)
					{
						this.ShowEnvironment(this._renderersAreOn);
						this._renderersAreOn = !this._renderersAreOn;
						this._flickerTime = 0f;
						this._timer = 0f;
						this._flickerCount++;
					}
				}
				else
				{
					this._timer = 0f;
					this._flickering = false;
					this._fading = true;
				}
			}
			if (this._fading)
			{
				if (this._timer < this._fadeTime)
				{
					this._timer += Time.deltaTime;
					foreach (object obj in this._startTrackProxies)
					{
						GameObject gameObject = (GameObject)obj;
						float num = 1f - this._timer / this._fadeTime;
						if (gameObject.renderer != null)
						{
							if (gameObject.renderer.material.HasProperty("_TintColor"))
							{
								gameObject.renderer.material.SetColor("_TintColor", new Color(num, num, num, 1f));
							}
						}
						else if (gameObject.GetComponent<MeshRenderer>() != null && gameObject.GetComponent<MeshRenderer>().material.HasProperty("_TintColor"))
						{
							gameObject.GetComponent<MeshRenderer>().material.SetColor("_TintColor", new Color(num, num, num, 1f));
						}
					}
				}
				else
				{
					foreach (object obj2 in this._startTrackProxies)
					{
						GameObject gameObject2 = (GameObject)obj2;
						global::UnityEngine.Object.Destroy(gameObject2);
					}
					this._fading = false;
					this._timer = 0f;
					this._beginDestruction = true;
				}
			}
			if (this._beginDestruction)
			{
				if (this.count < this._nonStartTrackProxies.Count)
				{
					global::UnityEngine.Object.Destroy((GameObject)this._nonStartTrackProxies[this.count]);
				}
				this.count++;
				if (this.count == this._nonStartTrackProxies.Count)
				{
					this._finished = true;
				}
			}
		}
		return true;
	}

	// Token: 0x0400051B RID: 1307
	private Camera _directorCamera;

	// Token: 0x0400051C RID: 1308
	private int _layerMaskToggled;

	// Token: 0x0400051D RID: 1309
	private int _flickerCount;

	// Token: 0x0400051E RID: 1310
	private int _numFlickers = 10;

	// Token: 0x0400051F RID: 1311
	private float _flickerTime;

	// Token: 0x04000520 RID: 1312
	private float _minTimeBetweenFlickers = 0.05f;

	// Token: 0x04000521 RID: 1313
	private float _maxTimeBetweenFlickers = 0.05f;

	// Token: 0x04000522 RID: 1314
	private bool _renderersAreOn;

	// Token: 0x04000523 RID: 1315
	private bool _flickering;

	// Token: 0x04000524 RID: 1316
	private Color _startColor = new Color(1f, 1f, 1f, 1f);

	// Token: 0x04000525 RID: 1317
	private Color _endColor = new Color(1f, 1f, 1f, 0f);

	// Token: 0x04000526 RID: 1318
	private float _fadeTime = 0.5f;

	// Token: 0x04000527 RID: 1319
	private bool _fading;

	// Token: 0x04000528 RID: 1320
	private bool _beginDestruction;

	// Token: 0x04000529 RID: 1321
	private ArrayList _nonStartTrackProxies = new ArrayList();

	// Token: 0x0400052A RID: 1322
	private ArrayList _startTrackProxies = new ArrayList();

	// Token: 0x0400052B RID: 1323
	private int count;

	// Token: 0x0400052C RID: 1324
	private float _timer;

	// Token: 0x0400052D RID: 1325
	private bool _finished;

	// Token: 0x0400052E RID: 1326
	private bool _findDC;

	// Token: 0x0400052F RID: 1327
	[Trigger]
	public Trigger Finished = new Trigger();
}
