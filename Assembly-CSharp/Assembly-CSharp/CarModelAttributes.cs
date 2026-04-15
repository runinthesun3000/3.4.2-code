using System;
using EB;
using UnityEngine;

// Token: 0x02000064 RID: 100
public class CarModelAttributes : MonoBehaviour
{
	// Token: 0x0600028A RID: 650 RVA: 0x00003BDF File Offset: 0x00001DDF
	public CarModelAttributes.CarModelAttribute GetCarModelAttribute(CarDB.PART_CATEGORY category)
	{
		return this._modelAttributes[(int)category];
	}

	// Token: 0x0600028B RID: 651 RVA: 0x0001DF78 File Offset: 0x0001C178
	public CarModelAttributes.CarModelAttribute GetModelAttribute(CarDB.PART_CATEGORY category)
	{
		int length = Enum.GetValues(typeof(CarDB.PART_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			if (i < this._modelAttributes.Length && this._modelAttributes[i]._category == category)
			{
				return this._modelAttributes[i];
			}
		}
		return null;
	}

	// Token: 0x17000069 RID: 105
	// (get) Token: 0x0600028C RID: 652 RVA: 0x00003BE9 File Offset: 0x00001DE9
	public string AttributeName
	{
		get
		{
			return base.gameObject.name;
		}
	}

	// Token: 0x0600028D RID: 653 RVA: 0x0001DFD8 File Offset: 0x0001C1D8
	public GameObject GetPartPrefab(CarDB.PART_CATEGORY category)
	{
		if (this._modelAttributes[(int)category]._assetPrefab == null)
		{
			global::UnityEngine.Debug.LogWarning("Asset prefab of type " + category.ToString() + " is not set for car model attribute " + base.gameObject.name);
		}
		return this._modelAttributes[(int)category]._assetPrefab;
	}

	// Token: 0x0600028E RID: 654 RVA: 0x0001E034 File Offset: 0x0001C234
	public string GetPartPrefabName(CarDB.PART_CATEGORY category)
	{
		if (category >= (CarDB.PART_CATEGORY)this._modelAttributes.Length || this._modelAttributes[(int)category]._assetPrefab == null)
		{
			global::UnityEngine.Debug.LogWarning("Asset prefab of type " + category.ToString() + " is not set for car model attribute " + base.gameObject.name);
			return string.Empty;
		}
		return this._modelAttributes[(int)category]._assetPrefab.name;
	}

	// Token: 0x0600028F RID: 655 RVA: 0x00003BF6 File Offset: 0x00001DF6
	public static int Compare(CarModelAttributes.CarModelAttribute data1, CarModelAttributes.CarModelAttribute data2)
	{
		return (data1._category >= data2._category) ? 1 : (-1);
	}

	// Token: 0x06000290 RID: 656 RVA: 0x0001E0AC File Offset: 0x0001C2AC
	public GameObject GetAttributeParent(CarDB.PART_CATEGORY category)
	{
		Transform transform = Util.GetObjectExactMatch(base.gameObject, "Model").transform;
		Transform transform2 = transform.FindChild("Body");
		switch (category)
		{
		case CarDB.PART_CATEGORY.BODY:
			return transform.FindChild("Body").gameObject;
		case CarDB.PART_CATEGORY.RIM_FRONT:
		case CarDB.PART_CATEGORY.RIM_BLUR_FRONT:
		case CarDB.PART_CATEGORY.TIRE_FRONT:
		case CarDB.PART_CATEGORY.TIRE_REAR:
		case CarDB.PART_CATEGORY.RIM_REAR:
		case CarDB.PART_CATEGORY.RIM_BLUR_REAR:
			return transform.FindChild("Wheels").gameObject;
		case CarDB.PART_CATEGORY.BRAKE_FRONT:
		case CarDB.PART_CATEGORY.BRAKE_REAR:
			return transform.FindChild("Brakes").gameObject;
		case CarDB.PART_CATEGORY.SPOILER:
			return transform2.FindChild("Spoiler").gameObject;
		case CarDB.PART_CATEGORY.LENS_FLARE_COLLIDER:
			return transform.gameObject;
		case CarDB.PART_CATEGORY.SHADOW:
			return transform.FindChild("Shadow").gameObject;
		case CarDB.PART_CATEGORY.UNDERGLOW:
			return transform.FindChild("Underglow").gameObject;
		case CarDB.PART_CATEGORY.LICENSE_PLATE:
			return transform2.FindChild("LicensePlate").gameObject;
		default:
			return null;
		}
	}

	// Token: 0x040002AC RID: 684
	public string _defaultVisualUpgrade = string.Empty;

	// Token: 0x040002AD RID: 685
	public CarModelAttributes.CarModelAttribute[] _modelAttributes;

	// Token: 0x02000065 RID: 101
	[global::System.Serializable]
	public class CarModelAttribute
	{
		// Token: 0x040002AE RID: 686
		public CarDB.PART_CATEGORY _category;

		// Token: 0x040002AF RID: 687
		public GameObject _assetPrefab;

		// Token: 0x040002B0 RID: 688
		public GameObject _parentObj;
	}
}
