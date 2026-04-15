using System;
using UnityEngine;

// Token: 0x02000166 RID: 358
public class PauseUVAnimator : MonoBehaviour, IPausable
{
	// Token: 0x06000706 RID: 1798 RVA: 0x00007771 File Offset: 0x00005971
	private void Start()
	{
		this.Register();
		this._uvAnimator = base.GetComponent<UVAnimator>();
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x00007785 File Offset: 0x00005985
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x0000778D File Offset: 0x0000598D
	public void Pause()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(true);
		}
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x000077AC File Offset: 0x000059AC
	public void Resume()
	{
		if (this._uvAnimator != null)
		{
			this._uvAnimator.TogglePause(false);
		}
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400074B RID: 1867
	private UVAnimator _uvAnimator;
}
