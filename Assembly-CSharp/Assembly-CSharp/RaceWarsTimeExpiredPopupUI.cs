using System;
using EB;
using UnityEngine;

// Token: 0x0200033B RID: 827
public class RaceWarsTimeExpiredPopupUI : PopupScript
{
	// Token: 0x060015AD RID: 5549 RVA: 0x0008F294 File Offset: 0x0008D494
	protected override void OnAwake()
	{
		this._playerInfo = RaceWarsManager.Instance.PlayerInfo;
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this.currentStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_Streak"));
		this.updatedStreakLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Label_UpdatedStreak"));
		this.currentStreakLabel.text = this._playerInfo.currentStreak.ToString();
		int num = Mathf.FloorToInt((float)this._playerInfo.currentStreak / 3f) * 3;
		this.updatedStreakLabel.text = num.ToString();
		base.OnAwake();
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x0000F256 File Offset: 0x0000D456
	protected override void OnStart()
	{
		if (ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			ScreenManager.Instance.CloseScreen("RaceWarsChallengePopupUI");
		}
		base.OnStart();
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x0000F281 File Offset: 0x0000D481
	private void OnOkClicked()
	{
		RaceWarsManager.Instance.ReportTimeOut();
		this.OnClose();
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x0000EC0A File Offset: 0x0000CE0A
	protected override void OnClose()
	{
		base.OnClose();
	}

	// Token: 0x04001724 RID: 5924
	private RaceWarsManager.RaceWarsPlayerInfo _playerInfo;

	// Token: 0x04001725 RID: 5925
	private RaceWarsManager.ChallengeInfo _challengeInfo;

	// Token: 0x04001726 RID: 5926
	private UILabel currentStreakLabel;

	// Token: 0x04001727 RID: 5927
	private UILabel updatedStreakLabel;

	// Token: 0x04001728 RID: 5928
	public static bool _timeoutOpen;
}
