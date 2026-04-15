using System;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000188 RID: 392
public class SparxAppiraterManager : MonoBehaviour
{
	// Token: 0x170000FD RID: 253
	// (get) Token: 0x060009CA RID: 2506 RVA: 0x0000B334 File Offset: 0x00009534
	// (set) Token: 0x060009CB RID: 2507 RVA: 0x0000B33C File Offset: 0x0000953C
	public AppiraterListener Listener { get; set; }

	// Token: 0x060009CC RID: 2508 RVA: 0x000068A1 File Offset: 0x00004AA1
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0000B345 File Offset: 0x00009545
	private void OnDisplay(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDisplay();
		}
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0000B35D File Offset: 0x0000955D
	private void OnDeclined(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnDeclined();
		}
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0000B375 File Offset: 0x00009575
	private void OnRated(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRated();
		}
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x0000B38D File Offset: 0x0000958D
	private void OnRemind(string i)
	{
		if (this.Listener != null)
		{
			this.Listener.OnRemind();
		}
	}
}
