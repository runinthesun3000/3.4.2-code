using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000160 RID: 352
public class PauseAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060006E0 RID: 1760 RVA: 0x00007611 File Offset: 0x00005811
	private void Start()
	{
		this.Register();
		this._savedSpeeds = new List<float>();
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x00007624 File Offset: 0x00005824
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x00034270 File Offset: 0x00032470
	public void Pause()
	{
		if (!this._isPaused)
		{
			this._savedSpeeds.Clear();
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					this._savedSpeeds.Add(animationState.speed);
					animationState.speed = 0f;
				}
			}
			this._isPaused = true;
		}
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x00034328 File Offset: 0x00032528
	public void Resume()
	{
		if (this._isPaused)
		{
			int num = 0;
			foreach (Animation animation in base.GetComponentsInChildren<Animation>())
			{
				foreach (object obj in animation)
				{
					AnimationState animationState = (AnimationState)obj;
					animationState.speed = this._savedSpeeds[num];
					num++;
				}
			}
			this._isPaused = false;
		}
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000745 RID: 1861
	private bool _isPaused;

	// Token: 0x04000746 RID: 1862
	private List<float> _savedSpeeds;
}
