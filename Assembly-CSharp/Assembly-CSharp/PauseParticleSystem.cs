using System;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class PauseParticleSystem : MonoBehaviour, IPausable
{
	// Token: 0x060006F8 RID: 1784 RVA: 0x000076DD File Offset: 0x000058DD
	private void Start()
	{
		this.Register();
	}

	// Token: 0x060006F9 RID: 1785 RVA: 0x000076E5 File Offset: 0x000058E5
	private void OnDestroy()
	{
		this.Unregister();
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x00034494 File Offset: 0x00032694
	public void Pause()
	{
		if (base.particleSystem != null)
		{
			if (base.particleSystem.isPlaying)
			{
				this.isPlaying = true;
				base.particleSystem.Pause(true);
			}
			else
			{
				this.isPlaying = false;
			}
		}
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x000076ED File Offset: 0x000058ED
	public void Resume()
	{
		if (base.particleSystem != null && this.isPlaying)
		{
			base.particleSystem.Play(true);
		}
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0000762C File Offset: 0x0000582C
	public void Register()
	{
		PauseManager.Register(this);
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x00007634 File Offset: 0x00005834
	public void Unregister()
	{
		PauseManager.Unregister(this);
	}

	// Token: 0x04000749 RID: 1865
	private bool isPlaying;
}
