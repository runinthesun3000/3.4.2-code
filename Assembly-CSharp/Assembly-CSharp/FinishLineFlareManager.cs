using System;
using EB;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class FinishLineFlareManager : MonoBehaviour
{
	// Token: 0x0600043C RID: 1084 RVA: 0x00027E1C File Offset: 0x0002601C
	private void Start()
	{
		this._flaresStart = Util.GetObjectExactMatch(base.gameObject, "FlaresStart");
		this._flaresEnd = Util.GetObjectExactMatch(base.gameObject, "FlaresEnd");
		this.EnableFlares(this._flaresStart, true);
		this.EnableFlares(this._flaresEnd, false);
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x00027E70 File Offset: 0x00026070
	private void Update()
	{
		if (RaceManager.Instance != null)
		{
			if (this._flaresStartOn && RaceManager.Instance.RaceStarted)
			{
				this._startTimer += global::UnityEngine.Time.deltaTime;
				if (this._startTimer >= this._flaresStartDelayUntilOff)
				{
					if (this._flaresStart != null)
					{
						this.EnableFlares(this._flaresStart, false);
					}
					this._flaresStartOn = false;
				}
			}
			if (!this._flaresEndOn)
			{
				if (this._locatorPlayer == null)
				{
					this._locatorPlayer = GameObject.Find("LOCATOR_PLAYER");
				}
				else
				{
					this._pc = this._locatorPlayer.GetComponentInChildren<PlayerController>();
				}
				if (this._pc != null && this._pc.CurrentLap == RaceManager.Instance.RaceData.heistGateTimes.Length - 1)
				{
					if (this._flaresEnd != null)
					{
						this.EnableFlares(this._flaresEnd, true);
					}
					this._flaresEndOn = true;
				}
			}
		}
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x00027F8C File Offset: 0x0002618C
	private void EnableFlares(GameObject parentGO, bool enable)
	{
		if (parentGO == null)
		{
			global::EB.Debug.LogWarning("Flare object does not exist.", new object[0]);
			return;
		}
		foreach (ParticleSystem particleSystem in parentGO.GetComponentsInChildren<ParticleSystem>())
		{
			if (enable)
			{
				particleSystem.Play();
			}
			else
			{
				particleSystem.Stop();
			}
		}
		if (parentGO.particleSystem != null)
		{
			if (enable)
			{
				parentGO.particleSystem.Play();
			}
			else
			{
				parentGO.particleSystem.Stop();
			}
		}
	}

	// Token: 0x0400044E RID: 1102
	private GameObject _flaresStart;

	// Token: 0x0400044F RID: 1103
	private GameObject _flaresEnd;

	// Token: 0x04000450 RID: 1104
	private bool _flaresStartOn = true;

	// Token: 0x04000451 RID: 1105
	private bool _flaresEndOn;

	// Token: 0x04000452 RID: 1106
	private float _startTimer;

	// Token: 0x04000453 RID: 1107
	private float _flaresStartDelayUntilOff = 4f;

	// Token: 0x04000454 RID: 1108
	private PlayerController _pc;

	// Token: 0x04000455 RID: 1109
	private GameObject _locatorPlayer;
}
