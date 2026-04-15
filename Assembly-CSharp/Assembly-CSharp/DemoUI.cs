using System;
using System.Collections.Generic;
using System.IO;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000289 RID: 649
public class DemoUI : MonoBehaviour
{
	// Token: 0x0600104D RID: 4173 RVA: 0x00068B5C File Offset: 0x00066D5C
	public void OnTutorialOn()
	{
		if (!this.ignoreInput)
		{
			DebugMenu.DeletePlayerPrefs();
			string[] files = Directory.GetFiles(Application.persistentDataPath, "CarThumb_*");
			foreach (string text in files)
			{
				global::UnityEngine.Debug.Log("Deleting " + text);
				File.Delete(text);
			}
			DebugSettings.SkipTutorials = false;
			Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
			Setup.Instance.Logout();
			Setup.Instance.Login(false);
			this.ignoreInput = true;
		}
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x0000C4D6 File Offset: 0x0000A6D6
	private void OnLoggedIn()
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x0000C4EC File Offset: 0x0000A6EC
	public void OnTutorialOff()
	{
		if (!this.ignoreInput)
		{
			Profile.Instance.LastCompletedTutorialId = 16;
			Setup.Instance.LoadMainScene();
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x00068BE8 File Offset: 0x00066DE8
	public void OnUnlockAll()
	{
		if (!this.ignoreInput)
		{
			List<CarDB.CarMetaData> cars = CarDB.GetCars();
			foreach (CarDB.CarMetaData carMetaData in cars)
			{
				UnlocksManager.Instance.Unlock(carMetaData.name);
			}
			UnlocksManager.UnlockAll();
			Profile.Instance.AddRaceWon("e_story_09");
			Profile.Instance.AddRaceWon("d_story_09");
			Profile.Instance.AddRaceWon("c_story_09");
			Profile.Instance.AddRaceWon("b_story_09");
			Profile.Instance.AddRaceWon("a_story_09");
			Hub.Instance.WalletManager.Credit(50000, "debug");
			Profile.Instance.AddSoftCurrency(1000000);
			Profile.Instance.Save();
			Profile.Instance.LastCompletedTutorialId = 16;
			if (CarManager.Instance.OwnedCars.Count == 0)
			{
				CarManager.CarRecord record = new CarManager.CarRecord();
				CarDB.Recipe newRecipe = CarDB.GetRecipe("car_attribute_honda_civic_euro2012");
				newRecipe.quartermile = EngineUpgradeDB.GetEngineUpgradeMetaData("car_attribute_honda_civic_euro2012", CarEngineUpgrade.StockEngineUpgradeIndexString).quarterMile;
				record.recipe = newRecipe;
				CarManager.Instance.SaveCar(record, SafeAction.Wrap<bool>(this, delegate(bool success)
				{
					Profile.Instance.SetActiveRecipe(newRecipe.hash, record.carId);
				}));
				Profile.Instance.CurrentRaceId = "e_drag_ladder_01";
			}
			else
			{
				Setup.Instance.LoadMainScene();
				ScreenManager.Instance.ClosePopup();
			}
		}
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x0000C4D6 File Offset: 0x0000A6D6
	public void OnRecipeChange(CarDB.Recipe recipe)
	{
		Setup.Instance.LoadMainScene();
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x0000C519 File Offset: 0x0000A719
	public void OnDrag()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRAG);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x0000C537 File Offset: 0x0000A737
	public void OnDrift()
	{
		if (!this.ignoreInput)
		{
			this.StartRace(RaceDB.RACE_TYPE.DRIFT);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x0000C555 File Offset: 0x0000A755
	public void OnHeist1()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 1;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x0000C579 File Offset: 0x0000A779
	public void OnHeist2()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 2;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x0000C59D File Offset: 0x0000A79D
	public void OnHeist3()
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoHeistId = 3;
			this.StartRace(RaceDB.RACE_TYPE.HEIST);
			ScreenManager.Instance.ClosePopup();
		}
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x0000BE31 File Offset: 0x0000A031
	public void OnExit()
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x0000C5C1 File Offset: 0x0000A7C1
	private void StartRace(RaceDB.RACE_TYPE raceType)
	{
		if (!this.ignoreInput)
		{
			DebugSettings.DemoRaceType = (int)raceType;
			Setup.Instance.introDone = true;
			Setup.Instance.LoadMainScene();
		}
	}

	// Token: 0x04001144 RID: 4420
	private bool ignoreInput;
}
