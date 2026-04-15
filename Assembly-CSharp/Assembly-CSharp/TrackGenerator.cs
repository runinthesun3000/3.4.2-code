using System;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000178 RID: 376
public class TrackGenerator : MonoBehaviour
{
	// Token: 0x06000800 RID: 2048 RVA: 0x00037378 File Offset: 0x00035578
	public void Start()
	{
		DirectorInformation.Paused = false;
		RaceDB.RaceData raceDB = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		if (raceDB != null && raceDB.RaceType != RaceDB.RACE_TYPE.SPEED_TRAP && raceDB.RaceType != RaceDB.RACE_TYPE.LAP)
		{
			foreach (TrackPieceData trackPieceData in this._trackPieces)
			{
				if (trackPieceData.gameObject != null)
				{
					GameObject @object = Util.GetObject(trackPieceData.gameObject, "VFX");
					if (@object != null)
					{
						bool flag = raceDB.RaceType != RaceDB.RACE_TYPE.HEIST;
						foreach (object obj in @object.transform)
						{
							Transform transform = (Transform)obj;
							if (transform.name.Contains("crowd"))
							{
								Util.SetActiveRecursive(transform.gameObject, flag);
							}
						}
					}
				}
			}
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
		if (this._otherObjectsThatNeedLightmaps.Length > 0)
		{
			foreach (GameObject gameObject in this._otherObjectsThatNeedLightmaps)
			{
				LightmapController.Instance.GetLightmapsFor(gameObject);
			}
		}
		this._totalTrackLength = 0f;
		this._totalTrackLengthAI = 0f;
	}

	// Token: 0x06000801 RID: 2049 RVA: 0x000080C6 File Offset: 0x000062C6
	public void SetupAllTrackPieces()
	{
		this.InstantiateTrackCurves();
		this.SetUpNextTrackPiece();
	}

	// Token: 0x06000802 RID: 2050 RVA: 0x00037568 File Offset: 0x00035768
	public void DestroyTrack()
	{
		GameObject[] array = GameObject.FindGameObjectsWithTag("TrackPiece");
		foreach (GameObject gameObject in array)
		{
			global::UnityEngine.Object.Destroy(gameObject);
		}
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackDestroyed", typeof(SequenceEvent_GameEvent));
		GameObject.Find("DC").camera.GetComponent<BlockCull>().TrackUnloaded();
	}

	// Token: 0x06000803 RID: 2051 RVA: 0x000375D4 File Offset: 0x000357D4
	private void InstantiateTrackCurves()
	{
		if (this._cornerAnimationCurves != null)
		{
			return;
		}
		global::EB.Debug.Log("INSTANTIATING TRACK CURVES", new object[0]);
		GameObject gameObject = global::UnityEngine.Object.Instantiate(Assets.Load("Bundles/environments/Misc/CornerCurves")) as GameObject;
		this._cornerAnimationCurves = gameObject.GetComponent<CornerAnimationCurves>();
	}

	// Token: 0x06000804 RID: 2052 RVA: 0x00037624 File Offset: 0x00035824
	private void SetUpNextTrackPiece()
	{
		bool flag = false;
		TrackPieceData trackPieceData = this._trackPieces[this._index];
		GameObject gameObject = trackPieceData.gameObject;
		switch (trackPieceData.PieceType)
		{
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_L90:
		case TrackPieceData.TRACK_PIECE_TYPE.MID_R180:
		{
			TJunctionDrift component = gameObject.GetComponent<TJunctionDrift>();
			component.CornerCurves = this._cornerAnimationCurves;
			this._locator = component._exitLocator.gameObject;
			if (this._index + 2 >= this._trackPieces.Count || !this._trackPieces[this._index + 1].gameObject.name.ToLower().Contains("middle") || this._trackPieces[this._index + 2].gameObject.name.ToLower().Contains("turn"))
			{
			}
			bool flag2 = true;
			for (int i = this._index + 1; i < this._trackPieces.Count; i++)
			{
				if (this._trackPieces[i].gameObject.name.ToLower().Contains("turn") || this._trackPieces[i].gameObject.name.ToLower().Contains("180"))
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				component.IsLastCorner = true;
			}
			goto IL_03AB;
		}
		case TrackPieceData.TRACK_PIECE_TYPE.TIRE_SPIKE:
		case TrackPieceData.TRACK_PIECE_TYPE.BOLLARD:
		case TrackPieceData.TRACK_PIECE_TYPE.FLIP_CAR:
		{
			global::UnityEngine.Debug.Log(trackPieceData.PieceType + " TIME: " + this._heistGateTimeList[this._gateHeistList.Count]);
			GateHeist component2 = gameObject.GetComponent<GateHeist>();
			component2.TimeToBeat = this._heistGateTimeList[this._gateHeistList.Count];
			component2.DistanceFromStartLine = this._totalTrackLength + component2.GateDistance;
			this._gateHeistList.Add(component2);
			this._locator = gameObject.transform.GetChild(0).gameObject;
			goto IL_03AB;
		}
		}
		if (gameObject.transform.GetChildCount() > 0)
		{
			this._locator = gameObject.transform.GetChild(0).gameObject;
		}
		else
		{
			global::UnityEngine.Debug.LogError("Missing locator on block " + gameObject.name);
		}
		if (flag)
		{
			Transform transform = gameObject.transform.FindChild("OnBlockEnter");
			if (transform != null)
			{
				transform.transform.position += -25f * transform.transform.forward;
				transform.gameObject.name = "OnBetweenDrift";
			}
		}
		else if (this._index + 1 < this._trackPieces.Count)
		{
			string text = this._trackPieces[this._index + 1].gameObject.name.ToLower();
			if (text.Contains("turn"))
			{
				Transform transform2 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform2 != null)
				{
					transform2.collider.enabled = false;
				}
			}
			else if (text.Contains("finish"))
			{
				Transform transform3 = gameObject.transform.FindChild("OnBlockEnter");
				if (transform3 != null)
				{
					transform3.gameObject.name = "OnHomestretch";
					transform3.transform.Translate(new Vector3(0f, 0f, 30f));
				}
			}
		}
		IL_03AB:
		this._totalTrackLength += trackPieceData.Length;
		this._totalTrackLengthAI += trackPieceData.AILength;
		this._index++;
		GameObject.Find("DC").camera.GetComponent<BlockCull>().AddBlock(gameObject);
		if (this._index >= this._trackPieces.Count)
		{
			this.FinishedSettingUpTrack();
		}
		else
		{
			this.SetUpNextTrackPiece();
		}
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00037A54 File Offset: 0x00035C54
	private void FinishedSettingUpTrack()
	{
		this._buildTrack = false;
		this._trackComplete = true;
		SequenceVariable_RaceTrack.RaceTrackInfo raceTrackInfo = new SequenceVariable_RaceTrack.RaceTrackInfo();
		raceTrackInfo._heistGateTimeList = this._heistGateTimeList;
		raceTrackInfo._totalTrackLength = this._totalTrackLength;
		raceTrackInfo._totalTrackLengthAI = this._totalTrackLengthAI;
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
		RaceManager.Instance.RaceData = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId);
		global::UnityEngine.Debug.Log("PLAYER TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLength);
		global::UnityEngine.Debug.Log("AI TRACK LENGTH: " + RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnTrackGenerated", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x04000811 RID: 2065
	public List<TrackPieceData> _trackPieces = new List<TrackPieceData>();

	// Token: 0x04000812 RID: 2066
	public string startLocatorTarget;

	// Token: 0x04000813 RID: 2067
	public GameObject[] _otherObjectsThatNeedLightmaps;

	// Token: 0x04000814 RID: 2068
	private List<float> _heistGateTimeList;

	// Token: 0x04000815 RID: 2069
	private List<float> _heistGateDistanceList;

	// Token: 0x04000816 RID: 2070
	private List<GateHeist> _gateHeistList = new List<GateHeist>();

	// Token: 0x04000817 RID: 2071
	private GameObject _startLocatorObj;

	// Token: 0x04000818 RID: 2072
	private float _totalTrackLength;

	// Token: 0x04000819 RID: 2073
	private float _totalTrackLengthAI;

	// Token: 0x0400081A RID: 2074
	private GameObject _playerLocator;

	// Token: 0x0400081B RID: 2075
	private GameObject _aiLocator;

	// Token: 0x0400081C RID: 2076
	private bool _buildTrack;

	// Token: 0x0400081D RID: 2077
	private bool _trackComplete;

	// Token: 0x0400081E RID: 2078
	private float _startTime;

	// Token: 0x0400081F RID: 2079
	private float _waitTime = 0.25f;

	// Token: 0x04000820 RID: 2080
	private GameObject _locator;

	// Token: 0x04000821 RID: 2081
	private int _index;

	// Token: 0x04000822 RID: 2082
	private bool _readyForNewTrackPiece = true;

	// Token: 0x04000823 RID: 2083
	private float _cameraProgress;

	// Token: 0x04000824 RID: 2084
	private CornerAnimationCurves _cornerAnimationCurves;
}
