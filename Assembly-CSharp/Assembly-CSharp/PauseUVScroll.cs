using System;
using UnityEngine;

// Token: 0x02000167 RID: 359
public class PauseUVScroll : MonoBehaviour, IPausable
{
	// Token: 0x0600070D RID: 1805 RVA: 0x000077CB File Offset: 0x000059CB
	private void Start()
	{
		this.Register();
		this._uvScroll = base.GetComponent<UVScroll>();
	}

	// Token: 0x0600070E RID: 1806 RVA: 0x000077DF File Offset: 0x000059DF
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x000077E7 File Offset: 0x000059E7
	public void Pause()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(true);
		}
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00007806 File Offset: 0x00005A06
	public void Resume()
	{
		if (this._uvScroll != null)
		{
			this._uvScroll.TogglePause(false);
		}
	}

	// Token: 0x06000711 RID: 1809 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x0400074C RID: 1868
	private UVScroll _uvScroll;
}
