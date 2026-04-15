using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F7 RID: 247
[MenuItem(Path = "Actions/Track Generator")]
public class SequenceAction_TrackGenerator : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000595 RID: 1429 RVA: 0x0002DCC4 File Offset: 0x0002BEC4
	[Entry]
	public void GenerateTrack()
	{
		this._mainCamera = Camera.mainCamera;
		this._cameraStartPosition = this._mainCamera.transform.position;
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		foreach (string text in raceDB.trackCode.Split(new char[] { '&' }))
		{
			this._trackCodeList.Add(text);
		}
		this._heistGateTimeList = new List<float>(raceDB.heistGateTimes);
		this._startLocatorObj = GameObject.Find(this.startLocatorTarget);
		if (this._startLocatorObj == null)
		{
			this._startLocatorObj = new GameObject();
		}
		this._startTime = global::UnityEngine.Time.realtimeSinceStartup;
		this._buildTrack = true;
		this._locator = this._startLocatorObj;
		if (raceDB.RaceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/environments/blocks/Warehouse_Interior_01"), this._locator.transform.position, this._locator.transform.rotation) as GameObject;
			float num = 0f;
			foreach (string text2 in this._trackCodeList)
			{
				if (text2.Contains("WRT"))
				{
					num += 85f;
					break;
				}
				if (text2.Contains("WLT"))
				{
					num += -85f;
					break;
				}
			}
			gameObject.transform.position = this._locator.transform.TransformPoint(new Vector3(num, 0f, 168f));
		}
		this.Activate();
	}

	// Token: 0x06000596 RID: 1430 RVA: 0x0002DEA0 File Offset: 0x0002C0A0
	[Entry]
	public void DestroyTrack()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("TrackPiece");
		foreach (GameObject gameObject in array)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		this._OnTrackDestroyed.Invoke();
	}

	// Token: 0x06000597 RID: 1431 RVA: 0x0002DEE4 File Offset: 0x0002C0E4
	public override bool Update()
	{
		if (this._buildTrack && this._readyForNewTrackPiece)
		{
			if (global::UnityEngine.Time.realtimeSinceStartup > this._startTime + (float)this._index * this._waitTime)
			{
				this.BuildNextTrackPiece();
			}
		}
		else if (!this._trackComplete)
		{
			if (this._cameraProgress < 1f)
			{
				this._cameraProgress += global::UnityEngine.Time.deltaTime * 2f;
				Camera.mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._locator.transform.position.x, this._mainCamera.transform.position.y, this._locator.transform.position.z), this._cameraProgress);
			}
			else
			{
				this._readyForNewTrackPiece = true;
				this._cameraProgress = 0f;
			}
		}
		else if (this._trackComplete)
		{
			if (this._cameraProgress >= 1f)
			{
				this.FinishedBuildingTrack();
				return false;
			}
			this._cameraProgress += global::UnityEngine.Time.deltaTime;
			Camera.mainCamera.transform.position = Vector3.Lerp(this._mainCamera.transform.position, new Vector3(this._cameraStartPosition.x, this._mainCamera.transform.position.y, this._cameraStartPosition.z), this._cameraProgress);
		}
		return true;
	}

	// Token: 0x06000598 RID: 1432 RVA: 0x0002E090 File Offset: 0x0002C290
	private void BuildNextTrackPiece()
	{
		bool flag = false;
		string text = this._trackCodeList[this._index];
		GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load(TrackDB.GetTrackPrefabPath(text)), this._locator.transform.position, this._locator.transform.rotation) as GameObject;
		TrackPieceData component = gameObject.GetComponent<TrackPieceData>();
		switch (component.PieceType)
		{
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_L90:
			this._locator = gameObject.GetComponent<TJunctionDrift>()._exitLocator.gameObject;
			if (this._index + 2 < this._trackCodeList.Count && this._trackCodeList[this._index + 1].Contains("M") && (this._trackCodeList[this._index + 2].Contains("RT") || this._trackCodeList[this._index + 2].Contains("LT")))
			{
			}
			goto IL_02FD;
		case TrackPieceData.TRACK_PIECE_TYPE.TIRE_SPIKE:
		case TrackPieceData.TRACK_PIECE_TYPE.BOLLARD:
		case TrackPieceData.TRACK_PIECE_TYPE.FLIP_CAR:
		{
			global::UnityEngine.Debug.Log(component.PieceType + " TIME: " + this._heistGateTimeList[this._gateHeistList.Count]);
			GateHeist component2 = gameObject.GetComponent<GateHeist>();
			component2.TimeToBeat = this._heistGateTimeList[this._gateHeistList.Count];
			component2.DistanceFromStartLine = this._totalTrackLength + component2.GateDistance;
			this._gateHeistList.Add(component2);
			this._locator = gameObject.transform.GetChild(0).gameObject;
			goto IL_02FD;
		}
		}
		this._locator = gameObject.transform.GetChild(0).gameObject;
		if (flag)
		{
			Transform transform = gameObject.transform.FindChild("OnBlockEnter");
			if (transform != null)
			{
				transform.transform.position += -25f * transform.transform.forward;
				transform.gameObject.name = "OnBetweenDrift";
			}
		}
		else if (this._index + 1 < this._trackCodeList.Count)
		{
			string text2 = this._trackCodeList[this._index + 1];
			if (text2.Contains("LT") || text2.Contains("RT"))
			{
				Transform transform2 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform2 != null)
				{
					transform2.collider.enabled = false;
				}
			}
			else if (text2.Contains("FL"))
			{
				Transform transform3 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform3 != null)
				{
					transform3.gameObject.name = "OnHomestretch";
				}
			}
		}
		IL_02FD:
		this._totalTrackLength += component.Length;
		this._index++;
		if (this._index >= this._trackCodeList.Count)
		{
			this._trackComplete = true;
			global::UnityEngine.Debug.Log("TOTAL TRACK LENGTH: " + this._totalTrackLength);
			global::UnityEngine.Debug.Log("4 LAPS LENGTH: " + this._totalTrackLength * 4f);
		}
		this._readyForNewTrackPiece = false;
		this._cameraProgress = 0f;
	}

	// Token: 0x06000599 RID: 1433 RVA: 0x0002E424 File Offset: 0x0002C624
	private void FinishedBuildingTrack()
	{
		this._buildTrack = false;
		this._trackComplete = true;
		SequenceVariable_RaceTrack.RaceTrackInfo raceTrackInfo = new SequenceVariable_RaceTrack.RaceTrackInfo();
		raceTrackInfo._heistGateTimeList = this._heistGateTimeList;
		raceTrackInfo._totalTrackLength = this._totalTrackLength;
		this.RaceTrackInfo.Value = raceTrackInfo;
		this._playerLocator = GameObject.Find("LOCATOR_PLAYER");
		this._aiLocator = GameObject.Find("LOCATOR_AI");
		this._playerLocator.transform.parent = this._startLocatorObj.transform;
		this._playerLocator.transform.localPosition = new Vector3(2.2f, 0f, -2.1f);
		this._playerLocator.transform.parent = null;
		this._playerLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		this._aiLocator.transform.parent = this._startLocatorObj.transform;
		this._aiLocator.transform.localPosition = new Vector3(-1f, 0f, -2.1f);
		this._aiLocator.transform.parent = null;
		this._aiLocator.transform.eulerAngles = this._startLocatorObj.transform.eulerAngles;
		RaceManager.Instance.RaceTrackInfo = raceTrackInfo;
		RaceManager.Instance.GateHeistList = this._gateHeistList;
		this._OnTrackGenerated.Invoke();
	}

	// Token: 0x040005B1 RID: 1457
	private const char TRACK_INFO_DLIMITER = '&';

	// Token: 0x040005B2 RID: 1458
	[Property]
	public string startLocatorTarget;

	// Token: 0x040005B3 RID: 1459
	[Variable(ExpectedType = typeof(SequenceVariable_RaceTrack.RaceTrackInfo))]
	public Variable RaceTrackInfo = Variable.Null;

	// Token: 0x040005B4 RID: 1460
	[Trigger]
	public Trigger _OnTrackGenerated = new Trigger();

	// Token: 0x040005B5 RID: 1461
	[Trigger]
	public Trigger _OnTrackDestroyed = new Trigger();

	// Token: 0x040005B6 RID: 1462
	private List<string> _trackCodeList = new List<string>();

	// Token: 0x040005B7 RID: 1463
	private List<float> _heistGateTimeList;

	// Token: 0x040005B8 RID: 1464
	private List<float> _heistGateDistanceList;

	// Token: 0x040005B9 RID: 1465
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x040005BA RID: 1466
	private GameObject _startLocatorObj;

	// Token: 0x040005BB RID: 1467
	private float _totalTrackLength;

	// Token: 0x040005BC RID: 1468
	private GameObject _playerLocator;

	// Token: 0x040005BD RID: 1469
	private GameObject _aiLocator;

	// Token: 0x040005BE RID: 1470
	private bool _buildTrack;

	// Token: 0x040005BF RID: 1471
	private bool _trackComplete;

	// Token: 0x040005C0 RID: 1472
	private float _startTime;

	// Token: 0x040005C1 RID: 1473
	private float _waitTime = 0.25f;

	// Token: 0x040005C2 RID: 1474
	private GameObject _locator;

	// Token: 0x040005C3 RID: 1475
	private int _index;

	// Token: 0x040005C4 RID: 1476
	private bool _readyForNewTrackPiece = true;

	// Token: 0x040005C5 RID: 1477
	private float _cameraProgress;

	// Token: 0x040005C6 RID: 1478
	private Vector3 _cameraStartPosition;

	// Token: 0x040005C7 RID: 1479
	private Camera _mainCamera;
}
