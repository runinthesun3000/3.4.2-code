using System;
using EB;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000315 RID: 789
public class PinkSlipUI : PopupScript
{
	// Token: 0x0600146D RID: 5229 RVA: 0x00086E2C File Offset: 0x0008502C
	protected override void OnStart()
	{
		base.OnStart();
		this._timeLabel = Util.GetObjectExactMatch(base.gameObject, "LabelTime").GetComponent<UILabel>();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonYes");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnYes;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnNo;
		}
		this._raceId = PinkSlipUI.GetNextPinkSlipRaceId();
		CarDB.CarMetaData carMetaData = CarDB.GetCarMetaData(RaceDB.GetRaceDB(this._raceId).AiCarPrefabName);
		if (carMetaData != null)
		{
			string text = Localizer.Format("ID_UI_PINK_SLIP_CLASS_" + ((int)RaceDB.GetClass(Profile.Instance.CurrentMapId)).ToString(), new object[] { Hub.Instance.LoginManager.LocalUser.Name });
			UIUtils.SetLabelContents(base.gameObject, "LabelDescription", text);
			UIUtils.SetLabelContents(base.gameObject, "LabelCarName", carMetaData.friendlyName);
			UIUtils.SetLabelContents(base.gameObject, "PI", CarStatsDisplayHelper.Instance.GetPI(carMetaData.name, string.Empty, carMetaData.hash).ToString());
			string text2 = "ui_thumbnails/" + carMetaData.name + "_large";
			TexturePoolManager.Instance.LoadTexture(text2, this, new global::EB.Action<Texture2D>(this.OnCarTextureLoaded));
		}
		this._raceClass = RaceDB.GetClass(this._raceId);
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x00086FD8 File Offset: 0x000851D8
	protected override void OnUpdate()
	{
		int num = Profile.Instance.GetBossPinkSlipExpiryTime(this._raceClass) - global::EB.Time.Now;
		if (num < 0)
		{
			num = 0;
		}
		string text = Localizer.FormatTime(num, true);
		this._timeLabel.text = text;
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x0000E67F File Offset: 0x0000C87F
	private void OnYes(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipOkHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0000E6A1 File Offset: 0x0000C8A1
	private void OnNo(GameObject caller)
	{
		global::EB.Sequence.Component.Activate(base.gameObject, "OnPinkSlipCancelHit", typeof(SequenceEvent_GameEvent));
		base.ClosePopup();
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x00064EDC File Offset: 0x000630DC
	private void OnCarTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "TextureHolder");
			UITexture uitexture = Util.FindComponent<UITexture>(objectExactMatch);
			if (uitexture != null)
			{
				uitexture.mainTexture = texture;
			}
		}
	}

	// Token: 0x06001472 RID: 5234 RVA: 0x0000E6C3 File Offset: 0x0000C8C3
	protected override void OnBackClicked()
	{
		if (!this._disableBackButton)
		{
			this.OnNo(null);
		}
	}

	// Token: 0x06001473 RID: 5235 RVA: 0x0008701C File Offset: 0x0008521C
	protected override void OnClose()
	{
		if (ScreenManager.Instance.IsScreenOpen("MapUI"))
		{
			MapManager.Class @class = MapManager.GetClass(this._raceId);
			if (!Profile.Instance.IsRaceWon(this._raceId) && global::EB.Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(@class) && !Profile.Instance.IsMapIDEnabled(this._raceId))
			{
				MapDBObject.MapInfo currentMapInfo = MapUI.Instance.CurrentMapInfo;
				Profile.Instance.EnableMapID(this._raceId, true);
				MapManager.Instance.ShowOnMap(this._raceId);
				MapIcon componentInChildren = MapManager.Instance.FindChild(this._raceId).GetComponentInChildren<MapIcon>();
				componentInChildren.Initialize();
				MapUI.Instance.GetCurrentRace(currentMapInfo);
			}
		}
		base.OnClose();
	}

	// Token: 0x06001474 RID: 5236 RVA: 0x000870E4 File Offset: 0x000852E4
	public static string GetNextPinkSlipRaceId()
	{
		string text = string.Empty;
		if (Profile.Instance != null && TutorialManager.Instance != null)
		{
			if (Profile.Instance.IsRaceWon("a_story_09"))
			{
				text = "a_boss_pink_slip_02";
			}
			else if (Profile.Instance.IsRaceWon("b_story_09"))
			{
				text = "a_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("c_story_09"))
			{
				text = "b_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("d_story_09"))
			{
				text = "c_boss_pink_slip_01";
			}
			else if (Profile.Instance.IsRaceWon("e_story_09"))
			{
				text = "d_boss_pink_slip_01";
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			global::EB.Debug.LogWarning("Next Pink Slip RaceID is not defined.", new object[0]);
		}
		return text;
	}

	// Token: 0x040015C5 RID: 5573
	private UILabel _timeLabel;

	// Token: 0x040015C6 RID: 5574
	private MapManager.Class _raceClass;

	// Token: 0x040015C7 RID: 5575
	private string _raceId;
}
