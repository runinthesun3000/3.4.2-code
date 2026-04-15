using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002E0 RID: 736
public class MyCarsClassItem : MonoBehaviour
{
	// Token: 0x0600130A RID: 4874 RVA: 0x0007C474 File Offset: 0x0007A674
	private void Awake()
	{
		this.grid = Util.FindComponent<UIGrid>(base.gameObject);
		this.label = Util.GetObjectExactMatch(base.gameObject, "Label").GetComponent<UILabel>();
		this.TierLabel = Util.GetObjectExactMatch(base.gameObject, "TierLabel");
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0000C0C0 File Offset: 0x0000A2C0
	public static int SortByPriority(MyCarsCarItem.MyCarInfo a, MyCarsCarItem.MyCarInfo b)
	{
		return a.carMetaData.sortPriority - b.carMetaData.sortPriority;
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x0007C4C4 File Offset: 0x0007A6C4
	public void Init(MyCarsUI parentScreen, CarClass.CAR_CLASS carClass, bool showSelectedCar)
	{
		this.label.text = ((int)(carClass + 1)).ToString();
		string text = Localizer.Format("ID_UI_MYCAR_CLASSITEM_TITLE", new object[] { this.label.text });
		UIUtils.SetLabelContents(this.TierLabel, text);
		int num = Mathf.Clamp((int)carClass, 0, Tuning.Instance.TierColors.Length - 1);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "iconFlag");
		if (objectExactMatch != null)
		{
			UISprite component = objectExactMatch.GetComponent<UISprite>();
			component.color = Tuning.Instance.TierColors[num];
		}
		int num2 = 0;
		List<MyCarsCarItem.MyCarInfo> list = new List<MyCarsCarItem.MyCarInfo>();
		bool flag = Tuning.Instance.ShowDefaultCarAsOwned;
		List<CarDB.CarMetaData> list2 = new List<CarDB.CarMetaData>();
		List<CarDB.CarMetaData> carDataForClass = CarDB.GetCarDataForClass(carClass);
		for (int i = 0; i < carDataForClass.Count; i++)
		{
			list2.Add(carDataForClass[i]);
		}
		List<CarManager.CarRecord> ownedCars = CarManager.Instance.OwnedCars;
		foreach (CarManager.CarRecord carRecord in ownedCars)
		{
			CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(carRecord.recipe.hash);
			if (carRecord.recipe.CarClass == carClass && carMetaData.carClass != (int)carRecord.recipe.CarClass)
			{
				global::UnityEngine.Debug.LogWarning(string.Concat(new object[]
				{
					"-----------------Adding ",
					carRecord.recipe.Name,
					" ---for car class: ",
					carClass
				}));
				list2.Add(CarDB.GetCarMetaData(carRecord.recipe.hash));
			}
		}
		for (int j = 0; j < ownedCars.Count; j++)
		{
			MyCarsCarItem.MyCarInfo myCarInfo = new MyCarsCarItem.MyCarInfo();
			myCarInfo.record = ownedCars[j];
			myCarInfo.state = MyCarsCarItem.MyCarInfo.CarState.Owned;
			for (int k = 0; k < list2.Count; k++)
			{
				if (list2[k].hash == ownedCars[j].recipe.hash && ownedCars[j].recipe.CarClass == carClass)
				{
					global::UnityEngine.Debug.LogWarning("-------ADDING: " + list2[k].friendlyName);
					myCarInfo.carMetaData = list2[k];
					if (CarDB.GetDefaultCarRecipeHash() == ownedCars[j].recipe.hash)
					{
						flag = false;
					}
					break;
				}
			}
			if (myCarInfo.carMetaData != null)
			{
				bool flag2 = Profile.Instance.ActiveRecipeHash == myCarInfo.record.recipe.hash && Profile.Instance.ActiveCarId == myCarInfo.record.carId;
				if (flag2)
				{
					if (!showSelectedCar)
					{
						goto IL_0306;
					}
					myCarInfo.state = MyCarsCarItem.MyCarInfo.CarState.Selected;
				}
				list.Add(myCarInfo);
				num2++;
			}
			IL_0306:;
		}
		int l = 0;
		while (l < list2.Count)
		{
			MyCarsCarItem.MyCarInfo myCarInfo2 = new MyCarsCarItem.MyCarInfo();
			myCarInfo2.carMetaData = list2[l];
			bool flag3 = Profile.Instance.Recipe.Name == list2[l].name && Profile.Instance.Recipe.CarClass == (CarClass.CAR_CLASS)list2[l].carClass;
			bool flag4 = false;
			bool flag5 = false;
			List<CarManager.CarRecord> cars = CarManager.Instance.GetCars(myCarInfo2.carMetaData.hash, carClass);
			foreach (CarManager.CarRecord carRecord2 in cars)
			{
				if (!carRecord2.recipe.IsEliteCar())
				{
					flag4 = true;
					break;
				}
				if (carRecord2.recipe.CarClass != (CarClass.CAR_CLASS)myCarInfo2.carMetaData.carClass)
				{
					flag5 = true;
				}
			}
			if (flag && myCarInfo2.carMetaData.hash == CarDB.GetDefaultCarRecipeHash() && Profile.Instance.Recipe.CarClass == carClass)
			{
				myCarInfo2.state = ((!flag3) ? MyCarsCarItem.MyCarInfo.CarState.Owned : MyCarsCarItem.MyCarInfo.CarState.Selected);
				goto IL_04D6;
			}
			if (!flag4)
			{
				if (!flag5)
				{
					if ((!myCarInfo2.carMetaData.isHidden || DebugMenu.debugUnlock) && !myCarInfo2.carMetaData.isPrestige)
					{
						bool flag6 = !UnlocksManager.Instance.IsUnlocked(myCarInfo2.carMetaData.name);
						myCarInfo2.state = ((!flag6) ? MyCarsCarItem.MyCarInfo.CarState.Unselected : MyCarsCarItem.MyCarInfo.CarState.Locked);
						goto IL_04D6;
					}
				}
			}
			IL_0509:
			l++;
			continue;
			IL_04D6:
			myCarInfo2.record = new CarManager.CarRecord();
			myCarInfo2.record.recipe = CarDB.GetRecipe(myCarInfo2.carMetaData);
			list.Add(myCarInfo2);
			num2++;
			goto IL_0509;
		}
		list.Sort(new Comparison<MyCarsCarItem.MyCarInfo>(MyCarsClassItem.SortByPriority));
		for (int m = 0; m < list.Count; m++)
		{
			this.CreateItem(m, list[m], parentScreen);
		}
		if (num2 == 0)
		{
			int num3 = num2 % this.grid.maxPerLine;
			for (int n = 0; n < this.grid.maxPerLine - num3; n++)
			{
				MyCarsCarItem.MyCarInfo myCarInfo3 = new MyCarsCarItem.MyCarInfo();
				myCarInfo3.carMetaData = new CarDB.CarMetaData
				{
					friendlyName = "ID_UI_MYCAR_PADDED_ITEM"
				};
				myCarInfo3.state = MyCarsCarItem.MyCarInfo.CarState.Unknown;
				this.CreateItem(num2 + n, myCarInfo3, parentScreen);
			}
		}
		this.grid.Reposition();
	}

	// Token: 0x0600130F RID: 4879 RVA: 0x0007CACC File Offset: 0x0007ACCC
	private void CreateItem(int counter, MyCarsCarItem.MyCarInfo info, MyCarsUI parentScreen)
	{
		GameObject gameObject = NGUITools.AddChild(this.grid.gameObject, this.carItemPrefab);
		gameObject.name = string.Format("MyCar_CarItem[{0}]", counter + 1);
		gameObject.transform.localPosition = Vector3.back * 5f;
		MyCarsCarItem component = gameObject.GetComponent<MyCarsCarItem>();
		if (component != null)
		{
			component.Init(parentScreen, info);
		}
	}

	// Token: 0x04001468 RID: 5224
	public GameObject carItemPrefab;

	// Token: 0x04001469 RID: 5225
	private UIGrid grid;

	// Token: 0x0400146A RID: 5226
	private UILabel label;

	// Token: 0x0400146B RID: 5227
	private GameObject TierLabel;
}
