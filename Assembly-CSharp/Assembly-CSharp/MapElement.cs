using System;
using UnityEngine;

// Token: 0x020001A5 RID: 421
public class MapElement : MonoBehaviour
{
	// Token: 0x06000981 RID: 2433 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x00008BC0 File Offset: 0x00006DC0
	public static string GetTag()
	{
		return "MapElement";
	}

	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06000983 RID: 2435 RVA: 0x00008BC7 File Offset: 0x00006DC7
	public bool Visible
	{
		get
		{
			return this._visible;
		}
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x00008BCF File Offset: 0x00006DCF
	private void EnableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(true);
		}
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x00008BE9 File Offset: 0x00006DE9
	private void DisableMapElement(string mapid)
	{
		if (mapid == this._mapId)
		{
			this.SetVisibleIcon(false);
		}
	}

	// Token: 0x06000986 RID: 2438 RVA: 0x00008C03 File Offset: 0x00006E03
	private void SetVisibleIcon(bool active)
	{
		this._visible = active;
		base.gameObject.GetComponentInChildren<Collider>().enabled = active;
		NGUITools.SetActiveChildren(base.transform.GetChild(0).gameObject, active);
	}

	// Token: 0x04000A4D RID: 2637
	public string _mapId = string.Empty;

	// Token: 0x04000A4E RID: 2638
	public bool CountsForProgress = true;

	// Token: 0x04000A4F RID: 2639
	private bool _visible;
}
