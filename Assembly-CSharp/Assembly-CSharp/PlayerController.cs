using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000168 RID: 360
public class PlayerController : MonoBehaviour
{
	// Token: 0x17000109 RID: 265
	// (get) Token: 0x06000714 RID: 1812 RVA: 0x00007825 File Offset: 0x00005A25
	// (set) Token: 0x06000715 RID: 1813 RVA: 0x0000782D File Offset: 0x00005A2D
	public PlayerController.START_QUALITY StartQuality
	{
		get
		{
			return this._startQuality;
		}
		set
		{
			this._startQuality = value;
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x06000716 RID: 1814 RVA: 0x00007836 File Offset: 0x00005A36
	// (set) Token: 0x06000717 RID: 1815 RVA: 0x0000783E File Offset: 0x00005A3E
	public PlayerController.GAME_MODE CurrentGameMode
	{
		get
		{
			return this._curGameMode;
		}
		set
		{
			this._curGameMode = value;
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x06000718 RID: 1816 RVA: 0x00007847 File Offset: 0x00005A47
	// (set) Token: 0x06000719 RID: 1817 RVA: 0x0000784F File Offset: 0x00005A4F
	public bool OnLastCorner
	{
		get
		{
			return this._onLastCorner;
		}
		set
		{
			this._onLastCorner = value;
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x0600071A RID: 1818 RVA: 0x00034554 File Offset: 0x00032754
	public float HalfCarLength
	{
		get
		{
			BoxCollider boxCollider = Util.GetObjectExactMatch(base.gameObject, "Collider").collider as BoxCollider;
			return boxCollider.size.z * boxCollider.transform.localScale.z * 0.5f;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x0600071B RID: 1819 RVA: 0x00007858 File Offset: 0x00005A58
	// (set) Token: 0x0600071C RID: 1820 RVA: 0x00007860 File Offset: 0x00005A60
	public bool StartedDriftMode
	{
		get
		{
			return this._startedDriftMode;
		}
		set
		{
			this._startedDriftMode = value;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x0600071D RID: 1821 RVA: 0x00007869 File Offset: 0x00005A69
	// (set) Token: 0x0600071E RID: 1822 RVA: 0x00007871 File Offset: 0x00005A71
	public int CurrentLap
	{
		get
		{
			return this._currentLap;
		}
		set
		{
			this._currentLap = value;
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x0600071F RID: 1823 RVA: 0x0000787A File Offset: 0x00005A7A
	// (set) Token: 0x06000720 RID: 1824 RVA: 0x00007882 File Offset: 0x00005A82
	public float CurrentDriftEntryPercent
	{
		get
		{
			return this._currentDriftEntryPercent;
		}
		set
		{
			this._currentDriftEntryPercent = value;
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x06000721 RID: 1825 RVA: 0x0000788B File Offset: 0x00005A8B
	// (set) Token: 0x06000722 RID: 1826 RVA: 0x00007893 File Offset: 0x00005A93
	public GameObject DriftStartTrigger
	{
		get
		{
			return this._driftStartTrigger;
		}
		set
		{
			this._driftStartTrigger = value;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x06000723 RID: 1827 RVA: 0x0000789C File Offset: 0x00005A9C
	// (set) Token: 0x06000724 RID: 1828 RVA: 0x000078A4 File Offset: 0x00005AA4
	public float DriftStartDistance
	{
		get
		{
			return this._driftStartDistance;
		}
		set
		{
			this._driftStartDistance = value;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x06000725 RID: 1829 RVA: 0x000078AD File Offset: 0x00005AAD
	// (set) Token: 0x06000726 RID: 1830 RVA: 0x000078B5 File Offset: 0x00005AB5
	public bool CompletedRaceSuccessfully
	{
		get
		{
			return this._completedRaceSuccessfully;
		}
		set
		{
			this._completedRaceSuccessfully = value;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000727 RID: 1831 RVA: 0x000078BE File Offset: 0x00005ABE
	// (set) Token: 0x06000728 RID: 1832 RVA: 0x000078C6 File Offset: 0x00005AC6
	public float DriftQuality
	{
		get
		{
			return this._driftQuality;
		}
		set
		{
			this._driftQuality = value;
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000729 RID: 1833 RVA: 0x000078CF File Offset: 0x00005ACF
	// (set) Token: 0x0600072A RID: 1834 RVA: 0x000078D7 File Offset: 0x00005AD7
	public float DriftTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion;
		}
		set
		{
			this._driftTimeSinceCompletion = value;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x0600072B RID: 1835 RVA: 0x000078E0 File Offset: 0x00005AE0
	// (set) Token: 0x0600072C RID: 1836 RVA: 0x000078E8 File Offset: 0x00005AE8
	public float PreviousDriftTimeSinceCompletion
	{
		get
		{
			return this._previousDriftTimeSinceCompletion;
		}
		set
		{
			this._previousDriftTimeSinceCompletion = value;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x0600072D RID: 1837 RVA: 0x000078F1 File Offset: 0x00005AF1
	// (set) Token: 0x0600072E RID: 1838 RVA: 0x000078F9 File Offset: 0x00005AF9
	public float DriftValue
	{
		get
		{
			return this._driftValue;
		}
		set
		{
			this._driftValue = value;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x0600072F RID: 1839 RVA: 0x00007902 File Offset: 0x00005B02
	// (set) Token: 0x06000730 RID: 1840 RVA: 0x0000790A File Offset: 0x00005B0A
	public AnimationCurve DriftYawCurve
	{
		get
		{
			return this._driftYawCurve;
		}
		set
		{
			this._driftYawCurve = value;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x06000731 RID: 1841 RVA: 0x00007913 File Offset: 0x00005B13
	// (set) Token: 0x06000732 RID: 1842 RVA: 0x0000791B File Offset: 0x00005B1B
	public AnimationCurve DriftWheelCurve
	{
		get
		{
			return this._driftWheelCurve;
		}
		set
		{
			this._driftWheelCurve = value;
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x06000733 RID: 1843 RVA: 0x00007924 File Offset: 0x00005B24
	// (set) Token: 0x06000734 RID: 1844 RVA: 0x0000792C File Offset: 0x00005B2C
	public PlayerController.START_SHIFT_QUALITY StartShiftQuality
	{
		get
		{
			return this._startShiftQuality;
		}
		set
		{
			this._startShiftQuality = value;
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x06000735 RID: 1845 RVA: 0x00007935 File Offset: 0x00005B35
	public bool IsAI
	{
		get
		{
			return this._isAI;
		}
	}

	// Token: 0x06000736 RID: 1846 RVA: 0x000345A4 File Offset: 0x000327A4
	public float AvgCornerSpeed()
	{
		float num = 0f;
		foreach (object obj in this.AverageDriftSpeeds)
		{
			float num2 = (float)obj;
			num += num2;
		}
		if (num <= 0f)
		{
			return 0f;
		}
		if (Options.UseImperial)
		{
			return num / (float)this.AverageDriftSpeeds.Count * 2.23694f;
		}
		return num / (float)this.AverageDriftSpeeds.Count * 3.6f;
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000737 RID: 1847 RVA: 0x0000793D File Offset: 0x00005B3D
	// (set) Token: 0x06000738 RID: 1848 RVA: 0x00007945 File Offset: 0x00005B45
	public ArrayList AverageDriftSpeeds
	{
		get
		{
			return this._averageDriftSpeeds;
		}
		set
		{
			this._averageDriftSpeeds = value;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000739 RID: 1849 RVA: 0x0000794E File Offset: 0x00005B4E
	// (set) Token: 0x0600073A RID: 1850 RVA: 0x00007956 File Offset: 0x00005B56
	public TaxiCarController.COLLISION_TYPE CollisionType
	{
		get
		{
			return this._collisionType;
		}
		set
		{
			this._collisionType = value;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x0600073B RID: 1851 RVA: 0x0000795F File Offset: 0x00005B5F
	// (set) Token: 0x0600073C RID: 1852 RVA: 0x00007967 File Offset: 0x00005B67
	public bool DriftThrottleInGreenZone
	{
		get
		{
			return this._driftThrottleInGreenZone;
		}
		set
		{
			this._driftThrottleInGreenZone = value;
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x0600073D RID: 1853 RVA: 0x00007970 File Offset: 0x00005B70
	public List<float> HeistGateTimes
	{
		get
		{
			return this._playerHeistGateTimeList;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x0600073E RID: 1854 RVA: 0x00007978 File Offset: 0x00005B78
	// (set) Token: 0x0600073F RID: 1855 RVA: 0x00007980 File Offset: 0x00005B80
	public int NumShiftPerfect
	{
		get
		{
			return this._numShiftPerfect;
		}
		set
		{
			this._numShiftPerfect = value;
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000740 RID: 1856 RVA: 0x00007989 File Offset: 0x00005B89
	// (set) Token: 0x06000741 RID: 1857 RVA: 0x00007991 File Offset: 0x00005B91
	public int NumShiftGreat
	{
		get
		{
			return this._numShiftGreat;
		}
		set
		{
			this._numShiftGreat = value;
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000742 RID: 1858 RVA: 0x0000799A File Offset: 0x00005B9A
	// (set) Token: 0x06000743 RID: 1859 RVA: 0x000079A2 File Offset: 0x00005BA2
	public int NumDriftPerfect
	{
		get
		{
			return this._numDriftPerfect;
		}
		set
		{
			this._numDriftPerfect = value;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000744 RID: 1860 RVA: 0x000079AB File Offset: 0x00005BAB
	// (set) Token: 0x06000745 RID: 1861 RVA: 0x000079B3 File Offset: 0x00005BB3
	public int NumDriftGreat
	{
		get
		{
			return this._numDriftGreat;
		}
		set
		{
			this._numDriftGreat = value;
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000746 RID: 1862 RVA: 0x000079BC File Offset: 0x00005BBC
	// (set) Token: 0x06000747 RID: 1863 RVA: 0x000079C4 File Offset: 0x00005BC4
	public int NumShiftLate
	{
		get
		{
			return this._numShiftLate;
		}
		set
		{
			this._numShiftLate = value;
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000748 RID: 1864 RVA: 0x000079CD File Offset: 0x00005BCD
	// (set) Token: 0x06000749 RID: 1865 RVA: 0x000079D5 File Offset: 0x00005BD5
	public int NumShiftGood
	{
		get
		{
			return this._numShiftGood;
		}
		set
		{
			this._numShiftGood = value;
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x0600074A RID: 1866 RVA: 0x000079DE File Offset: 0x00005BDE
	// (set) Token: 0x0600074B RID: 1867 RVA: 0x000079E6 File Offset: 0x00005BE6
	public int NumShiftEarly
	{
		get
		{
			return this._numShiftEarly;
		}
		set
		{
			this._numShiftEarly = value;
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x0600074C RID: 1868 RVA: 0x000079EF File Offset: 0x00005BEF
	// (set) Token: 0x0600074D RID: 1869 RVA: 0x000079F7 File Offset: 0x00005BF7
	public int NumDriftMissed
	{
		get
		{
			return this._numDriftMissed;
		}
		set
		{
			this._numDriftMissed = value;
		}
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x0600074E RID: 1870 RVA: 0x00007A00 File Offset: 0x00005C00
	// (set) Token: 0x0600074F RID: 1871 RVA: 0x00007A08 File Offset: 0x00005C08
	public int NumDriftGood
	{
		get
		{
			return this._numDriftGood;
		}
		set
		{
			this._numDriftGood = value;
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x06000750 RID: 1872 RVA: 0x00007A11 File Offset: 0x00005C11
	// (set) Token: 0x06000751 RID: 1873 RVA: 0x00007A19 File Offset: 0x00005C19
	public int NumDriftEarly
	{
		get
		{
			return this._numDriftEarly;
		}
		set
		{
			this._numDriftEarly = value;
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x06000752 RID: 1874 RVA: 0x00007A22 File Offset: 0x00005C22
	// (set) Token: 0x06000753 RID: 1875 RVA: 0x00007A2A File Offset: 0x00005C2A
	public int NumDriftBoost
	{
		get
		{
			return this._numDriftBoost;
		}
		set
		{
			this._numDriftBoost = value;
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000754 RID: 1876 RVA: 0x00007A33 File Offset: 0x00005C33
	// (set) Token: 0x06000755 RID: 1877 RVA: 0x00007A3B File Offset: 0x00005C3B
	public int NosGear
	{
		get
		{
			return this._nosGear;
		}
		set
		{
			this._nosGear = value;
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000756 RID: 1878 RVA: 0x00007A44 File Offset: 0x00005C44
	// (set) Token: 0x06000757 RID: 1879 RVA: 0x00007A4C File Offset: 0x00005C4C
	public int DoubleNosGear
	{
		get
		{
			return this._doubleNosGear;
		}
		set
		{
			this._doubleNosGear = value;
		}
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x00034650 File Offset: 0x00032850
	private void Start()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._carController = base.gameObject.GetComponent<CarController>();
		if (base.gameObject.transform.parent.gameObject.tag == "AI")
		{
			this._isAI = true;
		}
		this.TimeAtDistance = new Dictionary<float, float>();
	}

	// Token: 0x06000759 RID: 1881 RVA: 0x000346BC File Offset: 0x000328BC
	private void Update()
	{
		if (!this._carEngine.EngineOn)
		{
			return;
		}
		if (this._raceState == PlayerController.RACE_STATE.STARTED && this._carEngine.EngineOn)
		{
			this._totalRaceTime += global::UnityEngine.Time.deltaTime;
		}
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			this.AverageDriftSpeeds.Add(this._carEngine.Speed);
		}
		if (RaceManager.Instance.RaceData.RaceType == RaceDB.RACE_TYPE.DRIFT_LAP)
		{
			this.UpdateTimeAtDistance();
		}
		this.SetInitialYawAmountIfNeeded();
		this.CheckSixtyTime();
		this.CheckOneHundredTime();
		this.CheckTopSpeed();
	}

	// Token: 0x0600075A RID: 1882 RVA: 0x00034764 File Offset: 0x00032964
	private void UpdateTimeAtDistance()
	{
		if (this.TimeAtDistance.Count > 0)
		{
			if (this.IsAI)
			{
				if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLengthAI > this.LastDistanceMeasured + 0.02f)
				{
					this.LastDistanceMeasured += 0.02f;
					this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
				}
			}
			else if (this._carController.DistanceTravelled / RaceManager.Instance.RaceTrackInfo._totalTrackLength > this.LastDistanceMeasured + 0.02f)
			{
				this.LastDistanceMeasured += 0.02f;
				this.TimeAtDistance.Add(this.LastDistanceMeasured, this.TotalRaceTime);
			}
		}
		else
		{
			this.LastDistanceMeasured = 0f;
			this.TimeAtDistance.Add(this.LastDistanceMeasured, 0f);
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x0600075B RID: 1883 RVA: 0x00007A55 File Offset: 0x00005C55
	// (set) Token: 0x0600075C RID: 1884 RVA: 0x00007A5D File Offset: 0x00005C5D
	public ArrayList DriftBonuses
	{
		get
		{
			return this._driftBonuses;
		}
		set
		{
			this._driftBonuses = value;
		}
	}

	// Token: 0x0600075D RID: 1885 RVA: 0x00007A66 File Offset: 0x00005C66
	private void SetInitialYawAmountIfNeeded()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.ENTERING_DRIFT_ZONE)
		{
			this._initialYawAmount = this._carEngine.YawExaggerationAmount;
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x0600075E RID: 1886 RVA: 0x00007A85 File Offset: 0x00005C85
	// (set) Token: 0x0600075F RID: 1887 RVA: 0x00007A8D File Offset: 0x00005C8D
	public float ZeroToSixtyTimeMPH
	{
		get
		{
			return this._zeroToSixtyTimeMPH;
		}
		set
		{
			this._zeroToSixtyTimeMPH = value;
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000760 RID: 1888 RVA: 0x00007A96 File Offset: 0x00005C96
	// (set) Token: 0x06000761 RID: 1889 RVA: 0x00007A9E File Offset: 0x00005C9E
	public float ZeroToOneHundredTimeKMH
	{
		get
		{
			return this._zeroToOneHundredTimeKMH;
		}
		set
		{
			this._zeroToOneHundredTimeKMH = value;
		}
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00034864 File Offset: 0x00032A64
	public void CheckSixtyTime()
	{
		if (this.ZeroToSixtyTimeMPH == 0f && this._carEngine.Speed > 26.8223572f)
		{
			this.ZeroToSixtyTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneHundredTimeKMH == 0f && this._carEngine.Speed > 27.7777786f)
		{
			this.ZeroToOneHundredTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000763 RID: 1891 RVA: 0x00007AA7 File Offset: 0x00005CA7
	// (set) Token: 0x06000764 RID: 1892 RVA: 0x00007AAF File Offset: 0x00005CAF
	public float ZeroToOneHundredTimeMPH
	{
		get
		{
			return this._zeroToOneHundredTimeMPH;
		}
		set
		{
			this._zeroToOneHundredTimeMPH = value;
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000765 RID: 1893 RVA: 0x00007AB8 File Offset: 0x00005CB8
	// (set) Token: 0x06000766 RID: 1894 RVA: 0x00007AC0 File Offset: 0x00005CC0
	public float ZeroToOneSixtyTimeKMH
	{
		get
		{
			return this._zeroToOneSixtyTimeKMH;
		}
		set
		{
			this._zeroToOneSixtyTimeKMH = value;
		}
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x000348D4 File Offset: 0x00032AD4
	public void CheckOneHundredTime()
	{
		if (this.ZeroToOneHundredTimeMPH == 0f && this._carEngine.Speed > 44.7039261f)
		{
			this.ZeroToOneHundredTimeMPH = this._totalRaceTime;
		}
		if (this.ZeroToOneSixtyTimeKMH == 0f && this._carEngine.Speed > 44.4444466f)
		{
			this.ZeroToOneSixtyTimeKMH = this._totalRaceTime;
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000768 RID: 1896 RVA: 0x00007AC9 File Offset: 0x00005CC9
	// (set) Token: 0x06000769 RID: 1897 RVA: 0x00007AD1 File Offset: 0x00005CD1
	public float FinishTime
	{
		get
		{
			return this._finishTime;
		}
		set
		{
			this._finishTime = value;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x0600076A RID: 1898 RVA: 0x00007ADA File Offset: 0x00005CDA
	public float NosTime
	{
		get
		{
			return this._nosTime;
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x0600076B RID: 1899 RVA: 0x00007AE2 File Offset: 0x00005CE2
	public float DoubleNosTime
	{
		get
		{
			return this._doubleNosTime;
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x0600076C RID: 1900 RVA: 0x00007AEA File Offset: 0x00005CEA
	public float NosDuration
	{
		get
		{
			return this._nosDuration;
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x0600076D RID: 1901 RVA: 0x00007AF2 File Offset: 0x00005CF2
	public float Speed
	{
		get
		{
			return (!Options.UseImperial) ? (this._carEngine.Speed * 3.6f) : (this._carEngine.Speed * 2.23694f);
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x00007B25 File Offset: 0x00005D25
	public float CurrentSpeedInMilesPerHour
	{
		get
		{
			return this._carEngine.Speed * 2.23694f;
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x0600076F RID: 1903 RVA: 0x00007B38 File Offset: 0x00005D38
	public float CurrentSpeedInKilometersPerHour
	{
		get
		{
			return this._carEngine.Speed * 3.6f;
		}
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x00007B4B File Offset: 0x00005D4B
	public void CheckTopSpeed()
	{
		if (this._carEngine.Speed > this._topSpeed)
		{
			this._topSpeed = this._carEngine.Speed;
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000771 RID: 1905 RVA: 0x00007B74 File Offset: 0x00005D74
	// (set) Token: 0x06000772 RID: 1906 RVA: 0x00007B7C File Offset: 0x00005D7C
	public float[] LapTimes
	{
		get
		{
			return this._lapTimes;
		}
		set
		{
			this._lapTimes = value;
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000773 RID: 1907 RVA: 0x00007B85 File Offset: 0x00005D85
	public float TopSpeedInMetersPerSecond
	{
		get
		{
			return this._topSpeed;
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x00007B8D File Offset: 0x00005D8D
	public float TopSpeedInMilesPerHour
	{
		get
		{
			return this._topSpeed * 2.23694f;
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06000775 RID: 1909 RVA: 0x00007B9B File Offset: 0x00005D9B
	public float TopSpeedInUserSettingScale
	{
		get
		{
			return (!Options.UseImperial) ? (this._topSpeed * 3.6f) : (this._topSpeed * 2.23694f);
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06000777 RID: 1911 RVA: 0x00007BCD File Offset: 0x00005DCD
	// (set) Token: 0x06000776 RID: 1910 RVA: 0x00007BC4 File Offset: 0x00005DC4
	public PlayerController.RACE_STATE RaceState
	{
		get
		{
			return this._raceState;
		}
		set
		{
			this._raceState = value;
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x06000779 RID: 1913 RVA: 0x00007BDE File Offset: 0x00005DDE
	// (set) Token: 0x06000778 RID: 1912 RVA: 0x00007BD5 File Offset: 0x00005DD5
	public float CurHeistGateTotalTime
	{
		get
		{
			return this._curHeistGateTotalTime;
		}
		set
		{
			this._curHeistGateTotalTime = value;
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x0600077A RID: 1914 RVA: 0x00007BE6 File Offset: 0x00005DE6
	public float CurPlayerHeistGateTime
	{
		get
		{
			if (this._totalHeistGatesPassed == 0)
			{
				return this.TotalRaceTime;
			}
			return this.TotalRaceTime - this._playerHeistGateTimeList[this._totalHeistGatesPassed - 1];
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x0600077C RID: 1916 RVA: 0x00007C1D File Offset: 0x00005E1D
	// (set) Token: 0x0600077B RID: 1915 RVA: 0x00007C14 File Offset: 0x00005E14
	public bool DriftBtnPressed
	{
		get
		{
			return this._driftBtnPressed;
		}
		set
		{
			this._driftBtnPressed = value;
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x0600077E RID: 1918 RVA: 0x00007C45 File Offset: 0x00005E45
	// (set) Token: 0x0600077D RID: 1917 RVA: 0x00007C25 File Offset: 0x00005E25
	public PlayerController.DRIFT_STATE DriftState
	{
		get
		{
			return this._driftState;
		}
		set
		{
			this._driftState = value;
			this._carEngine.AllowRevLimiter(this._driftState != PlayerController.DRIFT_STATE.DRIFTING);
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000780 RID: 1920 RVA: 0x00007C56 File Offset: 0x00005E56
	// (set) Token: 0x0600077F RID: 1919 RVA: 0x00007C4D File Offset: 0x00005E4D
	public PlayerController.SWERVE_TYPE CurrentSwerveType
	{
		get
		{
			return this._curSwerveType;
		}
		set
		{
			this._curSwerveType = value;
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000781 RID: 1921 RVA: 0x00007C5E File Offset: 0x00005E5E
	public int TotalHeistGatesPassed
	{
		get
		{
			return this._totalHeistGatesPassed;
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000783 RID: 1923 RVA: 0x00007C6F File Offset: 0x00005E6F
	// (set) Token: 0x06000782 RID: 1922 RVA: 0x00007C66 File Offset: 0x00005E66
	public PlayerController.DRIFT_TYPE PressedDriftType
	{
		get
		{
			return this._pressedDriftType;
		}
		set
		{
			this._pressedDriftType = value;
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000785 RID: 1925 RVA: 0x00007C80 File Offset: 0x00005E80
	// (set) Token: 0x06000784 RID: 1924 RVA: 0x00007C77 File Offset: 0x00005E77
	public PlayerController.TURN_TYPE TurnType
	{
		get
		{
			return this._curTurnType;
		}
		set
		{
			this._curTurnType = value;
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x06000786 RID: 1926 RVA: 0x00007C88 File Offset: 0x00005E88
	public float PressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(this.PressedDriftType);
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000787 RID: 1927 RVA: 0x00007C96 File Offset: 0x00005E96
	public float PerfectDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.PERFECT);
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000788 RID: 1928 RVA: 0x00007C9F File Offset: 0x00005E9F
	public float NoBtnPressedDriftMultiplier
	{
		get
		{
			return this.GetDriftMultiplier(PlayerController.DRIFT_TYPE.NO_BUTTON_PRESS);
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x0600078A RID: 1930 RVA: 0x00007CB1 File Offset: 0x00005EB1
	// (set) Token: 0x06000789 RID: 1929 RVA: 0x00007CA8 File Offset: 0x00005EA8
	public float TotalRaceTime
	{
		get
		{
			return this._totalRaceTime;
		}
		set
		{
			this._totalRaceTime = value;
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x0600078C RID: 1932 RVA: 0x00007CDE File Offset: 0x00005EDE
	// (set) Token: 0x0600078B RID: 1931 RVA: 0x00007CB9 File Offset: 0x00005EB9
	public bool NosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			if (this._carEngine.CarNOS.CanUseSuperNOS())
			{
				this._superNOSUsed = value;
			}
			this._nosUsed = value;
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x0600078E RID: 1934 RVA: 0x00007CDE File Offset: 0x00005EDE
	// (set) Token: 0x0600078D RID: 1933 RVA: 0x00007CE6 File Offset: 0x00005EE6
	public bool DoubleNosUsed
	{
		get
		{
			return this._nosUsed;
		}
		set
		{
			this._doubleNosUsed = value;
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x0600078F RID: 1935 RVA: 0x00007CEF File Offset: 0x00005EEF
	public bool SuperNosUsed
	{
		get
		{
			return this._superNOSUsed;
		}
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x00034944 File Offset: 0x00032B44
	public void SetFinishTime()
	{
		this._finishTime = this._totalRaceTime;
		RaceDB.RACE_TYPE raceType = RaceDB.GetRaceDB(Profile.Instance.CurrentRaceId).RaceType;
		if (raceType == RaceDB.RACE_TYPE.DRAG || raceType == RaceDB.RACE_TYPE.DRIFT)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.HEIST)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.WAREHOUSE)
		{
			if (this._finishTime < RaceManager.Instance.RaceTrackInfo._heistGateTimeList[RaceManager.Instance.RaceTrackInfo._heistGateTimeList.Count - 1])
			{
				this._completedRaceSuccessfully = true;
			}
		}
		else if (raceType == RaceDB.RACE_TYPE.LAP)
		{
			this._completedRaceSuccessfully = true;
		}
		else if (raceType == RaceDB.RACE_TYPE.SPEED_TRAP)
		{
			this._completedRaceSuccessfully = true;
		}
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x00007CF7 File Offset: 0x00005EF7
	public void SetNosTime()
	{
		this._nosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x00007D1B File Offset: 0x00005F1B
	public void SetDoubleNosTime()
	{
		this._doubleNosTime = this._totalRaceTime;
		this._nosDuration = this._carEngine.CarNOS.GetTotalDuration();
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x00034A3C File Offset: 0x00032C3C
	public void Turn()
	{
		if (this._driftState == PlayerController.DRIFT_STATE.DRIFTING)
		{
			switch (this._curTurnType)
			{
			case PlayerController.TURN_TYPE.R90:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.L90:
				this._carEngine.TurnLeft(CarEngine.TURN_ANGLE.TURN_90);
				this.DriftBtnPressed = false;
				break;
			case PlayerController.TURN_TYPE.R180:
				this._carEngine.TurnRight(CarEngine.TURN_ANGLE.TURN_180);
				this.DriftBtnPressed = false;
				break;
			}
			if (!this._isAI)
			{
				global::EB.Sequence.Component.Activate(base.gameObject, "OnDriftStart", typeof(SequenceEvent_GameEvent));
			}
			this.SetDriftStart(this._curTurnType);
		}
		else if (!this._isAI)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, "DriftExit", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x00007D3F File Offset: 0x00005F3F
	private void SetDriftStart(PlayerController.TURN_TYPE theTurn)
	{
		this._driftStartTime = global::UnityEngine.Time.time;
		this._lastTurnType = theTurn;
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x06000796 RID: 1942 RVA: 0x00007D53 File Offset: 0x00005F53
	// (set) Token: 0x06000795 RID: 1941 RVA: 0x00034B1C File Offset: 0x00032D1C
	public int TotalHeistGates
	{
		get
		{
			return this._playerHeistGateTimeList.Count;
		}
		set
		{
			this._playerHeistGateTimeList = new List<float>();
			for (int i = 0; i < value; i++)
			{
				this._playerHeistGateTimeList.Add(0f);
			}
		}
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00007D60 File Offset: 0x00005F60
	public void IncrementTotalHeistGatesPassed()
	{
		this._playerHeistGateTimeList[this._totalHeistGatesPassed] = this._totalRaceTime;
		this._totalHeistGatesPassed++;
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000798 RID: 1944 RVA: 0x00007D87 File Offset: 0x00005F87
	public bool BrakeVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000799 RID: 1945 RVA: 0x00007D87 File Offset: 0x00005F87
	public bool GasPedalForDriftVisible
	{
		get
		{
			return this._driftState != PlayerController.DRIFT_STATE.NONE;
		}
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00007D9B File Offset: 0x00005F9B
	public float GetDriftMissCornerPercentToBrake()
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DriftMissCornerPercentToBrake180;
		}
		return Tuning.Instance.DriftMissCornerPercentToBrake;
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x00007DBE File Offset: 0x00005FBE
	public float GetDriftMultiplier(PlayerController.DRIFT_TYPE driftType)
	{
		if (this.TurnType == PlayerController.TURN_TYPE.R180)
		{
			return Tuning.Instance.DRIFT_180_MULTIPLIER[(int)driftType];
		}
		return Tuning.Instance.DRIFT_90_MULTIPLIER[(int)driftType];
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00007DE5 File Offset: 0x00005FE5
	public static float GetStartShiftTimeConstant(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.START_SHIFT_TIME_CONSTANTS[(int)startShiftQuality];
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00007DF3 File Offset: 0x00005FF3
	public static float GetTotalSkiddingTime(PlayerController.START_SHIFT_QUALITY startShiftQuality)
	{
		return Tuning.Instance.TOTAL_SKIDDING_TIME[(int)startShiftQuality];
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x0600079E RID: 1950 RVA: 0x00034B58 File Offset: 0x00032D58
	public float DriftTotalTurnProgress
	{
		get
		{
			if (this._carEngine == null)
			{
				return 0f;
			}
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return 100f * (this._carEngine.CarAngle - this._carEngine.StartingTurnAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle);
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x0600079F RID: 1951 RVA: 0x00034BD4 File Offset: 0x00032DD4
	public float DriftDeltaTurnProgress
	{
		get
		{
			if (this._carEngine.AngleToReach == this._carEngine.StartingTurnAngle)
			{
				return 0f;
			}
			return Mathf.Abs(100f * (this._carEngine.CarAngle - this._carEngine.PrevCarAngle) / (this._carEngine.AngleToReach - this._carEngine.StartingTurnAngle));
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00034C40 File Offset: 0x00032E40
	public float DriftDeltaTimeSinceCompletion
	{
		get
		{
			return this._driftTimeSinceCompletion - this._previousDriftTimeSinceCompletion;
		}
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x00007E01 File Offset: 0x00006001
	public void ResetDriftValues()
	{
		this._driftQuality = 0f;
		this._driftTimeSinceCompletion = 0f;
		this._previousDriftTimeSinceCompletion = 0f;
	}

	// Token: 0x0400074D RID: 1869
	private const float METER_PER_SEC_TO_MPH = 2.23694f;

	// Token: 0x0400074E RID: 1870
	private const float METER_PER_SEC_TO_KMH = 3.6f;

	// Token: 0x0400074F RID: 1871
	public int _driftLight;

	// Token: 0x04000750 RID: 1872
	public bool _updateDriftLights = true;

	// Token: 0x04000751 RID: 1873
	public float _timeSinceDriftCorrectionCompletion;

	// Token: 0x04000752 RID: 1874
	[NonSerialized]
	public float SpeedTrapTopSpeed;

	// Token: 0x04000753 RID: 1875
	[NonSerialized]
	public float SpeedTrapTopSpeedMph;

	// Token: 0x04000754 RID: 1876
	[NonSerialized]
	public float SpeedTrapTopSpeedKph;

	// Token: 0x04000755 RID: 1877
	public Dictionary<float, float> TimeAtDistance;

	// Token: 0x04000756 RID: 1878
	public float LastDistanceMeasured;

	// Token: 0x04000757 RID: 1879
	private PlayerController.DRIFT_STATE _driftState;

	// Token: 0x04000758 RID: 1880
	private PlayerController.DRIFT_TYPE _pressedDriftType;

	// Token: 0x04000759 RID: 1881
	private PlayerController.RACE_STATE _raceState;

	// Token: 0x0400075A RID: 1882
	private CarEngine _carEngine;

	// Token: 0x0400075B RID: 1883
	private CarController _carController;

	// Token: 0x0400075C RID: 1884
	private PlayerController.TURN_TYPE _curTurnType;

	// Token: 0x0400075D RID: 1885
	private PlayerController.SWERVE_TYPE _curSwerveType;

	// Token: 0x0400075E RID: 1886
	private PlayerController.GAME_MODE _curGameMode;

	// Token: 0x0400075F RID: 1887
	private bool _completedRaceSuccessfully;

	// Token: 0x04000760 RID: 1888
	private bool _onLastCorner;

	// Token: 0x04000761 RID: 1889
	private float _initialYawAmount;

	// Token: 0x04000762 RID: 1890
	private PlayerController.START_QUALITY _startQuality;

	// Token: 0x04000763 RID: 1891
	private float _driftStartTime;

	// Token: 0x04000764 RID: 1892
	private float _driftEndTime;

	// Token: 0x04000765 RID: 1893
	private PlayerController.TURN_TYPE _lastTurnType;

	// Token: 0x04000766 RID: 1894
	private int _numShiftPerfect;

	// Token: 0x04000767 RID: 1895
	private int _numShiftGreat;

	// Token: 0x04000768 RID: 1896
	private int _numDriftPerfect;

	// Token: 0x04000769 RID: 1897
	private int _numDriftGreat;

	// Token: 0x0400076A RID: 1898
	private int _numShiftLate;

	// Token: 0x0400076B RID: 1899
	private int _numShiftGood;

	// Token: 0x0400076C RID: 1900
	private int _numShiftEarly;

	// Token: 0x0400076D RID: 1901
	private int _numDriftMissed;

	// Token: 0x0400076E RID: 1902
	private int _numDriftGood;

	// Token: 0x0400076F RID: 1903
	private int _numDriftEarly;

	// Token: 0x04000770 RID: 1904
	private int _numDriftBoost;

	// Token: 0x04000771 RID: 1905
	private int _nosGear = -1;

	// Token: 0x04000772 RID: 1906
	private int _doubleNosGear = -1;

	// Token: 0x04000773 RID: 1907
	private float _nosTime = -1f;

	// Token: 0x04000774 RID: 1908
	private float _doubleNosTime = -1f;

	// Token: 0x04000775 RID: 1909
	private float _nosDuration;

	// Token: 0x04000776 RID: 1910
	private float _zeroToSixtyTimeMPH;

	// Token: 0x04000777 RID: 1911
	private float _zeroToOneHundredTimeMPH;

	// Token: 0x04000778 RID: 1912
	private float _zeroToOneHundredTimeKMH;

	// Token: 0x04000779 RID: 1913
	private float _zeroToOneSixtyTimeKMH;

	// Token: 0x0400077A RID: 1914
	private float _finishTime;

	// Token: 0x0400077B RID: 1915
	private float _topSpeed;

	// Token: 0x0400077C RID: 1916
	private float[] _lapTimes;

	// Token: 0x0400077D RID: 1917
	private ArrayList _driftBonuses = new ArrayList();

	// Token: 0x0400077E RID: 1918
	private ArrayList _averageDriftSpeeds = new ArrayList();

	// Token: 0x0400077F RID: 1919
	private TaxiCarController.COLLISION_TYPE _collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;

	// Token: 0x04000780 RID: 1920
	private int _totalHeistGatesPassed;

	// Token: 0x04000781 RID: 1921
	private float _curHeistGateTotalTime;

	// Token: 0x04000782 RID: 1922
	private List<float> _playerHeistGateTimeList = new List<float>();

	// Token: 0x04000783 RID: 1923
	private float _totalRaceTime;

	// Token: 0x04000784 RID: 1924
	private bool _driftBtnPressed;

	// Token: 0x04000785 RID: 1925
	private bool _driftThrottleInGreenZone;

	// Token: 0x04000786 RID: 1926
	private float _currentDriftEntryPercent;

	// Token: 0x04000787 RID: 1927
	private GameObject _driftStartTrigger;

	// Token: 0x04000788 RID: 1928
	private float _driftStartDistance;

	// Token: 0x04000789 RID: 1929
	private AnimationCurve _driftYawCurve;

	// Token: 0x0400078A RID: 1930
	private AnimationCurve _driftWheelCurve;

	// Token: 0x0400078B RID: 1931
	private float _driftValue;

	// Token: 0x0400078C RID: 1932
	private float _driftQuality;

	// Token: 0x0400078D RID: 1933
	private float _driftTimeSinceCompletion;

	// Token: 0x0400078E RID: 1934
	private float _previousDriftTimeSinceCompletion;

	// Token: 0x0400078F RID: 1935
	private bool _startedDriftMode;

	// Token: 0x04000790 RID: 1936
	private int _currentLap;

	// Token: 0x04000791 RID: 1937
	private bool _nosUsed;

	// Token: 0x04000792 RID: 1938
	private bool _doubleNosUsed;

	// Token: 0x04000793 RID: 1939
	private bool _superNOSUsed;

	// Token: 0x04000794 RID: 1940
	private bool _isAI;

	// Token: 0x04000795 RID: 1941
	private PlayerController.START_SHIFT_QUALITY _startShiftQuality = PlayerController.START_SHIFT_QUALITY.LATE;

	// Token: 0x02000169 RID: 361
	public enum RACE_STATE
	{
		// Token: 0x04000797 RID: 1943
		NOT_STARTED,
		// Token: 0x04000798 RID: 1944
		STARTED,
		// Token: 0x04000799 RID: 1945
		FINISHED
	}

	// Token: 0x0200016A RID: 362
	public enum GAME_MODE
	{
		// Token: 0x0400079B RID: 1947
		SHIFTING,
		// Token: 0x0400079C RID: 1948
		DRIFTING
	}

	// Token: 0x0200016B RID: 363
	public enum DRIFT_STATE
	{
		// Token: 0x0400079E RID: 1950
		NONE,
		// Token: 0x0400079F RID: 1951
		ENTERING_DRIFT_ZONE,
		// Token: 0x040007A0 RID: 1952
		ENTERING_HIGHLIGHTED_ZONE,
		// Token: 0x040007A1 RID: 1953
		EXITING_HIGHLIGHTED_ZONE,
		// Token: 0x040007A2 RID: 1954
		DRIFTING
	}

	// Token: 0x0200016C RID: 364
	public enum DRIFT_TYPE
	{
		// Token: 0x040007A4 RID: 1956
		POOR,
		// Token: 0x040007A5 RID: 1957
		GOOD,
		// Token: 0x040007A6 RID: 1958
		GREAT,
		// Token: 0x040007A7 RID: 1959
		PERFECT,
		// Token: 0x040007A8 RID: 1960
		MISS,
		// Token: 0x040007A9 RID: 1961
		NO_BUTTON_PRESS,
		// Token: 0x040007AA RID: 1962
		NONE
	}

	// Token: 0x0200016D RID: 365
	public enum TURN_TYPE
	{
		// Token: 0x040007AC RID: 1964
		R90,
		// Token: 0x040007AD RID: 1965
		L90,
		// Token: 0x040007AE RID: 1966
		R180
	}

	// Token: 0x0200016E RID: 366
	public enum SWERVE_TYPE
	{
		// Token: 0x040007B0 RID: 1968
		NONE,
		// Token: 0x040007B1 RID: 1969
		LEFT,
		// Token: 0x040007B2 RID: 1970
		RIGHT
	}

	// Token: 0x0200016F RID: 367
	public enum START_SHIFT_QUALITY
	{
		// Token: 0x040007B4 RID: 1972
		EARLY,
		// Token: 0x040007B5 RID: 1973
		GOOD,
		// Token: 0x040007B6 RID: 1974
		GREAT,
		// Token: 0x040007B7 RID: 1975
		PERFECT,
		// Token: 0x040007B8 RID: 1976
		LATE
	}

	// Token: 0x02000170 RID: 368
	public enum START_QUALITY
	{
		// Token: 0x040007BA RID: 1978
		POOR,
		// Token: 0x040007BB RID: 1979
		GREAT,
		// Token: 0x040007BC RID: 1980
		PERFECT
	}
}
