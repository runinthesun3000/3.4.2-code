using System;
using UnityEngine;

// Token: 0x02000165 RID: 357
public class PauseSpriteAnimation : MonoBehaviour, IPausable
{
	// Token: 0x060006FF RID: 1791 RVA: 0x00007717 File Offset: 0x00005917
	private void Start()
	{
		this.Register();
		this._spriteAnimation = base.GetComponent<SpriteAnimation>();
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0000772B File Offset: 0x0000592B
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00007733 File Offset: 0x00005933
	public void Pause()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(true);
		}
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x00007752 File Offset: 0x00005952
	public void Resume()
	{
		if (this._spriteAnimation != null)
		{
			this._spriteAnimation.TogglePause(false);
		}
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400074A RID: 1866
	private SpriteAnimation _spriteAnimation;
}
