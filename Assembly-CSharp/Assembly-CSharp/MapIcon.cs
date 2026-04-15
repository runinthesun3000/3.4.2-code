using System;
using EB;
using UnityEngine;

// Token: 0x020002CC RID: 716
public class MapIcon : MonoBehaviour
{
	// Token: 0x17000315 RID: 789
	// (get) Token: 0x0600123C RID: 4668 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
	public bool IsSelected
	{
		get
		{
			return this._selected;
		}
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x0000D7DC File Offset: 0x0000B9DC
	private void Start()
	{
		this._mainCamera = Camera.mainCamera;
		this._mm = base.transform.root.GetComponentInChildren<MapManager>();
		this._parent = base.transform.parent.GetComponent<MapElement>();
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x00073EBC File Offset: 0x000720BC
	public void Initialize()
	{
		string mapId = this._parent._mapId;
		MapDBObject.MapInfo mapInfo = MapManager.Instance.MapDB.GetMapInfo(mapId);
		this._thisRaceType = MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceType;
		this._radarCircles[2].transform.localScale = new Vector3(0f, 0f, 1f);
		this.SetClass();
		this._classColor = this._mm.GetColorFromClass(this._thisClass);
		this._thisRace = MapUI.Instance.GetCurrentRace(mapInfo);
		if (this._thisRaceType != MapDBObject.RaceType.NonRaceExternalLink)
		{
			this._thisRaceMode = RaceDB.GetRaceMode(this._parent._mapId);
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
			}
			this.SetTitle();
			this.SetProgress();
		}
		else
		{
			this._raceProgressLbl.text = string.Empty;
			this.SetTitleNonRace();
			this._background.color = Color.white;
			NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
		}
		this.Select(false);
		this._initialized = true;
		this._initialTypeColor = this._raceTypeLbl.color;
		if (this._thisRaceType == MapDBObject.RaceType.LimitedTime && this._thisRaceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP && global::EB.Time.Now < Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass))
		{
			this._timeExpired = false;
		}
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x0007404C File Offset: 0x0007224C
	public void SetClass()
	{
		string text = this._parent._mapId.Substring(0, 1);
		if (text == "z")
		{
			this._thisClass = MapManager.Class.SIX;
		}
		else if (text == "a")
		{
			this._thisClass = MapManager.Class.FIVE;
		}
		else if (text == "b")
		{
			this._thisClass = MapManager.Class.FOUR;
		}
		else if (text == "c")
		{
			this._thisClass = MapManager.Class.THREE;
		}
		else if (text == "d")
		{
			this._thisClass = MapManager.Class.TWO;
		}
		else if (text == "e")
		{
			this._thisClass = MapManager.Class.ONE;
		}
		else
		{
			this._thisClass = MapManager.Class.SPECIAL;
		}
	}

	// Token: 0x06001240 RID: 4672 RVA: 0x0000D815 File Offset: 0x0000BA15
	private void SetTitleNonRace()
	{
		this._raceTypeLbl.text = "ID_UI_MAP_" + this._thisRace.raceID.ToUpper() + "_ICON_TITLE";
	}

	// Token: 0x06001241 RID: 4673 RVA: 0x0007411C File Offset: 0x0007231C
	private void SetTitle()
	{
		switch (this._thisRaceType)
		{
		case MapDBObject.RaceType.Ladder:
			if (this._thisRace.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				this._raceTypeLbl.text = "ID_UI_MAP_TITLE_LADDER_DRAG";
			}
			else
			{
				this._raceTypeLbl.text = "ID_UI_MAP_TITLE_LADDER_DRIFT";
			}
			break;
		case MapDBObject.RaceType.Story:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_STORY";
			break;
		case MapDBObject.RaceType.Challenge:
			if (this._thisRace.RaceType == RaceDB.RACE_TYPE.DRAG)
			{
				if (this._thisRace.raceID.Contains("xp"))
				{
					this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_DRAG_XP";
				}
				else
				{
					this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_DRAG";
				}
			}
			else
			{
				this._raceTypeLbl.text = "ID_UI_MAP_TITLE_CHALLENGE_DRIFT";
			}
			break;
		case MapDBObject.RaceType.LimitedTime:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_LIMITED_TIME";
			break;
		case MapDBObject.RaceType.DailyRace:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_DAILY";
			break;
		case MapDBObject.RaceType.Manufacturer:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_MANUFACTURER";
			break;
		case MapDBObject.RaceType.OnlineRace:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_RACE_ONLINE";
			break;
		case MapDBObject.RaceType.TestTrack:
			this._raceTypeLbl.text = "ID_UI_MAP_TITLE_AIRFIELD";
			break;
		}
	}

	// Token: 0x06001242 RID: 4674 RVA: 0x00074284 File Offset: 0x00072484
	private void SetProgress()
	{
		if (this._thisRaceMode == RaceDB.RACE_MODE.ONLINE)
		{
			this.UpdateOnlineTimer();
		}
		else if (this._parent._mapId.Contains("challenge"))
		{
			this._raceProgressLbl.text = string.Empty;
			this._progressBar.fillAmount = 0f;
		}
		else
		{
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			if (this._thisRaceMode == RaceDB.RACE_MODE.TEST_TRACK)
			{
				if (TournamentManager.Instance.Latest == null || (TournamentManager.Instance.Latest != null && !TournamentManager.Instance.Latest.isTestTrackEvent))
				{
					NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
				}
				else
				{
					int num4 = (int)(Profile.Instance.Recipe.CarClass + 1);
					int @class = (int)MapManager.GetClass(this._parent._mapId);
					if (num4 == @class)
					{
						num = 6f;
						num2 = (float)TournamentCarUseTracker.Instance.GetCarProgress(Profile.Instance.ActiveCarId);
						num3 = num2 / num;
						this._progressBar.fillAmount = num3;
					}
					else
					{
						this._progressBar.fillAmount = 0f;
					}
					this.UpdateTrialTrackTimer();
				}
			}
			else if (this._parent._mapId.Contains("daily_race"))
			{
				num3 = (float)DailyRaceManager.Instance.GetNextDailyRaceIndex() / (float)MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceIDList.Count;
				this._progressBar.fillAmount = num3;
			}
			else
			{
				foreach (string text in MapManager.Instance.MapDB.GetMapInfo(this._parent._mapId).raceIDList)
				{
					if (Profile.Instance.IsRaceWon(text))
					{
						num2 += 1f;
					}
					num += 1f;
				}
				num3 = num2 / num;
				this._progressBar.fillAmount = num3;
			}
			this._raceProgressLbl.text = Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num3 * 100f) });
		}
	}

	// Token: 0x06001243 RID: 4675 RVA: 0x0000D841 File Offset: 0x0000BA41
	private void RefreshMap()
	{
		if (UICameraController.Instance != null)
		{
			UICameraController.Instance.RefreshMap();
		}
	}

	// Token: 0x06001244 RID: 4676 RVA: 0x000744E4 File Offset: 0x000726E4
	private void UpdateOnlineTimer()
	{
		if (!this._parent.Visible)
		{
			return;
		}
		if (OnlineRaceManager.Instance.RaceState == OnlineRaceManager.RACE_STATE.LOST)
		{
			this._raceProgressLbl.text = string.Empty;
			this._progressBar.fillAmount = 0f;
		}
		else
		{
			int num = OnlineRaceManager.Instance.OnlineExpiryTime - global::EB.Time.Now;
			if (num > 0)
			{
				this._raceProgressLbl.text = Localizer.FormatTime(num, true);
				this._raceProgressLbl.MarkAsChanged();
				this._progressBar.fillAmount = (float)num / (float)Tuning.Instance.OnlineRaceTotalTime;
				if (num < 10)
				{
					this._raceProgressLbl.color = this.ONLINE_RACE_WARNING_COLOR;
					this._progressBar.color = this.ONLINE_RACE_WARNING_COLOR;
				}
				else
				{
					this._raceProgressLbl.color = this._classColor;
					this._progressBar.color = Color.white;
				}
			}
			else
			{
				this._raceProgressLbl.text = Localizer.FormatTime(0, true);
			}
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x000745EC File Offset: 0x000727EC
	private void UpdateTrialTrackTimer()
	{
		if (!this._parent.Visible || UICameraController.Instance.CurrentScreen != UICameraController.ScreenType.Map)
		{
			return;
		}
		int num = ((TournamentManager.Instance.Latest == null) ? 0 : (TournamentManager.Instance.Latest.ends - global::EB.Time.Now));
		if (num > 0)
		{
			this._raceProgressLbl.text = Localizer.FormatTime(num, true);
			this._raceProgressLbl.MarkAsChanged();
			if (num < 10)
			{
				this._raceProgressLbl.color = this.ONLINE_RACE_WARNING_COLOR;
				this._progressBar.color = this.ONLINE_RACE_WARNING_COLOR;
			}
			else
			{
				this._raceProgressLbl.color = Color.white;
			}
		}
		else
		{
			this._raceProgressLbl.text = Localizer.FormatTime(0, true);
			if (MapManager.Instance.SelectedMapInfo != null)
			{
				MapUI.Instance.UpdateInfoPanel(MapManager.Instance.SelectedMapInfo);
			}
		}
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x000746E4 File Offset: 0x000728E4
	private void Update()
	{
		if (this._initialized)
		{
			base.transform.eulerAngles = new Vector3(this._mainCamera.transform.eulerAngles.x, this._mainCamera.transform.eulerAngles.y, this._mainCamera.transform.eulerAngles.z);
			foreach (UISprite uisprite in this._radarCircles)
			{
				uisprite.transform.eulerAngles = new Vector3(90f, 0f, 0f);
			}
			if (this._selected)
			{
				this._timer += global::UnityEngine.Time.deltaTime * this._pulseTime;
				this._timer %= this._pulseTime;
				this._radarCircles[2].color = new Color(this._radarCircles[2].color.r, this._radarCircles[2].color.g, this._radarCircles[2].color.b, 1f - this._timer);
				this._radarCircles[2].transform.localScale = new Vector3(this._timer, this._timer, 1f);
			}
			if (this._thisRaceType == MapDBObject.RaceType.LimitedTime && !this._timeExpired && this._thisRaceMode == RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				int num = Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass) - global::EB.Time.Now;
				if ((float)num > 0f)
				{
					this._raceProgressLbl.text = Localizer.FormatTime(Profile.Instance.GetBossPinkSlipExpiryTime(this._thisClass) - global::EB.Time.Now, true);
				}
				else
				{
					this._parent.gameObject.SendMessage("DisableMapElement", this._parent._mapId);
					this._timeExpired = true;
					this.RefreshMap();
				}
			}
			if (this._thisRaceMode == RaceDB.RACE_MODE.ONLINE)
			{
				this.UpdateOnlineTimer();
			}
			else if (this._thisRaceMode == RaceDB.RACE_MODE.TEST_TRACK)
			{
				this.UpdateTrialTrackTimer();
			}
		}
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x0007491C File Offset: 0x00072B1C
	public void Select(bool isSelected)
	{
		this._selected = isSelected;
		Color color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? this._mm.GetColorFromClass(this._thisClass) : Color.white);
		if (this._selected)
		{
			this._background.color = color;
			this._icon.color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? Tuning.Instance.MapIconAlternateColor : Tuning.Instance.BossPinkSlipMapIconAlternateColor);
			this._raceTypeLbl.color = color;
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, true);
				this._raceProgressLbl.MarkAsChanged();
			}
		}
		else
		{
			this._icon.color = color;
			this._background.color = ((this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP) ? Tuning.Instance.MapIconAlternateColor : Tuning.Instance.BossPinkSlipMapIconAlternateColor);
			this._raceTypeLbl.color = this._initialTypeColor;
			if (this._thisRaceMode != RaceDB.RACE_MODE.ONLINE && this._thisRaceMode != RaceDB.RACE_MODE.BOSS_PINK_SLIP && this._thisRaceMode != RaceDB.RACE_MODE.TEST_TRACK)
			{
				NGUITools.SetActive(this._raceProgressLbl.gameObject, false);
			}
			this._radarCircles[2].color = new Color(this._radarCircles[2].color.r, this._radarCircles[2].color.g, this._radarCircles[2].color.b, 0f);
			this._radarCircles[2].transform.localScale = Vector3.one;
			this._timer = 0f;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001248 RID: 4680 RVA: 0x0000D85D File Offset: 0x0000BA5D
	public bool Initialized
	{
		get
		{
			return this._initialized;
		}
	}

	// Token: 0x04001353 RID: 4947
	private const int ONLINE_RACE_WARNING_TIME = 10;

	// Token: 0x04001354 RID: 4948
	private readonly Color ONLINE_RACE_WARNING_COLOR = Color.red;

	// Token: 0x04001355 RID: 4949
	public UISprite _background;

	// Token: 0x04001356 RID: 4950
	public UISprite _icon;

	// Token: 0x04001357 RID: 4951
	public UISprite[] _radarCircles;

	// Token: 0x04001358 RID: 4952
	public MapManager.Class _thisClass;

	// Token: 0x04001359 RID: 4953
	public RaceDB.RACE_MODE _thisRaceMode;

	// Token: 0x0400135A RID: 4954
	public UILabel _raceTypeLbl;

	// Token: 0x0400135B RID: 4955
	public UILabel _raceProgressLbl;

	// Token: 0x0400135C RID: 4956
	public UISprite _underline;

	// Token: 0x0400135D RID: 4957
	public UIFilledSprite _progressBar;

	// Token: 0x0400135E RID: 4958
	private float _pulseTime = 1f;

	// Token: 0x0400135F RID: 4959
	private float _timer;

	// Token: 0x04001360 RID: 4960
	private bool _timeExpired = true;

	// Token: 0x04001361 RID: 4961
	private MapDBObject.RaceType _thisRaceType;

	// Token: 0x04001362 RID: 4962
	private Camera _mainCamera;

	// Token: 0x04001363 RID: 4963
	private bool _selected;

	// Token: 0x04001364 RID: 4964
	private MapManager _mm;

	// Token: 0x04001365 RID: 4965
	private MapElement _parent;

	// Token: 0x04001366 RID: 4966
	private RaceDB.RaceData _thisRace;

	// Token: 0x04001367 RID: 4967
	private bool _initialized;

	// Token: 0x04001368 RID: 4968
	private Color _initialTypeColor;

	// Token: 0x04001369 RID: 4969
	private Color _classColor;
}
