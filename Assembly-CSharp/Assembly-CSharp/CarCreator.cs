using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000045 RID: 69
public class CarCreator : MonoBehaviour
{
	// Token: 0x060001C5 RID: 453 RVA: 0x0000351E File Offset: 0x0000171E
	private void Awake()
	{
		this._alphaTexture = (Texture2D)Resources.Load("Misc/alpha");
		this.CarName = base.gameObject.name;
		this._carModelAttributes = base.gameObject.GetComponent<CarModelAttributes>();
		this.AssembleCar();
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000355D File Offset: 0x0000175D
	public void BuildVisualUpgrade(CarDB.Recipe recipe, CarDB.ENVIRONMENT_TYPE envType, bool isAI = false)
	{
		this.BuildVisualUpgrade(recipe, base.gameObject, envType, isAI);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00019984 File Offset: 0x00017B84
	public void BuildVisualUpgrade(CarDB.Recipe recipe, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType, bool isAI = false)
	{
		int length = Enum.GetValues(typeof(CarDB.VISUAL_UPGRADE_CATEGORY)).Length;
		for (int i = 0; i < length; i++)
		{
			this.BuildVisualUpgrade((CarDB.VISUAL_UPGRADE_CATEGORY)i, recipe, carObj, envType);
		}
		LightProbeAnchor.Instance.AssignLightProbes(carObj, envType);
		TextureCompositeManager.Instance.CompositeTextures(carObj, isAI);
		this.ReplaceHeadlight(carObj);
		this.StripCar(carObj);
	}

	// Token: 0x060001C8 RID: 456 RVA: 0x000199EC File Offset: 0x00017BEC
	private void ReplaceHeadlight(GameObject carObj)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(carObj, "Headlight");
		if (objectExactMatch && objectExactMatch.renderer && objectExactMatch.renderer.material)
		{
			objectExactMatch.renderer.material.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_GroundLight");
		}
	}

	// Token: 0x060001C9 RID: 457 RVA: 0x00019A50 File Offset: 0x00017C50
	private void StripCar(GameObject carObj)
	{
		if (RenderQualitySettings.IsSlowDevice())
		{
			if (RenderQualitySettings.Instance.CurrentEnvironment() != RenderQualitySettings.EBG_ENV.GARAGE)
			{
				this.StripRenderer(Util.GetObjectExactMatch(carObj, "Lensflare"));
			}
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "LicensePlate"));
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "Brakes"));
			this.StripRenderer(Util.GetObjectExactMatch(carObj, "Headlight"));
		}
		Assets.FixupEditorMaterials(carObj);
	}

	// Token: 0x060001CA RID: 458 RVA: 0x00019AC0 File Offset: 0x00017CC0
	private void StripRenderer(GameObject obj)
	{
		if (obj)
		{
			global::UnityEngine.Object.Destroy(obj.renderer);
			foreach (Renderer renderer in obj.GetComponentsInChildren<Renderer>())
			{
				global::UnityEngine.Object.Destroy(renderer);
			}
		}
	}

	// Token: 0x060001CB RID: 459 RVA: 0x00019B08 File Offset: 0x00017D08
	public void BuildVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, CarDB.Recipe recipe, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType)
	{
		int visualUpgradeHash = recipe.GetVisualUpgradeHash(visualUpgradeCategory);
		if (visualUpgradeHash == -1)
		{
			this.DisassembleVisualUpgrade(visualUpgradeCategory, carObj);
			return;
		}
		CarDB.VisualUpgradeMetaData visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHash);
		if (visualUpgradeMetaData == null)
		{
			global::EB.Debug.LogWarning(string.Concat(new object[]
			{
				"vuMetaData could not be found for the visual upgrade category while assembling visual upgrade: ",
				visualUpgradeCategory.ToString(),
				" --- visualUpgradeHash: ",
				visualUpgradeHash
			}), new object[0]);
			int visualUpgradeHashFromString = CarDB.GetVisualUpgradeHashFromString(this._carModelAttributes._defaultVisualUpgrade, visualUpgradeCategory);
			if (visualUpgradeHashFromString == -1)
			{
				this.DisassembleVisualUpgrade(visualUpgradeCategory, carObj);
				return;
			}
			visualUpgradeMetaData = CarDB.GetVisualUpgradeMetaData(visualUpgradeHashFromString);
		}
		if (visualUpgradeMetaData != null)
		{
			this.AssembleVisualUpgrade(visualUpgradeMetaData, carObj, envType);
		}
	}

	// Token: 0x060001CC RID: 460 RVA: 0x00019BB0 File Offset: 0x00017DB0
	public void AssembleVisualUpgrade(CarDB.VisualUpgradeMetaData vuMetaData, GameObject carObj, CarDB.ENVIRONMENT_TYPE envType)
	{
		GameObject gameObject = (GameObject)Assets.Load(vuMetaData.visualUpgradePrefabPath);
		CarMaterial component = gameObject.GetComponent<CarMaterial>();
		CarTexture component2 = gameObject.GetComponent<CarTexture>();
		CarVuPartPrefab component3 = gameObject.GetComponent<CarVuPartPrefab>();
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		MeshRenderer component4 = bodyPartObjects[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component5 = bodyPartObjects[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component6 = bodyPartObjects[0].transform.GetChild(2).gameObject.GetComponent<MeshRenderer>();
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_FRONT, carObj);
		CarCreator.GetBodyPartObjects(bodyPartObjects2, CarDB.PART_CATEGORY.RIM_REAR, carObj);
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.RIM_BLUR_FRONT, carObj);
		CarCreator.GetBodyPartObjects(bodyPartObjects3, CarDB.PART_CATEGORY.RIM_BLUR_REAR, carObj);
		switch (vuMetaData.VisualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.BODY:
			switch (envType)
			{
			case CarDB.ENVIRONMENT_TYPE.GARAGE:
				component4.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_GARAGE)._defaultMaterial;
				component5.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_GARAGE)._defaultMaterial;
				break;
			case CarDB.ENVIRONMENT_TYPE.CITY:
			case CarDB.ENVIRONMENT_TYPE.AIRPORT:
				component4.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_CITY)._defaultMaterial;
				component5.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_CITY)._defaultMaterial;
				break;
			case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
				component4.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.BODY_WAREHOUSE)._defaultMaterial;
				component5.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.HOOD_WAREHOUSE)._defaultMaterial;
				break;
			}
			this.ChangeSpoilerMaterial(carObj, bodyPartObjects, component4.material);
			if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
			{
				int num = 0;
				Material[] sharedMaterials = component6.sharedMaterials;
				foreach (Material material in component6.sharedMaterials)
				{
					if (!(material == null) && material.name != null)
					{
						if (material.name.EndsWith("window"))
						{
							switch (envType)
							{
							case CarDB.ENVIRONMENT_TYPE.CITY:
							case CarDB.ENVIRONMENT_TYPE.AIRPORT:
							{
								Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/glass/" + material.name + "_city");
								if (material2 != null)
								{
									sharedMaterials[num] = material2;
								}
								else
								{
									component6.sharedMaterials[num].shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_City_v15_glass");
								}
								break;
							}
							case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
							{
								Material material2 = Assets.Load<Material>("Bundles/cars/env_swap/glass/" + material.name + "_warehouse");
								if (material2)
								{
									sharedMaterials[num] = material2;
								}
								else
								{
									component6.sharedMaterials[num].shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_Warehouse_v15_glass");
								}
								break;
							}
							}
						}
						else if (material.name.EndsWith("chrome"))
						{
							Material material3 = null;
							if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT)
							{
								material3 = Assets.Load<Material>("Bundles/cars/env_swap/chrome/chrome_city");
							}
							else if (envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
							{
								material3 = Assets.Load<Material>("Bundles/cars/env_swap/chrome/chrome_warehouse");
							}
							if (material3 != null)
							{
								sharedMaterials[num] = material3;
							}
						}
						else if (material.name.EndsWith("carbon"))
						{
							Material material4 = null;
							if (envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT)
							{
								material4 = Assets.Load<Material>("Bundles/cars/env_swap/carbon/carbon_city");
							}
							else if (envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE)
							{
								material4 = Assets.Load<Material>("Bundles/cars/env_swap/carbon/carbon_warehouse");
							}
							if (material4 != null)
							{
								sharedMaterials[num] = material4;
							}
						}
						num++;
					}
				}
				component6.sharedMaterials = sharedMaterials;
			}
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
			component4.material.SetTexture("_MainTex", component2._texture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
			component5.material.SetTexture("_MainTex", component2._texture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
			component4.material.SetTexture("_DecalTex", component2._texture);
			component5.material.SetTexture("_DecalTex", component2._texture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		{
			List<GameObject> bodyPartObjects4 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.UNDERGLOW, carObj);
			for (int j = 0; j < bodyPartObjects4.Count; j++)
			{
				MeshRenderer component7 = bodyPartObjects4[j].gameObject.GetComponent<MeshRenderer>();
				component7.material.shader = Shader.Find("EBG/CarPaint/Underglow");
				component7.material.SetTexture("_MainTex", component2._texture);
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
		{
			List<GameObject> bodyPartObjects5 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
			if (component3._oem)
			{
				foreach (GameObject gameObject2 in bodyPartObjects5)
				{
					global::UnityEngine.Object.DestroyImmediate(gameObject2);
				}
				this.ChangeSpoilerMaterial(carObj, bodyPartObjects, component4.material);
				this.ToggleOEMSpoiler(true, false, carObj);
			}
			else
			{
				this.AssembleSpoiler(component3._defaultGameObject, bodyPartObjects5);
				foreach (GameObject gameObject3 in bodyPartObjects5)
				{
					global::UnityEngine.Object.DestroyImmediate(gameObject3);
				}
				this.ChangeSpoilerMaterial(carObj, bodyPartObjects, component4.material);
				this.ToggleOEMSpoiler(false, true, carObj);
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM:
		{
			for (int k = 0; k < bodyPartObjects2.Count; k++)
			{
				if (component3 != null)
				{
					this.AssembleRim(component3._defaultGameObject, bodyPartObjects2[k]);
					global::UnityEngine.Object.Destroy(bodyPartObjects2[k]);
				}
			}
			for (int l = 0; l < bodyPartObjects3.Count; l++)
			{
				if (component3 != null)
				{
					this.AssembleRim(component3._blurGameObject, bodyPartObjects3[l]);
					global::UnityEngine.Object.Destroy(bodyPartObjects3[l]);
				}
			}
			this.AdjustFrontRimSize(carObj, this.GetWheelPartSize(component3._defaultGameObject.name));
			this.AdjustRearRimSize(carObj, this.GetWheelPartSize(component3._defaultGameObject.name));
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.RIM_MATERIAL:
			foreach (GameObject gameObject4 in bodyPartObjects2)
			{
				MeshRenderer[] componentsInChildren = gameObject4.GetComponentsInChildren<MeshRenderer>();
				foreach (MeshRenderer meshRenderer in componentsInChildren)
				{
					meshRenderer.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.RIM_MATERIAL)._defaultMaterial;
					if ((envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE) && meshRenderer.sharedMaterial.name.Contains("rim"))
					{
						switch (envType)
						{
						case CarDB.ENVIRONMENT_TYPE.CITY:
						case CarDB.ENVIRONMENT_TYPE.AIRPORT:
						{
							Material material5 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer.sharedMaterial.name + "_city");
							if (material5 != null)
							{
								meshRenderer.sharedMaterial = material5;
							}
							else
							{
								meshRenderer.sharedMaterial.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_City_v15_WorldRot");
							}
							break;
						}
						case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
						{
							Material material5 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer.sharedMaterial.name + "_warehouse");
							if (material5 != null)
							{
								meshRenderer.sharedMaterial = material5;
							}
							else
							{
								meshRenderer.sharedMaterial.shader = Shader.Find("EBG/CarPaint/EBG_CarPaint_Warehouse_v15_WorldRot");
							}
							break;
						}
						}
					}
				}
			}
			foreach (GameObject gameObject5 in bodyPartObjects3)
			{
				MeshRenderer[] componentsInChildren2 = gameObject5.GetComponentsInChildren<MeshRenderer>();
				foreach (MeshRenderer meshRenderer2 in componentsInChildren2)
				{
					meshRenderer2.material = component.GetMaterial(CarMaterial.CAR_MATERIAL_TYPE.RIM_MATERIAL)._blurMaterial;
					if ((envType == CarDB.ENVIRONMENT_TYPE.CITY || envType == CarDB.ENVIRONMENT_TYPE.AIRPORT || envType == CarDB.ENVIRONMENT_TYPE.WAREHOUSE) && meshRenderer2.sharedMaterial.name.Contains("blur"))
					{
						switch (envType)
						{
						case CarDB.ENVIRONMENT_TYPE.CITY:
						case CarDB.ENVIRONMENT_TYPE.AIRPORT:
						{
							Material material6 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer2.sharedMaterial.name + "_city");
							if (material6 != null)
							{
								meshRenderer2.sharedMaterial = material6;
							}
							break;
						}
						case CarDB.ENVIRONMENT_TYPE.WAREHOUSE:
						{
							Material material6 = Assets.Load<Material>("Bundles/cars/env_swap/rim/" + meshRenderer2.sharedMaterial.name + "_warehouse");
							if (material6 != null)
							{
								meshRenderer2.sharedMaterial = material6;
							}
							break;
						}
						}
					}
				}
			}
			break;
		}
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0001A510 File Offset: 0x00018710
	private void ToggleOEMSpoiler(bool enableSpoiler, bool enableSpoilerBase, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		foreach (object obj in bodyPartObjects[0].transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("_spoiler_base"))
			{
				transform.gameObject.GetComponent<MeshRenderer>().enabled = enableSpoilerBase;
			}
			else if (transform.name.Contains("_spoiler_"))
			{
				transform.gameObject.GetComponent<MeshRenderer>().enabled = enableSpoiler;
			}
		}
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0001A5CC File Offset: 0x000187CC
	private void ChangeSpoilerMaterial(GameObject carObj, List<GameObject> bodyParts, Material material)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
		if (bodyPartObjects != null && bodyPartObjects.Count != 0)
		{
			MeshRenderer component = bodyPartObjects[0].GetComponent<MeshRenderer>();
			Material[] sharedMaterials = component.sharedMaterials;
			bool flag = false;
			for (int i = 0; i < sharedMaterials.Length; i++)
			{
				if (sharedMaterials[i].name.StartsWith("carpaint_"))
				{
					sharedMaterials[i] = material;
					flag = true;
				}
			}
			if (flag)
			{
				component.materials = sharedMaterials;
			}
		}
		foreach (object obj in bodyParts[0].transform)
		{
			Transform transform = (Transform)obj;
			if (transform.name.Contains("_spoiler_") && !transform.name.Contains("_spoiler_base"))
			{
				Material[] materials = transform.gameObject.GetComponent<MeshRenderer>().materials;
				foreach (Material material2 in materials)
				{
					if (material2.name.StartsWith("carpaint_"))
					{
						transform.gameObject.GetComponent<MeshRenderer>().material = material;
						break;
					}
				}
			}
		}
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0001A73C File Offset: 0x0001893C
	private void AssembleRim(GameObject newRimGameObject, GameObject oldRimGameObject)
	{
		CarDB.PART_CATEGORY category = oldRimGameObject.GetComponent<CarPartCategory>().Category;
		CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(category);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(newRimGameObject) as GameObject;
		gameObject.transform.parent = oldRimGameObject.transform.parent;
		gameObject.transform.localPosition = oldRimGameObject.transform.localPosition;
		gameObject.transform.localRotation = oldRimGameObject.transform.localRotation;
		gameObject.transform.localScale = oldRimGameObject.transform.localScale;
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = category;
		if (carPartCategory.Category == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || carPartCategory.Category == CarDB.PART_CATEGORY.RIM_BLUR_REAR)
		{
			MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer in componentsInChildren)
			{
				meshRenderer.enabled = false;
			}
		}
		if (modelAttribute != null && modelAttribute._assetPrefab != null)
		{
			modelAttribute._assetPrefab = newRimGameObject;
		}
	}

	// Token: 0x060001D0 RID: 464 RVA: 0x0001A84C File Offset: 0x00018A4C
	private void AssembleSpoiler(GameObject newSpoilerGameObject, List<GameObject> oldSpoilerPart)
	{
		GameObject attributeParent = this._carModelAttributes.GetAttributeParent(CarDB.PART_CATEGORY.SPOILER);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(newSpoilerGameObject) as GameObject;
		gameObject.transform.position = attributeParent.transform.position;
		gameObject.transform.localScale = attributeParent.transform.localScale;
		gameObject.transform.rotation = attributeParent.transform.rotation;
		gameObject.transform.parent = attributeParent.transform;
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = CarDB.PART_CATEGORY.SPOILER;
		CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(carPartCategory.Category);
		modelAttribute._assetPrefab = newSpoilerGameObject;
	}

	// Token: 0x060001D1 RID: 465 RVA: 0x0000356E File Offset: 0x0000176E
	private void AdjustFrontRimSize(GameObject carObj, string rimSize = "")
	{
		this.AdjustRimSize(carObj, rimSize, CarDB.PART_CATEGORY.RIM_FRONT, CarDB.PART_CATEGORY.RIM_BLUR_FRONT, CarDB.PART_CATEGORY.TIRE_FRONT);
	}

	// Token: 0x060001D2 RID: 466 RVA: 0x0000357C File Offset: 0x0000177C
	private void AdjustRearRimSize(GameObject carObj, string rimSize = "")
	{
		this.AdjustRimSize(carObj, rimSize, CarDB.PART_CATEGORY.RIM_REAR, CarDB.PART_CATEGORY.RIM_BLUR_REAR, CarDB.PART_CATEGORY.TIRE_REAR);
	}

	// Token: 0x060001D3 RID: 467 RVA: 0x0001A8F8 File Offset: 0x00018AF8
	private void AdjustRimSize(GameObject carObj, string rimSize, CarDB.PART_CATEGORY rimCategory, CarDB.PART_CATEGORY rimBlurCategory, CarDB.PART_CATEGORY tireCategory)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(rimCategory, carObj);
		List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(rimBlurCategory, carObj);
		List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(tireCategory, carObj);
		if (bodyPartObjects3.Count == 0 || bodyPartObjects.Count == 0 || bodyPartObjects2.Count == 0)
		{
			return;
		}
		string wheelPartSize = this.GetWheelPartSize(bodyPartObjects3[0].name);
		if (rimSize.Equals(string.Empty))
		{
			rimSize = this.GetWheelPartSize(bodyPartObjects[0].name);
		}
		if (wheelPartSize.Equals(string.Empty))
		{
			global::UnityEngine.Debug.LogError("Tire size couldn't be found in tire name: " + bodyPartObjects3[0].name);
			return;
		}
		if (rimSize.Equals(string.Empty))
		{
			global::UnityEngine.Debug.LogError("Rim size couldn't be found in rim name: " + bodyPartObjects[0].name);
			return;
		}
		float num = (float)Convert.ToInt16(wheelPartSize) / (float)Convert.ToInt16(rimSize);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			gameObject.transform.localScale = new Vector3(1f, num, num);
		}
		foreach (GameObject gameObject2 in bodyPartObjects2)
		{
			gameObject2.transform.localScale = new Vector3(1f, num, num);
		}
	}

	// Token: 0x060001D4 RID: 468 RVA: 0x0000358C File Offset: 0x0000178C
	private string GetWheelPartSize(string rimGameObjectName)
	{
		return rimGameObjectName.Substring(rimGameObjectName.LastIndexOf("_a") - 2, 2);
	}

	// Token: 0x060001D5 RID: 469 RVA: 0x0001AA9C File Offset: 0x00018C9C
	public void ResetWheelRotation(GameObject carObj)
	{
		Util.GetObjectExactMatch(carObj, "Wheel_FR").transform.localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RR").transform.localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_FR").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RR").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_FL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		Util.GetObjectExactMatch(carObj, "Wheel_RL").transform.localEulerAngles = new Vector3(0f, 180f, 0f);
		Util.GetObjectExactMatch(carObj, "Wheel_FL").transform.GetChild(0).localEulerAngles = Vector3.zero;
		Util.GetObjectExactMatch(carObj, "Wheel_RL").transform.GetChild(0).localEulerAngles = Vector3.zero;
	}

	// Token: 0x060001D6 RID: 470 RVA: 0x0001ABB0 File Offset: 0x00018DB0
	public void DisassembleVisualUpgrade(CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, carObj);
		MeshRenderer component = bodyPartObjects[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshRenderer component2 = bodyPartObjects[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		switch (visualUpgradeCategory)
		{
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_BODY:
			component.material.SetTexture("_MainTex", this._alphaTexture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.DECAL_HOOD:
			component2.material.SetTexture("_MainTex", this._alphaTexture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.VINYL:
			component.material.SetTexture("_DecalTex", this._alphaTexture);
			component2.material.SetTexture("_DecalTex", this._alphaTexture);
			break;
		case CarDB.VISUAL_UPGRADE_CATEGORY.UNDERGLOW:
		{
			List<GameObject> bodyPartObjects2 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.UNDERGLOW, carObj);
			for (int i = 0; i < bodyPartObjects2.Count; i++)
			{
				bodyPartObjects2[i].gameObject.GetComponent<MeshRenderer>().material.SetTexture("_MainTex", this._alphaTexture);
			}
			break;
		}
		case CarDB.VISUAL_UPGRADE_CATEGORY.SPOILER:
		{
			List<GameObject> bodyPartObjects3 = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.SPOILER, carObj);
			foreach (GameObject gameObject in bodyPartObjects3)
			{
				global::UnityEngine.Object.Destroy(gameObject);
			}
			this.ToggleOEMSpoiler(false, false, carObj);
			break;
		}
		}
	}

	// Token: 0x060001D7 RID: 471 RVA: 0x0001AD40 File Offset: 0x00018F40
	public static void GetBodyPartObjects(List<GameObject> foundParts, CarDB.PART_CATEGORY partCategory, GameObject carObj)
	{
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(partCategory, carObj);
		foreach (GameObject gameObject in bodyPartObjects)
		{
			foundParts.Add(gameObject);
		}
	}

	// Token: 0x060001D8 RID: 472 RVA: 0x0001ADA0 File Offset: 0x00018FA0
	public static List<GameObject> GetBodyPartObjects(CarDB.PART_CATEGORY partCategory, GameObject carObj)
	{
		List<GameObject> list = new List<GameObject>();
		CarPartCategory[] componentsInChildren = carObj.GetComponentsInChildren<CarPartCategory>();
		foreach (CarPartCategory carPartCategory in componentsInChildren)
		{
			if (carPartCategory.Category == partCategory)
			{
				list.Add(carPartCategory.gameObject);
			}
		}
		return list;
	}

	// Token: 0x060001D9 RID: 473 RVA: 0x0001ADF4 File Offset: 0x00018FF4
	private void AssembleCar()
	{
		if (this._carModelAttributes == null)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.PART_CATEGORY)))
		{
			CarDB.PART_CATEGORY part_CATEGORY = (CarDB.PART_CATEGORY)((int)obj);
			CarModelAttributes.CarModelAttribute modelAttribute = this._carModelAttributes.GetModelAttribute(part_CATEGORY);
			if (this.IsFrontWheelPart(part_CATEGORY) || this.IsRearWheelPart(part_CATEGORY))
			{
				this.AssembleWheel(modelAttribute, part_CATEGORY);
			}
			else if (part_CATEGORY == CarDB.PART_CATEGORY.BRAKE_FRONT)
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_FL"), part_CATEGORY);
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_FR"), part_CATEGORY);
			}
			else if (part_CATEGORY == CarDB.PART_CATEGORY.BRAKE_REAR)
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_RL"), part_CATEGORY);
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform.FindChild("Brake_RR"), part_CATEGORY);
			}
			else
			{
				this.AssemblePart(modelAttribute, modelAttribute._parentObj.transform, part_CATEGORY);
			}
		}
		this.AdjustFrontRimSize(base.gameObject, string.Empty);
		this.AdjustRearRimSize(base.gameObject, string.Empty);
		this.ResetWheelRotation(base.gameObject);
	}

	// Token: 0x060001DA RID: 474 RVA: 0x0001AF70 File Offset: 0x00019170
	private void AssembleWheel(CarModelAttributes.CarModelAttribute attribute, CarDB.PART_CATEGORY partCategory)
	{
		if (attribute == null)
		{
			return;
		}
		foreach (object obj in Enum.GetValues(typeof(CarDB.BODY_PART_SIDE)))
		{
			CarDB.BODY_PART_SIDE body_PART_SIDE = (CarDB.BODY_PART_SIDE)((int)obj);
			if (!this.IsRearWheelPart(partCategory) || (body_PART_SIDE != CarDB.BODY_PART_SIDE.FR && body_PART_SIDE != CarDB.BODY_PART_SIDE.FL))
			{
				if (!this.IsRearWheelPart(partCategory) || (this.PartExist(partCategory) && !(attribute._assetPrefab == null)) || (body_PART_SIDE != CarDB.BODY_PART_SIDE.RL && body_PART_SIDE != CarDB.BODY_PART_SIDE.RR))
				{
					if (this.IsFrontWheelPart(partCategory) && (body_PART_SIDE == CarDB.BODY_PART_SIDE.RL || body_PART_SIDE == CarDB.BODY_PART_SIDE.RR))
					{
						if (partCategory != CarDB.PART_CATEGORY.RIM_FRONT)
						{
							if (partCategory != CarDB.PART_CATEGORY.RIM_BLUR_FRONT)
							{
								if (partCategory == CarDB.PART_CATEGORY.TIRE_FRONT)
								{
									if (this.PartExist(CarDB.PART_CATEGORY.TIRE_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.TIRE_REAR)._assetPrefab != null)
									{
										continue;
									}
								}
							}
							else if (this.PartExist(CarDB.PART_CATEGORY.RIM_BLUR_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.RIM_BLUR_REAR)._assetPrefab != null)
							{
								continue;
							}
						}
						else if (this.PartExist(CarDB.PART_CATEGORY.RIM_REAR) && this._carModelAttributes.GetModelAttribute(CarDB.PART_CATEGORY.RIM_REAR)._assetPrefab != null)
						{
							continue;
						}
					}
					CarDB.PART_CATEGORY part_CATEGORY = partCategory;
					if (this.IsFrontWheelPart(partCategory) && (body_PART_SIDE == CarDB.BODY_PART_SIDE.RL || body_PART_SIDE == CarDB.BODY_PART_SIDE.RR))
					{
						part_CATEGORY = this.GetRearMatchingCategory(partCategory);
					}
					GameObject objectExactMatch = Util.GetObjectExactMatch(attribute._parentObj, "Wheel_" + body_PART_SIDE.ToString() + "_a");
					GameObject gameObject = this.AssemblePart(attribute, objectExactMatch.transform, part_CATEGORY);
					if (part_CATEGORY == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || part_CATEGORY == CarDB.PART_CATEGORY.RIM_BLUR_REAR)
					{
						MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
						if (component != null)
						{
							component.enabled = false;
						}
					}
				}
			}
		}
	}

	// Token: 0x060001DB RID: 475 RVA: 0x0001B1A4 File Offset: 0x000193A4
	private CarDB.PART_CATEGORY GetRearMatchingCategory(CarDB.PART_CATEGORY frontCategory)
	{
		if (frontCategory == CarDB.PART_CATEGORY.RIM_FRONT)
		{
			return CarDB.PART_CATEGORY.RIM_REAR;
		}
		if (frontCategory == CarDB.PART_CATEGORY.RIM_BLUR_FRONT)
		{
			return CarDB.PART_CATEGORY.RIM_BLUR_REAR;
		}
		if (frontCategory != CarDB.PART_CATEGORY.TIRE_FRONT)
		{
			return frontCategory;
		}
		return CarDB.PART_CATEGORY.TIRE_REAR;
	}

	// Token: 0x060001DC RID: 476 RVA: 0x000035A2 File Offset: 0x000017A2
	private bool PartExist(CarDB.PART_CATEGORY partCategory)
	{
		return !(this._carModelAttributes == null) && this._carModelAttributes.GetModelAttribute(partCategory) != null;
	}

	// Token: 0x060001DD RID: 477 RVA: 0x000035C9 File Offset: 0x000017C9
	private bool IsFrontWheelPart(CarDB.PART_CATEGORY partCategory)
	{
		return partCategory == CarDB.PART_CATEGORY.RIM_FRONT || partCategory == CarDB.PART_CATEGORY.RIM_BLUR_FRONT || partCategory == CarDB.PART_CATEGORY.TIRE_FRONT;
	}

	// Token: 0x060001DE RID: 478 RVA: 0x000035E1 File Offset: 0x000017E1
	private bool IsRearWheelPart(CarDB.PART_CATEGORY partCategory)
	{
		return partCategory == CarDB.PART_CATEGORY.RIM_REAR || partCategory == CarDB.PART_CATEGORY.RIM_BLUR_REAR || partCategory == CarDB.PART_CATEGORY.TIRE_REAR;
	}

	// Token: 0x060001DF RID: 479 RVA: 0x0001B1D8 File Offset: 0x000193D8
	private GameObject AssemblePart(CarModelAttributes.CarModelAttribute attribute, Transform parentTransform, CarDB.PART_CATEGORY category)
	{
		if (attribute._assetPrefab == null)
		{
			return null;
		}
		GameObject gameObject = global::UnityEngine.Object.Instantiate(attribute._assetPrefab) as GameObject;
		gameObject.transform.parent = parentTransform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localEulerAngles = Vector3.zero;
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		CarPartCategory carPartCategory = gameObject.AddComponent("CarPartCategory") as CarPartCategory;
		carPartCategory.Category = category;
		this._addedParts.Add(gameObject);
		return gameObject;
	}

	// Token: 0x060001E0 RID: 480 RVA: 0x00002A75 File Offset: 0x00000C75
	public void DebugAssembleCar()
	{
	}

	// Token: 0x060001E1 RID: 481 RVA: 0x00002A75 File Offset: 0x00000C75
	public void DebugDisassembleCar()
	{
	}

	// Token: 0x040001BF RID: 447
	private const string ALPHA_TEXTURE_PATH = "Misc/alpha";

	// Token: 0x040001C0 RID: 448
	private CarModelAttributes _carModelAttributes;

	// Token: 0x040001C1 RID: 449
	private List<GameObject> _addedParts = new List<GameObject>();

	// Token: 0x040001C2 RID: 450
	private Texture2D _alphaTexture;

	// Token: 0x040001C3 RID: 451
	private string CarName;

	// Token: 0x02000046 RID: 70
	public enum DECAL_TYPE
	{
		// Token: 0x040001C5 RID: 453
		BODY,
		// Token: 0x040001C6 RID: 454
		HOOD
	}
}
