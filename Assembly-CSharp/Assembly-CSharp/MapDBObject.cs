using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020001A2 RID: 418
public class MapDBObject : MonoBehaviour
{
	// Token: 0x06000971 RID: 2417 RVA: 0x00047410 File Offset: 0x00045610
	private void Awake()
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (mapInfo.mapId.Contains("\r"))
			{
				global::UnityEngine.Debug.LogWarning("bad character in mapId");
				mapInfo.mapId = RaceDB.SanitizeRaceId(mapInfo.mapId);
			}
		}
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x00047494 File Offset: 0x00045694
	public void RefreshMapInfo()
	{
		List<MapDBObject.MapInfo> list = new List<MapDBObject.MapInfo>(this._mapInfoList);
		this.positions.Clear();
		int count = this._mapInfoList.Count;
		for (int i = 0; i < count; i++)
		{
			this.positions.Add(this._mapInfoList[0].mapId, this._mapInfoList[0].mapElement.transform.rotation);
			this.RemoveMapInfo(this._mapInfoList[0]);
		}
		foreach (MapDBObject.MapInfo mapInfo in list)
		{
			this.AddMapInfo(mapInfo);
		}
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x00047570 File Offset: 0x00045770
	public bool AddMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		int hash = mapInfoTmp.Hash;
		if (!this.DBContainsKey(hash))
		{
			GameObject gameObject = (GameObject)Assets.Load("Map/MapElement");
			global::EB.Debug.LogIf(gameObject == null, "MapDBObject: Didnt load MapElement", new object[0]);
			GameObject gameObject2;
			if (this.positions.ContainsKey(mapInfoTmp.mapId))
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, (Quaternion)this.positions[mapInfoTmp.mapId]);
			}
			else
			{
				gameObject2 = (GameObject)global::UnityEngine.Object.Instantiate(gameObject, mapInfoTmp.coordinates, Quaternion.identity);
			}
			global::EB.Debug.LogIf(gameObject2 == null, "MapDBObject: mapElement didnt instantiate!", new object[0]);
			gameObject2.GetComponent<MapElement>()._mapId = mapInfoTmp.mapId;
			gameObject2.transform.parent = base.transform;
			gameObject2.name = mapInfoTmp.mapId;
			gameObject2.GetComponent<MapElement>().CountsForProgress = mapInfoTmp.countsForProgress;
			mapInfoTmp.mapElement = gameObject2;
			this._mapInfoList.Add(mapInfoTmp);
			this.UpdateIcon(mapInfoTmp.icon, mapInfoTmp.mapId);
			return true;
		}
		return false;
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x00047694 File Offset: 0x00045894
	public bool RemoveMapInfo(MapDBObject.MapInfo mapInfoTmp)
	{
		bool flag;
		try
		{
			int hash = mapInfoTmp.Hash;
			global::UnityEngine.Object.Destroy(this.GetMapInfoByHash(hash).mapElement);
			this._mapInfoList.Remove(mapInfoTmp);
			flag = true;
		}
		catch
		{
			global::UnityEngine.Debug.LogError("Trying to Remove MapInfo which is not in the DB");
			flag = false;
		}
		return flag;
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x000476FC File Offset: 0x000458FC
	public void UpdateIcon(GameObject icon, string mId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mId);
		global::EB.Debug.LogIf(!this.DBContainsKey(num), "Trying to update an ICON on a MapInfo which doesnt Exist!", new object[0]);
		MapDBObject.MapInfo mapInfoByHash = this.GetMapInfoByHash(num);
		global::EB.Debug.LogIf(mapInfoByHash.mapElement.transform.childCount > 1, "Map Element can have only 1 child. Do not add children manually!", new object[0]);
		foreach (object obj in mapInfoByHash.mapElement.transform)
		{
			Transform transform = (Transform)obj;
			global::UnityEngine.Object.Destroy(transform.gameObject);
		}
		if (icon == null)
		{
			icon = (GameObject)Assets.Load("Map/MapSphere");
			global::EB.Debug.LogIf(icon == null, "Couldn't find prefab for default Icon Map/MapSphere", new object[0]);
			mapInfoByHash.icon = icon;
		}
		GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(icon, mapInfoByHash.mapElement.transform.position, Quaternion.identity);
		global::EB.Debug.LogIf(gameObject == null, "Icon in MapDBObject is null", new object[0]);
		gameObject.transform.parent = mapInfoByHash.mapElement.transform;
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x00047844 File Offset: 0x00045A44
	public MapDBObject.MapInfo GetMapInfo(string mapId)
	{
		int num = MapDBObject.MapInfo.CalculateHash(mapId);
		return this.GetMapInfoByHash(num);
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x00047860 File Offset: 0x00045A60
	public MapDBObject.MapInfo GetMapInfoByHash(int hash)
	{
		foreach (MapDBObject.MapInfo mapInfo in this._mapInfoList)
		{
			if (hash == mapInfo.Hash)
			{
				return mapInfo;
			}
		}
		return null;
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x00008B31 File Offset: 0x00006D31
	public bool DBContainsKey(int hash)
	{
		return this.GetMapInfoByHash(hash) != null;
	}

	// Token: 0x04000A35 RID: 2613
	private const string _mapElementPath = "Map/MapElement";

	// Token: 0x04000A36 RID: 2614
	private Hashtable positions = new Hashtable();

	// Token: 0x04000A37 RID: 2615
	[HideInInspector]
	public List<MapDBObject.MapInfo> _mapInfoList = new List<MapDBObject.MapInfo>();

	// Token: 0x020001A3 RID: 419
	[global::EB.Serializable]
	[global::System.Serializable]
	public enum RaceType
	{
		// Token: 0x04000A39 RID: 2617
		Ladder,
		// Token: 0x04000A3A RID: 2618
		Story,
		// Token: 0x04000A3B RID: 2619
		Challenge,
		// Token: 0x04000A3C RID: 2620
		LimitedTime,
		// Token: 0x04000A3D RID: 2621
		DailyRace,
		// Token: 0x04000A3E RID: 2622
		Manufacturer,
		// Token: 0x04000A3F RID: 2623
		K_UNKNOWN,
		// Token: 0x04000A40 RID: 2624
		OnlineRace,
		// Token: 0x04000A41 RID: 2625
		NonRaceExternalLink,
		// Token: 0x04000A42 RID: 2626
		TestTrack
	}

	// Token: 0x020001A4 RID: 420
	[global::EB.Serializable]
	[global::System.Serializable]
	public class MapInfo
	{
		// Token: 0x06000979 RID: 2425 RVA: 0x00008B40 File Offset: 0x00006D40
		public MapInfo()
		{
			this.Init();
		}

		// Token: 0x0600097A RID: 2426 RVA: 0x000478CC File Offset: 0x00045ACC
		public void Init()
		{
			this.mapId = string.Empty;
			this.description = string.Empty;
			this.coordinates = Vector3.zero;
			this.raceType = MapDBObject.RaceType.K_UNKNOWN;
			this.raceIDList = new List<string>();
			this._hash = 0;
			this._unparsedRaceList = "\n";
			this.countsForProgress = true;
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00008B4E File Offset: 0x00006D4E
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = MapDBObject.MapInfo.CalculateHash(this.mapId);
				}
				return this._hash;
			}
		}

		// Token: 0x0600097C RID: 2428 RVA: 0x00008B72 File Offset: 0x00006D72
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x0600097D RID: 2429 RVA: 0x00008B7A File Offset: 0x00006D7A
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x00008B8A File Offset: 0x00006D8A
		public void ResetMapId()
		{
			this.mapId = string.Empty;
			this._hash = 0;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x00008B9E File Offset: 0x00006D9E
		public static int CalculateHash(string id)
		{
			return global::EB.Hash.StringHash(id);
		}

		// Token: 0x04000A43 RID: 2627
		public string mapId;

		// Token: 0x04000A44 RID: 2628
		public string description;

		// Token: 0x04000A45 RID: 2629
		public Vector3 coordinates;

		// Token: 0x04000A46 RID: 2630
		public GameObject icon;

		// Token: 0x04000A47 RID: 2631
		public MapDBObject.RaceType raceType;

		// Token: 0x04000A48 RID: 2632
		public List<string> raceIDList;

		// Token: 0x04000A49 RID: 2633
		public bool countsForProgress;

		// Token: 0x04000A4A RID: 2634
		public GameObject mapElement;

		// Token: 0x04000A4B RID: 2635
		[SerializeField]
		private int _hash;

		// Token: 0x04000A4C RID: 2636
		[SerializeField]
		public string _unparsedRaceList;
	}
}
