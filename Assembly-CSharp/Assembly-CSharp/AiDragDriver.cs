using System;
using EB;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class AiDragDriver : MonoBehaviour
{
	// Token: 0x06000101 RID: 257 RVA: 0x00002CEE File Offset: 0x00000EEE
	private void Start()
	{
		this.Initialize();
	}

	// Token: 0x1700002C RID: 44
	// (get) Token: 0x06000102 RID: 258 RVA: 0x00002CF6 File Offset: 0x00000EF6
	// (set) Token: 0x06000103 RID: 259 RVA: 0x00002CFE File Offset: 0x00000EFE
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
		}
	}

	// Token: 0x06000104 RID: 260 RVA: 0x00002D07 File Offset: 0x00000F07
	private void Update()
	{
		if (!RaceManager.Instance.RaceStarted)
		{
			return;
		}
		this.ShiftIfNeeded();
		this.ApplyNOS();
		this.ApplyDoubleNOS();
	}

	// Token: 0x1700002D RID: 45
	// (get) Token: 0x06000105 RID: 261 RVA: 0x00002D2B File Offset: 0x00000F2B
	// (set) Token: 0x06000106 RID: 262 RVA: 0x00002D33 File Offset: 0x00000F33
	public bool UseNOS
	{
		get
		{
			return this._useNOS;
		}
		set
		{
			this._useNOS = value;
		}
	}

	// Token: 0x06000107 RID: 263 RVA: 0x000171F4 File Offset: 0x000153F4
	public void Initialize()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._launchController = base.gameObject.GetComponent<LaunchController>();
		GameObject @object = Util.GetObject(base.gameObject, "Collider", true);
		if (@object == null)
		{
			global::UnityEngine.Debug.LogError(base.gameObject.name + " does not have Collider on it!");
		}
		@object.tag = "AI";
		this._gearToUseNOS = this.GetGearToUseNOS();
	}

	// Token: 0x06000108 RID: 264 RVA: 0x00017274 File Offset: 0x00015474
	public void ShiftIfNeeded()
	{
		if (this._launchController != null && this._launchController.Skidding)
		{
			return;
		}
		if (this._carEngine.EBraking)
		{
			if (!this._carEngine.AutoShift)
			{
				this._carEngine.AutoShift = true;
			}
			return;
		}
		if (this._carEngine.AutoShift)
		{
			this._carEngine.AutoShift = false;
		}
		float num = this._carEngine.PerfectShiftRPM;
		if (num == 0f)
		{
			num = this._carEngine.RPMRedZone;
		}
		switch (this._difficulty)
		{
		case UserSettings.DIFFICULTY.NOVICE:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyNoviceShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.EASY:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyEasyShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.MEDIUM:
			if (this._carEngine.RPM >= num - Tuning.Instance.DifficultyMediumShiftRPM)
			{
				this._carEngine.ShiftUp();
			}
			break;
		case UserSettings.DIFFICULTY.HARD:
		case UserSettings.DIFFICULTY.EXPERT:
		{
			float num2 = 0f;
			if (Application.isPlaying)
			{
				num2 = Tuning.Instance.DifficultyHardShiftRPM;
			}
			if (this._carEngine.RPM >= num - num2)
			{
				this._carEngine.ShiftUp();
			}
			break;
		}
		}
	}

	// Token: 0x06000109 RID: 265 RVA: 0x00002D3C File Offset: 0x00000F3C
	public void ApplyNOS()
	{
		if (!this._useNOS)
		{
			return;
		}
		if (this._carEngine.Gear == this._gearToUseNOS)
		{
			this._carEngine.ApplyNOS();
			this._useNOS = false;
		}
	}

	// Token: 0x0600010A RID: 266 RVA: 0x000173F8 File Offset: 0x000155F8
	public void ApplyDoubleNOS()
	{
		bool enableAiDoubleNOS = RaceManager.Instance.EnableAiDoubleNOS;
		if (this._useNOS || !this._useDoubleNOS || !enableAiDoubleNOS)
		{
			return;
		}
		if (this._carEngine.Gear >= this._gearToUseNOS && !this._carEngine.CarNOS.UsingNOS)
		{
			this._carEngine.ApplyDoubleNOS();
			this._useDoubleNOS = false;
		}
	}

	// Token: 0x0600010B RID: 267 RVA: 0x0001746C File Offset: 0x0001566C
	private int GetGearToUseNOS()
	{
		for (int i = 0; i < this._carEngine.CarNOS._NosGearRatio.Length; i++)
		{
			if (this._carEngine.CarNOS._NosGearRatio[i] == 1f)
			{
				return i;
			}
		}
		global::EB.Debug.LogError("At least one gear to NOS ratio needs to be set to 1 for " + base.gameObject.transform.parent.parent.name, new object[0]);
		return 2;
	}

	// Token: 0x040000D4 RID: 212
	private CarEngine _carEngine;

	// Token: 0x040000D5 RID: 213
	private LaunchController _launchController;

	// Token: 0x040000D6 RID: 214
	private bool _useNOS = true;

	// Token: 0x040000D7 RID: 215
	private bool _useDoubleNOS = true;

	// Token: 0x040000D8 RID: 216
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.HARD;

	// Token: 0x040000D9 RID: 217
	private int _gearToUseNOS = 2;
}
