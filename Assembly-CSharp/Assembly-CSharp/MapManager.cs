using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001A6 RID: 422
public class MapManager : MonoBehaviour
{
	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000989 RID: 2441 RVA: 0x00008C65 File Offset: 0x00006E65
	public static MapManager Instance
	{
		get
		{
			return MapManager._instance;
		}
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x00008C6C File Offset: 0x00006E6C
	private void Awake()
	{
		this._mapDB = base.GetComponent<MapDBObject>();
		MapManager._instance = this;
		this._regions = base.gameObject.GetComponentsInChildren<MapRegion>(true);
		this._panLimits = new Bounds(Vector3.zero, Vector3.one);
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x00047928 File Offset: 0x00045B28
	private void Start()
	{
		if (Application.isPlaying)
		{
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (Profile.Instance.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x00008CA7 File Offset: 0x00006EA7
	public static MapManager.Class GetRaceClassFromCarClass(CarClass.CAR_CLASS carClass)
	{
		return (MapManager.Class)(carClass + 1);
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x00008CAC File Offset: 0x00006EAC
	public static CarClass.CAR_CLASS GetCarClassFromRaceClass(MapManager.Class raceClass)
	{
		return (CarClass.CAR_CLASS)(raceClass - 1);
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x000479BC File Offset: 0x00045BBC
	public bool IsUnlocked(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return true;
		case MapManager.Class.TWO:
			return Profile.Instance.IsRaceWon("e_story_09");
		case MapManager.Class.THREE:
			return Profile.Instance.IsRaceWon("d_story_09");
		case MapManager.Class.FOUR:
			return Profile.Instance.IsRaceWon("c_story_09");
		case MapManager.Class.FIVE:
			return Profile.Instance.IsRaceWon("b_story_09");
		case MapManager.Class.SIX:
			return Profile.Instance.IsRaceWon("a_story_09");
		default:
			return false;
		}
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x00008CB1 File Offset: 0x00006EB1
	public bool IsUnlocked(CarClass.CAR_CLASS carClass)
	{
		return this.IsUnlocked(MapManager.GetRaceClassFromCarClass(carClass));
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x00047A44 File Offset: 0x00045C44
	public void ShowMap(bool show)
	{
		global::EB.Debug.Log("SHOWING MAP: " + show, new object[0]);
		global::EB.Sequence.Component.Activate(base.gameObject, "Class1Unlocked", typeof(SequenceEvent_GameEvent));
		if (this.IsUnlocked(MapManager.Class.TWO))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class2Unlocked", typeof(SequenceEvent_GameEvent));
		}
		if (this.IsUnlocked(MapManager.Class.THREE))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class3Unlocked", typeof(SequenceEvent_GameEvent));
		}
		if (this.IsUnlocked(MapManager.Class.FOUR))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class4Unlocked", typeof(SequenceEvent_GameEvent));
		}
		if (this.IsUnlocked(MapManager.Class.FIVE))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class5Unlocked", typeof(SequenceEvent_GameEvent));
		}
		if (this.IsUnlocked(MapManager.Class.SIX))
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "Class6Unlocked", typeof(SequenceEvent_GameEvent));
		}
		if (show)
		{
			foreach (Renderer renderer in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer.enabled = true;
			}
			foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
			{
				if (Profile.Instance.IsMapIDEnabled(mapInfo.mapId))
				{
					this.ShowOnMap(mapInfo.mapId);
				}
				else
				{
					this.HideOnMap(mapInfo.mapId);
				}
			}
		}
		else
		{
			foreach (Renderer renderer2 in this.MapModel.GetComponentsInChildren<Renderer>())
			{
				renderer2.enabled = false;
			}
			foreach (MapDBObject.MapInfo mapInfo2 in this._mapDB._mapInfoList)
			{
				this.HideOnMap(mapInfo2.mapId);
			}
		}
	}

	// Token: 0x06000991 RID: 2449 RVA: 0x00047C88 File Offset: 0x00045E88
	public Color GetColorFromClass(MapManager.Class theClass)
	{
		Color color = Color.white;
		switch (theClass)
		{
		case MapManager.Class.ZERO:
			color = this.ComingSoon;
			break;
		case MapManager.Class.ONE:
			color = Tuning.Instance.TierColors[0];
			break;
		case MapManager.Class.TWO:
			color = Tuning.Instance.TierColors[1];
			break;
		case MapManager.Class.THREE:
			color = Tuning.Instance.TierColors[2];
			break;
		case MapManager.Class.FOUR:
			color = Tuning.Instance.TierColors[3];
			break;
		case MapManager.Class.FIVE:
			color = Tuning.Instance.TierColors[4];
			break;
		case MapManager.Class.SIX:
			color = Tuning.Instance.TierColors[5];
			break;
		case MapManager.Class.SPECIAL:
			color = this.Special;
			break;
		}
		return color;
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000992 RID: 2450 RVA: 0x00008CBF File Offset: 0x00006EBF
	// (set) Token: 0x06000993 RID: 2451 RVA: 0x00008CC6 File Offset: 0x00006EC6
	public string SelectedMapId
	{
		get
		{
			return MapManager._selectedMapId;
		}
		set
		{
			MapManager._selectedMapId = value;
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000994 RID: 2452 RVA: 0x00008CCE File Offset: 0x00006ECE
	public MapDBObject MapDB
	{
		get
		{
			return this._mapDB;
		}
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x00047D84 File Offset: 0x00045F84
	public MapElement FindChild(string mapid)
	{
		MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapid);
		if (mapInfo == null)
		{
			return null;
		}
		return mapInfo.mapElement.GetComponent<MapElement>();
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x00008CD6 File Offset: 0x00006ED6
	public void ShowOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		if (Profile.Instance.IsMapIDEnabled(mapId))
		{
			MapManager._instance.BroadcastMessage("EnableMapElement", mapId);
		}
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x00008D13 File Offset: 0x00006F13
	public void HideOnMap(string mapId)
	{
		global::EB.Debug.LogIf(MapManager._instance == null, "MapManager called from static before _this is set in Awake", new object[0]);
		MapManager._instance.BroadcastMessage("DisableMapElement", mapId, SendMessageOptions.DontRequireReceiver);
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06000998 RID: 2456 RVA: 0x00008D41 File Offset: 0x00006F41
	public MapDBObject.MapInfo SelectedMapInfo
	{
		get
		{
			if (string.IsNullOrEmpty(MapManager._selectedMapId))
			{
				return null;
			}
			return this._mapDB.GetMapInfo(MapManager._selectedMapId);
		}
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x00047DB4 File Offset: 0x00045FB4
	public void LerpRegionColors(bool zoomingOut, float time)
	{
		foreach (MapRegion mapRegion in this._regions)
		{
			mapRegion.LerpColor(zoomingOut, time);
		}
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x00047DE8 File Offset: 0x00045FE8
	public bool IsMapIDComplete(string mapID)
	{
		if (RaceDB.GetRaceMode(mapID) == RaceDB.RACE_MODE.LADDER)
		{
			if (string.IsNullOrEmpty(mapID))
			{
				return false;
			}
			MapDBObject.MapInfo mapInfo = this._mapDB.GetMapInfo(mapID);
			if (mapInfo != null && mapInfo.raceIDList.Count > 0)
			{
				string text = mapInfo.raceIDList[mapInfo.raceIDList.Count - 1];
				if (Profile.Instance.IsRaceWon(text))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x00047E60 File Offset: 0x00046060
	public void ShowIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (Profile.Instance.IsMapIDEnabled(mapInfo.mapId) && !this.IsMapIDComplete(mapInfo.mapId))
			{
				this.ShowOnMap(mapInfo.mapId);
			}
			else
			{
				this.HideOnMap(mapInfo.mapId);
			}
		}
	}

	// Token: 0x0600099C RID: 2460 RVA: 0x00047EFC File Offset: 0x000460FC
	public void HideIcons()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			this.HideOnMap(mapInfo.mapId);
		}
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x00047F60 File Offset: 0x00046160
	public static string GetClassPrefix(MapManager.Class raceClass)
	{
		switch (raceClass)
		{
		case MapManager.Class.ONE:
			return "e";
		case MapManager.Class.TWO:
			return "d";
		case MapManager.Class.THREE:
			return "c";
		case MapManager.Class.FOUR:
			return "b";
		case MapManager.Class.FIVE:
			return "a";
		case MapManager.Class.SIX:
			return "z";
		default:
			return string.Empty;
		}
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x00047FC0 File Offset: 0x000461C0
	public static string GetMapId(MapManager.Class raceClass, RaceDB.RACE_MODE raceMode, RaceDB.RACE_TYPE raceType = RaceDB.RACE_TYPE.DRAG)
	{
		switch (raceMode)
		{
		case RaceDB.RACE_MODE.LADDER:
			return MapManager.GetClassPrefix(raceClass) + "_ladder_01";
		case RaceDB.RACE_MODE.DAILY:
			return MapManager.GetClassPrefix(raceClass) + "_daily_race_01";
		case RaceDB.RACE_MODE.CHALLENGE:
			if (raceType == RaceDB.RACE_TYPE.DRAG)
			{
				return MapManager.GetClassPrefix(raceClass) + "_drag_challenge_01";
			}
			if (raceType == RaceDB.RACE_TYPE.DRIFT)
			{
				return MapManager.GetClassPrefix(raceClass) + "_drift_challenge_01";
			}
			global::EB.Debug.LogError(string.Concat(new object[] { "There is no map id for raceMode: ", raceMode, " -RaceType: ", raceType }), new object[0]);
			return null;
		case RaceDB.RACE_MODE.STORY:
			return MapManager.GetClassPrefix(raceClass) + "_story_01";
		case RaceDB.RACE_MODE.BOSS_PINK_SLIP:
			return MapManager.GetClassPrefix(raceClass) + "_boss_pink_slip_01";
		case RaceDB.RACE_MODE.ONLINE:
			return MapManager.GetClassPrefix(raceClass) + "_online_01";
		case RaceDB.RACE_MODE.RACE_WARS:
			if (raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				return MapManager.GetClassPrefix(raceClass) + "_racewars_drift";
			}
			if (raceType == RaceDB.RACE_TYPE.DRAG)
			{
				return MapManager.GetClassPrefix(raceClass) + "_racewars_drag";
			}
			global::EB.Debug.LogError(string.Concat(new object[] { "There is no map id for raceMode: ", raceMode, " -RaceType: ", raceType }), new object[0]);
			return null;
		case RaceDB.RACE_MODE.TEST_TRACK:
			return MapManager.GetClassPrefix(raceClass) + "_trial_" + raceClass;
		}
		global::EB.Debug.LogError("MapId couldn't be found for raceClass: " + raceClass.ToString(), new object[0]);
		return null;
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x00048160 File Offset: 0x00046360
	public static MapManager.Class GetClass(string mapId)
	{
		if (mapId.StartsWith("z_"))
		{
			return MapManager.Class.SIX;
		}
		if (mapId.StartsWith("a_"))
		{
			return MapManager.Class.FIVE;
		}
		if (mapId.StartsWith("b_"))
		{
			return MapManager.Class.FOUR;
		}
		if (mapId.StartsWith("c_"))
		{
			return MapManager.Class.THREE;
		}
		if (mapId.StartsWith("d_"))
		{
			return MapManager.Class.TWO;
		}
		if (mapId.StartsWith("e_"))
		{
			return MapManager.Class.ONE;
		}
		if (mapId.StartsWith("s_"))
		{
			return MapManager.Class.SPECIAL;
		}
		return MapManager.Class.ZERO;
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x000481EC File Offset: 0x000463EC
	public void CalculateMapBounds()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapDB._mapInfoList)
		{
			if (Profile.Instance.IsMapIDEnabled(mapInfo.mapId))
			{
				Bounds bounds = new Bounds(mapInfo.coordinates, Vector3.one * Tuning.Instance.MapExtentBuffer);
				this._panLimits.Encapsulate(bounds);
			}
		}
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x00008D64 File Offset: 0x00006F64
	public Bounds GetMapBounds()
	{
		return this._panLimits;
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x00048288 File Offset: 0x00046488
	public void ToggleOnlineRaceIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "online"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x000482D4 File Offset: 0x000464D4
	public void ToggleTestTrackIcons(bool enable)
	{
		foreach (GameObject gameObject in Util.GetObjects(base.gameObject, "runway"))
		{
			if (gameObject != null)
			{
				NGUITools.SetActive(gameObject, enable);
			}
		}
	}

	// Token: 0x04000A50 RID: 2640
	private static MapManager _instance;

	// Token: 0x04000A51 RID: 2641
	public GameObject MapModel;

	// Token: 0x04000A52 RID: 2642
	public Color ComingSoon;

	// Token: 0x04000A53 RID: 2643
	public Color Neutral;

	// Token: 0x04000A54 RID: 2644
	public Color Special;

	// Token: 0x04000A55 RID: 2645
	public float LockedAlpha = 0.1f;

	// Token: 0x04000A56 RID: 2646
	public float UnlockedAlpha = 0.5f;

	// Token: 0x04000A57 RID: 2647
	private MapDBObject _mapDB;

	// Token: 0x04000A58 RID: 2648
	private bool _inputEnabled = true;

	// Token: 0x04000A59 RID: 2649
	private static string _selectedMapId = string.Empty;

	// Token: 0x04000A5A RID: 2650
	private MapRegion[] _regions;

	// Token: 0x04000A5B RID: 2651
	private Bounds _panLimits;

	// Token: 0x020001A7 RID: 423
	public enum Class
	{
		// Token: 0x04000A5D RID: 2653
		ZERO,
		// Token: 0x04000A5E RID: 2654
		ONE,
		// Token: 0x04000A5F RID: 2655
		TWO,
		// Token: 0x04000A60 RID: 2656
		THREE,
		// Token: 0x04000A61 RID: 2657
		FOUR,
		// Token: 0x04000A62 RID: 2658
		FIVE,
		// Token: 0x04000A63 RID: 2659
		SIX,
		// Token: 0x04000A64 RID: 2660
		SPECIAL
	}
}
