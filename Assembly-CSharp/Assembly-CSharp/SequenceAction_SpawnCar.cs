using System;
using System.Collections;
using System.IO;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;
using UnityEngine;

// Token: 0x020000E5 RID: 229
[MenuItem(Path = "Actions/Spawn Car")]
public class SequenceAction_SpawnCar : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600055C RID: 1372 RVA: 0x0002C898 File Offset: 0x0002AA98
	[Entry]
	public virtual void Spawn()
	{
		CarDB.Recipe recipe = new CarDB.Recipe();
		global::UnityEngine.Object prefab = this.GetPrefab(ref recipe);
		if (prefab == null)
		{
			this.Finished.Invoke();
			return;
		}
		if (prefab.name == "NullAICar")
		{
			this.Spawned.Value = (GameObject)prefab;
			this.Finished.Invoke();
			return;
		}
		GameObject gameObject = GameObject.Find(this.locatorTarget);
		if (gameObject == null)
		{
			gameObject = new GameObject(this.locatorTarget);
		}
		if (gameObject != null)
		{
			GameObject gameObject2 = global::UnityEngine.Object.Instantiate(prefab, gameObject.transform.position + new Vector3(this.X, this.Y, this.Z), gameObject.transform.rotation) as GameObject;
			gameObject2.hideFlags = HideFlags.DontSave;
			gameObject2.transform.parent = gameObject.transform;
			CarEngine component = gameObject2.GetComponent<CarEngine>();
			if (!string.IsNullOrEmpty(recipe.PrestigeCar))
			{
				gameObject2.GetComponent<CarEngineUpgrade>().LoadPrestigeUpgrade(recipe);
			}
			else
			{
				component.SetupEngineUpgrades(recipe, false);
			}
			component.SetEliteModifiers(recipe);
			this.Spawned.Value = gameObject2;
			CarDB.ENVIRONMENT_TYPE environment_TYPE = CarDB.ENVIRONMENT_TYPE.GARAGE;
			if (!this._useGarageMaterial)
			{
				RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
				switch (raceDB.RaceType)
				{
				case RaceDB.RACE_TYPE.DRAG:
				case RaceDB.RACE_TYPE.DRIFT:
				case RaceDB.RACE_TYPE.HEIST:
					environment_TYPE = ((!raceDB.trackCode.StartsWith("SRW00")) ? CarDB.ENVIRONMENT_TYPE.CITY : CarDB.ENVIRONMENT_TYPE.AIRPORT);
					break;
				case RaceDB.RACE_TYPE.WAREHOUSE:
					environment_TYPE = CarDB.ENVIRONMENT_TYPE.WAREHOUSE;
					break;
				case RaceDB.RACE_TYPE.LAP:
				case RaceDB.RACE_TYPE.SPEED_TRAP:
				case RaceDB.RACE_TYPE.DRIFT_LAP:
					environment_TYPE = CarDB.ENVIRONMENT_TYPE.AIRPORT;
					break;
				}
			}
			gameObject2.GetComponent<CarCreator>().BuildVisualUpgrade(recipe, environment_TYPE, this._playerType == 1);
			if (this._playerType != 1)
			{
				RaceManager.Instance.PlayerCarGameObject = gameObject2;
				gameObject2.transform.FindChild("Collider").tag = "Player";
			}
			else
			{
				RevEngineModel component2 = gameObject2.GetComponent<RevEngineModel>();
				if (component2 != null)
				{
					component2.isAICar = true;
				}
				RaceManager.Instance.AiCarGameObject = gameObject2;
				gameObject2.transform.FindChild("Collider").tag = "AI";
			}
			this.SetDriftPivot(gameObject2);
			if (environment_TYPE == CarDB.ENVIRONMENT_TYPE.GARAGE)
			{
				component.TurnFrontWheels(Tuning.Instance.GarageFrontWheelAngle);
			}
			else
			{
				this.RepositionCar(component.gameObject);
			}
		}
		else
		{
			global::EB.Debug.LogError("Cannot find a suitable locator for spawning Object " + prefab.name, new object[0]);
		}
		GameObject gameObject3 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "Model");
		GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject3.transform.root.gameObject, "Collider");
		objectExactMatch.transform.parent = gameObject3.transform;
		GameObject gameObject4 = GameObject.Find("LOCATOR_PLAYER");
		Animation animation = GameObject.Find("LOCATOR_PLAYER").transform.GetComponent<Animation>();
		if (this._playerType == 1)
		{
			gameObject4 = GameObject.Find("LOCATOR_AI");
			animation = GameObject.Find("LOCATOR_AI").transform.GetComponent<Animation>();
			gameObject3 = Util.GetObjectExactMatch(GameObject.Find("LOCATOR_AI"), "Model");
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject4, "DriftPivot");
		GameObject gameObject5 = new GameObject("AnimNode");
		gameObject5.transform.parent = objectExactMatch2.transform;
		gameObject5.transform.localEulerAngles = Vector3.zero;
		gameObject5.transform.localScale = Vector3.one;
		gameObject5.transform.localPosition = Vector3.zero;
		gameObject3.transform.parent = gameObject5.transform;
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject4, "Wheels");
		if (animation != null && gameObject3 != null && objectExactMatch2 != null && objectExactMatch3 != null)
		{
			gameObject3.AddComponent<Animation>();
			gameObject3.animation.playAutomatically = false;
			gameObject5.AddComponent<Animation>();
			gameObject5.animation.playAutomatically = false;
			objectExactMatch3.AddComponent<Animation>();
			objectExactMatch3.animation.playAutomatically = false;
			global::UnityEngine.Debug.Log("Total Animations To Add: " + animation.GetClipCount());
			foreach (object obj in animation)
			{
				AnimationState animationState = (AnimationState)obj;
				global::UnityEngine.Debug.Log("Adding animation: " + animationState.name);
				if (animationState.name.Contains("wheels"))
				{
					objectExactMatch3.animation.AddClip(animationState.clip, animationState.clip.name);
				}
				else
				{
					gameObject5.animation.AddClip(animationState.clip, animationState.clip.name);
					gameObject3.animation.AddClip(animationState.clip, animationState.clip.name);
				}
			}
		}
		this.Finished.Invoke();
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x0002CDD8 File Offset: 0x0002AFD8
	private void RepositionCar(GameObject car)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(car.transform.root.gameObject, "Collider");
		if (objectExactMatch != null)
		{
			car.transform.root.transform.Translate(new Vector3(0f, 0f, -(objectExactMatch.transform.localScale.z - 4.23f) * 0.5f));
		}
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x0002CE50 File Offset: 0x0002B050
	private void SetDriftPivot(GameObject playerCar)
	{
		GameObject gameObject = new GameObject("DriftPivot");
		gameObject.transform.parent = playerCar.transform;
		gameObject.transform.localEulerAngles = Vector3.zero;
		GameObject objectExactMatch = Util.GetObjectExactMatch(playerCar.gameObject, "Wheel_FL");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(playerCar.gameObject, "Wheel_FR");
		gameObject.transform.position = (objectExactMatch.transform.position + objectExactMatch2.transform.position) * 0.5f;
		Transform transform = playerCar.transform.FindChild("Model");
		transform.transform.parent = gameObject.transform;
		playerCar.transform.root.GetComponentInChildren<CarEngine>().SetDriftPivot();
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x0002CF14 File Offset: 0x0002B114
	private global::UnityEngine.Object GetPrefab(ref CarDB.Recipe recipe)
	{
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (this._playerType != 1)
		{
			if (raceDB == null || raceDB.PlayerCarType == RaceDB.CAR_TYPE.NONE || this.ForceSpawnPlayerCarFromProfile)
			{
				recipe = Profile.Instance.Recipe;
			}
			else if (RaceManager.Instance.PlayerCarRecipe != null)
			{
				recipe = RaceManager.Instance.PlayerCarRecipe;
			}
			else
			{
				switch (raceDB.PlayerCarType)
				{
				case RaceDB.CAR_TYPE.SPECIFIED:
					recipe = CarDB.GetRecipeForQuarterMile(raceDB.playerCarPrefabName, raceDB.playerTargetTime, raceDB.playerTargetTime - 0.1f, raceDB.playerTargetTime + 0.1f);
					goto IL_054D;
				case RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS:
					recipe = CarDB.GetRandomRecipeForQuarterMile(raceDB.PlayerCarClass, raceDB.playerTargetTime, raceDB.playerTargetTime - 0.1f, raceDB.playerTargetTime + 0.1f);
					goto IL_054D;
				case RaceDB.CAR_TYPE.RANDOM:
				{
					recipe = CarDB.GetRandomRecipe();
					string text = string.Empty;
					foreach (object obj in Enum.GetValues(typeof(CarDB.ENGINE_UPGRADE_CATEGORY)))
					{
						CarDB.ENGINE_UPGRADE_CATEGORY engine_UPGRADE_CATEGORY = (CarDB.ENGINE_UPGRADE_CATEGORY)((int)obj);
						recipe.SetUpgrade(engine_UPGRADE_CATEGORY, Tuning.Instance.RandomPlayerEngineUpgrade);
						text = text + Tuning.Instance.RandomPlayerEngineUpgrade + ",";
					}
					text = text.TrimEnd(new char[] { ',' });
					recipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData(Path.GetFileNameWithoutExtension(recipe.PrefabPath), text).quarterMile;
					goto IL_054D;
				}
				}
				global::UnityEngine.Debug.LogError("Player Car Type in RaceDB isn't supported: " + raceDB.PlayerCarType);
				IL_054D:
				recipe.SetVisualUpgradeFromVUString(this.GetVisualUpgradeString(recipe.Name, raceDB.playerVisual));
			}
			RaceManager.Instance.PlayerCarRecipe = recipe;
			return Assets.Load(recipe.PrefabPath);
		}
		if (raceDB.RaceType == RaceDB.RACE_TYPE.HEIST || raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE || raceDB.RaceType == RaceDB.RACE_TYPE.LAP || raceDB.RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			return new GameObject("NullAICar");
		}
		RaceManager.Instance.IsOnlineOpponent = false;
		if (raceDB.raceMode == RaceDB.RACE_MODE.ONLINE && CarManager.Instance.OnlinePlayerRecord != null && CarManager.Instance.OnlinePlayerRecord.recipe != null)
		{
			recipe = CarManager.Instance.OnlinePlayerRecord.recipe;
			RaceManager.Instance.IsOnlineOpponent = true;
			global::UnityEngine.Debug.Log("Found recipe " + recipe.Name + ", prefab path is " + recipe.PrefabPath);
		}
		else if (RaceManager.Instance.AiCarRecipe != null)
		{
			recipe = RaceManager.Instance.AiCarRecipe;
		}
		else
		{
			switch (raceDB.AiCarType)
			{
			case RaceDB.CAR_TYPE.SPECIFIED:
				recipe = CarDB.GetRecipeForQuarterMile(raceDB.AiCarPrefabName, raceDB.aiTargetTime, raceDB.aiTargetTime - 0.1f, raceDB.aiTargetTime + 0.1f);
				break;
			case RaceDB.CAR_TYPE.RANDOM_MATCHING_CLASS:
				if (CarDB.TotalVisibleCars(raceDB.AiCarClass) > Tuning.Instance.UseRandomPrestigeTotalCar)
				{
					recipe = CarDB.GetRandomRecipeForQuarterMile(raceDB.AiCarClass, raceDB.aiTargetTime, raceDB.aiTargetTime - 0.1f, raceDB.aiTargetTime + 0.1f);
				}
				else
				{
					recipe = CarDB.GetRandomPrestigeRecipeForQuarterMile(raceDB.AiCarClass, raceDB.aiTargetTime, raceDB.aiTargetTime - 0.1f, raceDB.aiTargetTime + 0.1f);
				}
				break;
			case RaceDB.CAR_TYPE.RANDOM_MATCHING_PLAYER_CLASS:
			{
				float num = RaceManager.Instance.PlayerCarRecipe.quartermile;
				if (raceDB.raceMode == RaceDB.RACE_MODE.DAILY)
				{
					num += Tuning.Instance.DailyRaceAIAddedQMileTime;
				}
				if (CarDB.TotalVisibleCars(RaceManager.Instance.PlayerCarRecipe.CarClass) > Tuning.Instance.UseRandomPrestigeTotalCar)
				{
					recipe = CarDB.GetRandomRecipeForQuarterMile(RaceManager.Instance.PlayerCarRecipe.CarClass, num, num - 0.1f, num + 0.1f);
				}
				else
				{
					recipe = CarDB.GetRandomPrestigeRecipeForQuarterMile(RaceManager.Instance.PlayerCarRecipe.CarClass, num, num - 0.1f, num + 0.1f);
				}
				break;
			}
			case RaceDB.CAR_TYPE.RANDOM:
				recipe = CarDB.GetRandomRecipeForQuarterMile(raceDB.aiTargetTime, raceDB.aiTargetTime - 0.1f, raceDB.aiTargetTime + 0.1f);
				break;
			}
			recipe.SetVisualUpgradeFromVUString(this.GetVisualUpgradeString(recipe.Name, raceDB.aiVisual));
		}
		if (!DebugSettings.AICarPath.Equals(string.Empty))
		{
			global::UnityEngine.Debug.Log("overriding recipe! using " + DebugSettings.AICarPath);
			recipe = CarDB.GetRecipe(DebugSettings.AICarPath);
		}
		RaceManager.Instance.AiCarRecipe = recipe;
		if (raceDB.raceMode == RaceDB.RACE_MODE.ONLINE)
		{
			User user = Hub.Instance.UserManager.GetUser(CarManager.Instance.OnlinePlayerRecord.ToHashtable() as Hashtable);
			if (user != null && user.HasName)
			{
				RaceManager.Instance.AiName = user.Name;
			}
		}
		else if (string.IsNullOrEmpty(RaceManager.Instance.AiName))
		{
			RaceManager.Instance.AiName = ((!raceDB.aiName.ToLower().Equals("random")) ? raceDB.aiName : NameDB.GetRandomNameStringID());
		}
		return Assets.Load(recipe.PrefabPath);
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x000060AB File Offset: 0x000042AB
	private string GetVisualUpgradeString(string carName, string visual)
	{
		if (visual.ToLower().Equals("random"))
		{
			return CarDB.GetRandomVisualUpgradeListForCarName(carName);
		}
		return visual;
	}

	// Token: 0x0400056E RID: 1390
	[Property]
	public string locatorTarget;

	// Token: 0x0400056F RID: 1391
	[Property(MapTo = typeof(SequenceAction_SpawnCar.PlayerType))]
	public int _playerType = 1;

	// Token: 0x04000570 RID: 1392
	[Property]
	public float X;

	// Token: 0x04000571 RID: 1393
	[Property]
	public float Y;

	// Token: 0x04000572 RID: 1394
	[Property]
	public float Z;

	// Token: 0x04000573 RID: 1395
	[Property]
	public bool _useGarageMaterial;

	// Token: 0x04000574 RID: 1396
	[Property]
	public bool ForceSpawnPlayerCarFromProfile;

	// Token: 0x04000575 RID: 1397
	[Variable(ExpectedType = typeof(GameObject), Direction = Direction.Out)]
	public Variable Spawned = Variable.Null;

	// Token: 0x04000576 RID: 1398
	[Trigger]
	public Trigger Finished = new Trigger();

	// Token: 0x020000E6 RID: 230
	private enum PlayerType
	{
		// Token: 0x04000578 RID: 1400
		LOCAL_PLAYER,
		// Token: 0x04000579 RID: 1401
		AI
	}
}
