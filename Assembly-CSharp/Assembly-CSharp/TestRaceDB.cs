using System;
using UnityEngine;

// Token: 0x02000011 RID: 17
public class TestRaceDB : MonoBehaviour
{
	// Token: 0x0600009E RID: 158 RVA: 0x00002A68 File Offset: 0x00000C68
	private void Start()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00012CD4 File Offset: 0x00010ED4
	public void OnGUI()
	{
		string allRaceInfoDebugString = RaceDB.GetAllRaceInfoDebugString();
		GUI.Label(new Rect(0f, 0f, 2000f, 600f), allRaceInfoDebugString);
		string text = string.Concat(new string[]
		{
			" track1:",
			RaceDB.GetRaceDB("test_race_01").trackCode,
			" track2:",
			RaceDB.GetRaceDB("test_race_02").trackCode,
			" track3:",
			RaceDB.GetRaceDB("test_race_03").trackCode,
			" track4:",
			RaceDB.GetRaceDB("test_race_04").trackCode
		});
		GUI.Label(new Rect(0f, 300f, 2000f, 600f), text);
		Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_01").trackCode);
		Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_02").trackCode);
		Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_03").trackCode);
		Debug.Log("TrackCode: " + RaceDB.GetRaceDB("test_race_04").trackCode);
	}
}
