using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000179 RID: 377
public class TutorialManager : MonoBehaviour
{
	// Token: 0x1700016F RID: 367
	// (get) Token: 0x06000807 RID: 2055 RVA: 0x000080F2 File Offset: 0x000062F2
	// (set) Token: 0x06000808 RID: 2056 RVA: 0x000080F9 File Offset: 0x000062F9
	public static TutorialManager Instance { get; set; }

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x06000809 RID: 2057 RVA: 0x00008101 File Offset: 0x00006301
	public int CurrentTutorialId
	{
		get
		{
			return this._currentActiveTutorial;
		}
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00008109 File Offset: 0x00006309
	private void Awake()
	{
		TutorialManager.Instance = this;
		base.useGUILayout = false;
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x0000811E File Offset: 0x0000631E
	public void ActivateNextAvailableTutorial(int tutorialID)
	{
		if (tutorialID > 16)
		{
			this._currentActiveTutorial = 0;
			return;
		}
		this._currentActiveTutorial = tutorialID;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00008137 File Offset: 0x00006337
	public bool IsTutorialCompleted()
	{
		return Profile.Instance.LastCompletedTutorialId >= 16;
	}

	// Token: 0x0600080D RID: 2061 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Update()
	{
	}

	// Token: 0x0600080E RID: 2062 RVA: 0x00037C30 File Offset: 0x00035E30
	public static string GetTutorialRaceId(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
		case 3:
			return "tutorial_01";
		case 4:
		case 5:
			return "tutorial_02";
		case 10:
			return "e_drift_ladder_01";
		case 13:
			return "e_story_01";
		}
		return string.Empty;
	}

	// Token: 0x0600080F RID: 2063 RVA: 0x00037CA0 File Offset: 0x00035EA0
	public static int GetCorrectedLastCompletedTutorialID(int tutorialID)
	{
		switch (tutorialID)
		{
		case 1:
		case 2:
			return 0;
		case 4:
		case 5:
			return 3;
		case 9:
			return 8;
		case 10:
			return 9;
		case 12:
			return 11;
		}
		return tutorialID;
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x0000814A File Offset: 0x0000634A
	public bool IsArrowEnabled(string id)
	{
		return this.arrowsRequested.Contains(id);
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00008158 File Offset: 0x00006358
	public void EnableArrow(string id, bool bState)
	{
		if (bState)
		{
			if (!this.arrowsRequested.Contains(id))
			{
				this.arrowsRequested.Add(id);
			}
		}
		else
		{
			this.arrowsRequested.Remove(id);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x06000812 RID: 2066 RVA: 0x00037CFC File Offset: 0x00035EFC
	private List<UITutorialArrow> GetList(string id)
	{
		List<UITutorialArrow> list = null;
		if (!this.activeIds.TryGetValue(id, out list))
		{
			list = new List<UITutorialArrow>();
			this.activeIds[id] = list;
		}
		return list;
	}

	// Token: 0x06000813 RID: 2067 RVA: 0x00037D34 File Offset: 0x00035F34
	public void RegisterArrow(string id, UITutorialArrow arrow)
	{
		if (string.IsNullOrEmpty(id))
		{
			return;
		}
		List<UITutorialArrow> list = this.GetList(id);
		if (!list.Contains(arrow))
		{
			list.Add(arrow);
		}
		this.ProcessArrow(id);
	}

	// Token: 0x06000814 RID: 2068 RVA: 0x00037D70 File Offset: 0x00035F70
	public void UnRegisterArrow(string id, UITutorialArrow arrow)
	{
		List<UITutorialArrow> list = this.GetList(id);
		list.Remove(arrow);
		if (list.Count == 0)
		{
			this.activeIds.Remove(id);
		}
	}

	// Token: 0x06000815 RID: 2069 RVA: 0x00037DA8 File Offset: 0x00035FA8
	public void ProcessArrow(string id)
	{
		List<UITutorialArrow> list = this.GetList(id);
		bool flag = this.arrowsRequested.Contains(id);
		foreach (UITutorialArrow uitutorialArrow in list)
		{
			if (uitutorialArrow != null)
			{
				if (flag)
				{
					uitutorialArrow.ShowArrow();
				}
				else
				{
					uitutorialArrow.HideArrow();
				}
			}
		}
	}

	// Token: 0x04000825 RID: 2085
	public const int TOTAL_TUTORIALS = 16;

	// Token: 0x04000826 RID: 2086
	private int _currentActiveTutorial;

	// Token: 0x04000827 RID: 2087
	private Dictionary<string, List<UITutorialArrow>> activeIds = new Dictionary<string, List<UITutorialArrow>>();

	// Token: 0x04000828 RID: 2088
	private List<string> arrowsRequested = new List<string>();

	// Token: 0x0200017A RID: 378
	public enum TUTORIAL_UI_ELEMENTS
	{
		// Token: 0x0400082B RID: 2091
		None,
		// Token: 0x0400082C RID: 2092
		BG,
		// Token: 0x0400082D RID: 2093
		PERFECT_RPM_ARROW,
		// Token: 0x0400082E RID: 2094
		PERFECT_SHIFT_RPM_ARROW,
		// Token: 0x0400082F RID: 2095
		MESSAGE,
		// Token: 0x04000830 RID: 2096
		GEAR_ARROW,
		// Token: 0x04000831 RID: 2097
		NOS_ARROW,
		// Token: 0x04000832 RID: 2098
		PROMPT,
		// Token: 0x04000833 RID: 2099
		WELCOME,
		// Token: 0x04000834 RID: 2100
		INSTRUCTION,
		// Token: 0x04000835 RID: 2101
		BLOCKER_BG
	}
}
