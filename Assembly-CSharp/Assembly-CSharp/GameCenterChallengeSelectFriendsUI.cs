using System;
using System.Collections.Generic;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020002AD RID: 685
public class GameCenterChallengeSelectFriendsUI : MonoBehaviour
{
	// Token: 0x17000303 RID: 771
	// (get) Token: 0x0600113F RID: 4415 RVA: 0x0000CCEC File Offset: 0x0000AEEC
	// (set) Token: 0x06001140 RID: 4416 RVA: 0x0006DF08 File Offset: 0x0006C108
	private bool ChallengeAllowed
	{
		get
		{
			return this._challengeAllowed;
		}
		set
		{
			this._challengeAllowed = value;
			float num = ((!this._challengeAllowed) ? 0.1f : 1f);
			if (this._challengeButtonBg != null)
			{
				this._challengeButtonBg.alpha = num;
			}
			if (this._challengeButtonLbl != null)
			{
				this._challengeButtonLbl.alpha = num;
			}
		}
	}

	// Token: 0x06001141 RID: 4417 RVA: 0x0006DF74 File Offset: 0x0006C174
	private void Awake()
	{
		this._grid = Util.GetObjectExactMatch(base.gameObject, "Grid").GetComponent<UIGrid>();
		this._friends = new List<GameCenterChallengeFriendItem>();
		this._processingInput = false;
		this._challengeAllowed = false;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch != null)
		{
			this._challengeButtonBg = Util.GetObjectExactMatch(objectExactMatch, "Background").GetComponent<UIWidget>();
			this._challengeButtonLbl = Util.GetObjectExactMatch(objectExactMatch, "Label").GetComponent<UILabel>();
		}
	}

	// Token: 0x06001142 RID: 4418 RVA: 0x0006E000 File Offset: 0x0006C200
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonCancel");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineToChallenge;
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "ButtonChallenge");
		if (objectExactMatch2 != null)
		{
			ButtonScript buttonScript2 = Util.FindComponent<ButtonScript>(objectExactMatch2);
			buttonScript2.onButtonClick += this.OnChallenge;
		}
	}

	// Token: 0x06001143 RID: 4419 RVA: 0x0006E07C File Offset: 0x0006C27C
	public void Init(bool isAchievement, List<IUserProfile> challengeableFriends, global::EB.Action<List<IUserProfile>, string> callback)
	{
		this._callback = callback;
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Input");
		this.message = objectExactMatch.GetComponent<UIInput>();
		string text = ((!isAchievement) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_SCORE", new object[0]) : Localizer.Format("ID_UI_GAMECENTERCHALLENGE_DEFAULT_MSG_ACHIEVEMENT", new object[0]));
		this.message.text = text;
		this.message.defaultText = text;
		foreach (IUserProfile userProfile in challengeableFriends)
		{
			GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this.friendPrefab);
			GameCenterChallengeFriendItem component = gameObject.GetComponent<GameCenterChallengeFriendItem>();
			component.Initialize(userProfile, new global::EB.Action(this.UpdateSelectedCount));
			this._friends.Add(component);
		}
		this._grid.repositionNow = true;
	}

	// Token: 0x06001144 RID: 4420 RVA: 0x0000CCF4 File Offset: 0x0000AEF4
	private void OnDeclineToChallenge(GameObject caller)
	{
		if (!this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			this._callback(null, null);
		}
	}

	// Token: 0x06001145 RID: 4421 RVA: 0x0006E180 File Offset: 0x0006C380
	private void UpdateSelectedCount()
	{
		List<IUserProfile> list = new List<IUserProfile>();
		foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
		{
			if (gameCenterChallengeFriendItem.Selected)
			{
				this.ChallengeAllowed = true;
				return;
			}
		}
		this.ChallengeAllowed = false;
	}

	// Token: 0x06001146 RID: 4422 RVA: 0x0006E1F8 File Offset: 0x0006C3F8
	private void OnChallenge(GameObject caller)
	{
		if (this.ChallengeAllowed && !this._processingInput && this._callback != null)
		{
			this._processingInput = true;
			List<IUserProfile> list = new List<IUserProfile>();
			foreach (GameCenterChallengeFriendItem gameCenterChallengeFriendItem in this._friends)
			{
				if (gameCenterChallengeFriendItem.Selected)
				{
					list.Add(gameCenterChallengeFriendItem.UserProfile);
				}
			}
			this._callback(list, this.message.text);
		}
	}

	// Token: 0x04001246 RID: 4678
	public GameObject friendPrefab;

	// Token: 0x04001247 RID: 4679
	private UIGrid _grid;

	// Token: 0x04001248 RID: 4680
	private List<GameCenterChallengeFriendItem> _friends;

	// Token: 0x04001249 RID: 4681
	private UIWidget _challengeButtonBg;

	// Token: 0x0400124A RID: 4682
	private UILabel _challengeButtonLbl;

	// Token: 0x0400124B RID: 4683
	private bool _processingInput;

	// Token: 0x0400124C RID: 4684
	private bool _challengeAllowed;

	// Token: 0x0400124D RID: 4685
	private global::EB.Action<List<IUserProfile>, string> _callback;

	// Token: 0x0400124E RID: 4686
	private UIInput message;
}
