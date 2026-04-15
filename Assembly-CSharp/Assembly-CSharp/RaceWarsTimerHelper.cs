using System;
using EB;
using UnityEngine;

// Token: 0x0200033C RID: 828
public class RaceWarsTimerHelper : MonoBehaviour
{
	// Token: 0x060015B2 RID: 5554 RVA: 0x0000F293 File Offset: 0x0000D493
	private void Start()
	{
		this._challengeInfo = RaceWarsManager.Instance.RWChallengeInfo;
		this._timerLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Timer_Label"));
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
	private void Update()
	{
		this.UpdateTimerLabel();
	}

	// Token: 0x060015B4 RID: 5556 RVA: 0x0008F34C File Offset: 0x0008D54C
	private void UpdateTimerLabel()
	{
		if (RaceWarsManager.Instance.RWChallengeInfo == null)
		{
			return;
		}
		if ((float)RaceWarsManager.Instance.RWChallengeInfo.GetChallengeTimeRemaining() > 0f)
		{
			string text = Localizer.FormatTime(this._challengeInfo.GetChallengeTimeRemaining(), true);
			if (this._timerLabel != null && !string.IsNullOrEmpty(text))
			{
				UIUtils.SetLabelContents(this._timerLabel.gameObject, text);
			}
		}
		else if ((ScreenManager.Instance.IsScreenOpen("GarageUI") || ScreenManager.Instance.IsScreenOpen("MapUI")) && !ScreenManager.Instance.IsScreenOpen("RaceWarsChallengePopupUI"))
		{
			NGUITools.SetActive(base.gameObject, false);
		}
	}

	// Token: 0x04001729 RID: 5929
	private UILabel _timerLabel;

	// Token: 0x0400172A RID: 5930
	private RaceWarsManager.ChallengeInfo _challengeInfo;
}
