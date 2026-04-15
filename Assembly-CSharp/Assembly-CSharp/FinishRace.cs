using System;
using System.Collections;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200015D RID: 349
public class FinishRace : MonoBehaviour
{
	// Token: 0x060006CB RID: 1739 RVA: 0x0000756E File Offset: 0x0000576E
	private void Start()
	{
		if (this._isPlayerCollider)
		{
			base.StartCoroutine("SetUpNeckColllider");
		}
		this._raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x00033930 File Offset: 0x00031B30
	private IEnumerator SetUpNeckColllider()
	{
		GameObject onNeckCollider = Util.GetObjectExactMatch(base.transform.root.gameObject, "OnNeckAndNeck");
		CarDB.Recipe playerRecipe = null;
		while (playerRecipe == null)
		{
			playerRecipe = RaceManager.Instance.PlayerCarRecipe;
			yield return new WaitForEndOfFrame();
		}
		int carClass = (int)playerRecipe.CarClass;
		onNeckCollider.transform.localPosition += new Vector3(0f, 0f, (float)(-(float)carClass));
		yield break;
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x0003394C File Offset: 0x00031B4C
	private void OnTriggerEnter(Collider collider)
	{
		if (this._isPlayerCollider && collider.tag == "Player")
		{
			if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				base.SendMessageUpwards("PlayerLapComplete");
			}
			else
			{
				if (RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType == RaceDB.RACE_TYPE.SPEED_TRAP)
				{
					base.SendMessageUpwards("PlayerLapComplete");
					global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "OnTerminalVelocityFinishLine", typeof(SequenceEvent_GameEvent));
				}
				collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
				collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
				global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "PlayerFinishedRace", typeof(SequenceEvent_GameEvent));
			}
		}
		else if (!this._isPlayerCollider && collider.tag == "AI")
		{
			if (this._raceType == RaceDB.RACE_TYPE.LAP || this._raceType == RaceDB.RACE_TYPE.DRIFT_LAP)
			{
				base.SendMessageUpwards("AiLapComplete");
			}
			else
			{
				collider.transform.root.GetComponentInChildren<PlayerController>().SetFinishTime();
				collider.transform.root.GetComponentInChildren<CarEngine>().AutoShift = false;
				global::EB.Sequence.Component.Activate(collider.transform.root.GetComponentInChildren<CarEngine>().gameObject, "AIFinishedRace", typeof(SequenceEvent_GameEvent));
			}
		}
	}

	// Token: 0x04000733 RID: 1843
	public bool _isPlayerCollider;

	// Token: 0x04000734 RID: 1844
	private RaceDB.RACE_TYPE _raceType;
}
