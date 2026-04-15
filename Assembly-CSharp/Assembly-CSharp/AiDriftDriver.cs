using System;
using EB;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class AiDriftDriver : MonoBehaviour
{
	// Token: 0x0600010D RID: 269 RVA: 0x00002D81 File Offset: 0x00000F81
	private void Start()
	{
		this.Initialize();
	}

	// Token: 0x1700002E RID: 46
	// (get) Token: 0x0600010E RID: 270 RVA: 0x00002D89 File Offset: 0x00000F89
	// (set) Token: 0x0600010F RID: 271 RVA: 0x000174EC File Offset: 0x000156EC
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
			switch (this._difficulty)
			{
			case UserSettings.DIFFICULTY.NOVICE:
				this._driftEntranceValue = Tuning.Instance.DifficultyNoviceDrift;
				break;
			case UserSettings.DIFFICULTY.EASY:
				this._driftEntranceValue = Tuning.Instance.DifficultyEasyDrift;
				break;
			case UserSettings.DIFFICULTY.MEDIUM:
				this._driftEntranceValue = Tuning.Instance.DifficultyMediumDrift;
				break;
			case UserSettings.DIFFICULTY.HARD:
			case UserSettings.DIFFICULTY.EXPERT:
				this._driftEntranceValue = Tuning.Instance.DifficultyHardDrift;
				break;
			}
		}
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00002D91 File Offset: 0x00000F91
	private void Update()
	{
		if (this._playerController.DriftState == PlayerController.DRIFT_STATE.EXITING_HIGHLIGHTED_ZONE)
		{
			this._playerController.CurrentDriftEntryPercent = this._driftEntranceValue;
			this._playerController.DriftValue = 1f;
		}
	}

	// Token: 0x06000111 RID: 273 RVA: 0x0001757C File Offset: 0x0001577C
	public void Initialize()
	{
		this._carEngine = base.gameObject.GetComponent<CarEngine>();
		this._playerController = base.gameObject.GetComponent<PlayerController>();
		GameObject @object = Util.GetObject(base.gameObject, "Collider", true);
		if (@object == null)
		{
			global::UnityEngine.Debug.LogError(base.gameObject.name + " does not have Collider on it!");
		}
		@object.tag = "AI";
		this.Difficulty = this._difficulty;
	}

	// Token: 0x040000DA RID: 218
	private CarEngine _carEngine;

	// Token: 0x040000DB RID: 219
	private PlayerController _playerController;

	// Token: 0x040000DC RID: 220
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.HARD;

	// Token: 0x040000DD RID: 221
	private float _driftEntranceValue;
}
