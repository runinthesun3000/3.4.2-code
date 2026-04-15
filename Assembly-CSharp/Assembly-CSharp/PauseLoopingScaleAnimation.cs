using System;
using UnityEngine;

// Token: 0x02000161 RID: 353
public class PauseLoopingScaleAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060006E7 RID: 1767 RVA: 0x0000763C File Offset: 0x0000583C
	private void Start()
	{
		this.Register();
		this._loopingScaleAnimation = base.GetComponent<LoopingScaleAnimation>();
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x00007650 File Offset: 0x00005850
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x00007658 File Offset: 0x00005858
	public void Pause()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(true);
		}
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x00007677 File Offset: 0x00005877
	public void Resume()
	{
		if (this._loopingScaleAnimation != null)
		{
			this._loopingScaleAnimation.TogglePause(false);
		}
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000747 RID: 1863
	private LoopingScaleAnimation _loopingScaleAnimation;
}
