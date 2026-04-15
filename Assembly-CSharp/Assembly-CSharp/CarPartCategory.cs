using System;
using UnityEngine;

// Token: 0x02000066 RID: 102
public class CarPartCategory : MonoBehaviour
{
	// Token: 0x1700006A RID: 106
	// (get) Token: 0x06000293 RID: 659 RVA: 0x00003C10 File Offset: 0x00001E10
	// (set) Token: 0x06000294 RID: 660 RVA: 0x00003C18 File Offset: 0x00001E18
	public CarDB.PART_CATEGORY Category
	{
		get
		{
			return this._category;
		}
		set
		{
			this._category = value;
		}
	}

	// Token: 0x040002B1 RID: 689
	public CarDB.PART_CATEGORY _category;
}
