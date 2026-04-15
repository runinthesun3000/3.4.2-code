using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020002A9 RID: 681
public class GameCenterChallengeActiveChallengesUI : MonoBehaviour
{
	// Token: 0x06001127 RID: 4391 RVA: 0x0000CC56 File Offset: 0x0000AE56
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
	}

	// Token: 0x06001128 RID: 4392 RVA: 0x0006D908 File Offset: 0x0006BB08
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonOK");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnOk;
		}
		this.Init(GameCenterChallengeManager.Instance.ActiveChallengeData);
	}

	// Token: 0x06001129 RID: 4393 RVA: 0x0006D95C File Offset: 0x0006BB5C
	public void Init(List<GameCenterChallengeManager.Challenge> challenges)
	{
		foreach (GameCenterChallengeManager.Challenge challenge in challenges)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.challengerPrefab);
			GameCenterChallengeChallengerItem component = gameObject.GetComponent<GameCenterChallengeChallengerItem>();
			component.Initialize(challenge, new global::EB.Action<GameObject>(this.UpdateList));
		}
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, challenges.Count == 0);
		this._grid.repositionNow = true;
	}

	// Token: 0x0600112A RID: 4394 RVA: 0x0006DA0C File Offset: 0x0006BC0C
	private void UpdateList(GameObject caller)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "LabelNoChallenges");
		NGUITools.SetActive(objectExactMatch, this._grid.transform.childCount <= 1);
		global::UnityEngine.Object.Destroy(caller);
		this._grid.Invoke("Reposition", 0.1f);
	}

	// Token: 0x0600112B RID: 4395 RVA: 0x0000BE31 File Offset: 0x0000A031
	private void OnOk(GameObject caller)
	{
		ScreenManager.Instance.ClosePopup();
	}

	// Token: 0x0400123A RID: 4666
	public GameObject challengerPrefab;

	// Token: 0x0400123B RID: 4667
	private UIGrid _grid;
}
