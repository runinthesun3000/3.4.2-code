using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000061 RID: 97
public class CarMaterial : MonoBehaviour
{
	// Token: 0x06000286 RID: 646 RVA: 0x0001DE5C File Offset: 0x0001C05C
	public CarMaterial.BodyPartMaterial GetMaterial(CarMaterial.CAR_MATERIAL_TYPE materialType)
	{
		foreach (CarMaterial.BodyPartMaterial bodyPartMaterial in this._materials)
		{
			if (bodyPartMaterial._materialType == materialType)
			{
				return bodyPartMaterial;
			}
		}
		return null;
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0001DEC8 File Offset: 0x0001C0C8
	public void AddMaterial(CarMaterial.CAR_MATERIAL_TYPE materialType, Material material, bool isBlur)
	{
		foreach (CarMaterial.BodyPartMaterial bodyPartMaterial in this._materials)
		{
			if (bodyPartMaterial._materialType == materialType)
			{
				if (isBlur)
				{
					bodyPartMaterial._blurMaterial = material;
				}
				else
				{
					bodyPartMaterial._defaultMaterial = material;
				}
				return;
			}
		}
		CarMaterial.BodyPartMaterial bodyPartMaterial2 = new CarMaterial.BodyPartMaterial();
		bodyPartMaterial2._materialType = materialType;
		if (isBlur)
		{
			bodyPartMaterial2._blurMaterial = material;
		}
		else
		{
			bodyPartMaterial2._defaultMaterial = material;
		}
		this._materials.Add(bodyPartMaterial2);
	}

	// Token: 0x0400029A RID: 666
	public CarDB.VISUAL_UPGRADE_CATEGORY _visualUpgradeCategory;

	// Token: 0x0400029B RID: 667
	public bool _oem;

	// Token: 0x0400029C RID: 668
	public List<CarMaterial.BodyPartMaterial> _materials = new List<CarMaterial.BodyPartMaterial>();

	// Token: 0x02000062 RID: 98
	public enum CAR_MATERIAL_TYPE
	{
		// Token: 0x0400029E RID: 670
		GENERIC,
		// Token: 0x0400029F RID: 671
		BODY_GARAGE,
		// Token: 0x040002A0 RID: 672
		HOOD_GARAGE,
		// Token: 0x040002A1 RID: 673
		RIM,
		// Token: 0x040002A2 RID: 674
		RIM_BLUR,
		// Token: 0x040002A3 RID: 675
		RIM_MATERIAL,
		// Token: 0x040002A4 RID: 676
		SPOILER_MATERIAL,
		// Token: 0x040002A5 RID: 677
		BODY_CITY,
		// Token: 0x040002A6 RID: 678
		HOOD_CITY,
		// Token: 0x040002A7 RID: 679
		BODY_WAREHOUSE,
		// Token: 0x040002A8 RID: 680
		HOOD_WAREHOUSE
	}

	// Token: 0x02000063 RID: 99
	[Serializable]
	public class BodyPartMaterial
	{
		// Token: 0x040002A9 RID: 681
		public CarMaterial.CAR_MATERIAL_TYPE _materialType;

		// Token: 0x040002AA RID: 682
		public Material _defaultMaterial;

		// Token: 0x040002AB RID: 683
		public Material _blurMaterial;
	}
}
