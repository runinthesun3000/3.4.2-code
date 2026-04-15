using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020002AC RID: 684
public class GameCenterChallengePopupUI : PopupScript
{
	// Token: 0x06001137 RID: 4407 RVA: 0x0000CCC2 File Offset: 0x0000AEC2
	public void SetAchievementData(IAchievementDescription achievementData)
	{
		this._achievementData = achievementData;
	}

	// Token: 0x06001138 RID: 4408 RVA: 0x0000CCCB File Offset: 0x0000AECB
	public void SetScoreData(GameCenterChallengeManager.Leaderboard lb, int score)
	{
		this._leaderboard = lb;
		this._score = score;
	}

	// Token: 0x06001139 RID: 4409 RVA: 0x0006DD2C File Offset: 0x0006BF2C
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonNo");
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
		UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
		UILabel component2 = Util.GetObjectExactMatch(base.gameObject, "LabelPopupTitle").GetComponent<UILabel>();
		UILabel component3 = Util.GetObjectExactMatch(base.gameObject, "LabelSubtitle").GetComponent<UILabel>();
		UILabel component4 = Util.GetObjectExactMatch(base.gameObject, "LabelDesc").GetComponent<UILabel>();
		if (this._achievementData != null)
		{
			component.mainTexture = this._achievementData.image;
			component2.text = "ID_UI_GAMECENTERCHALLENGE_ACHIEVEMENT";
			component3.text = this._achievementData.title;
			component4.text = this._achievementData.achievedDescription;
		}
		else if (this._leaderboard != null)
		{
			component2.text = "ID_UI_GAMECENTERCHALLENGE_SCORE";
			component3.text = this._leaderboard.title;
			component4.text = Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_DESC", new object[] { Localizer.FormatTimeHundredthsSeconds(this._score) });
			TexturePoolManager.Instance.LoadTexture("ui_misc/leaderboard_challenge", this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
		}
		else
		{
			global::UnityEngine.Debug.LogError("Neither achievement nor score? What kind of challenge is this?");
		}
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x0006DECC File Offset: 0x0006C0CC
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "ThumbnailTexture").GetComponent<UITexture>();
			component.mainTexture = texture;
			component.MakePixelPerfect();
		}
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x0000C2CE File Offset: 0x0000A4CE
	private void OnDeclineToChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.CANCEL;
		base.ClosePopup();
	}

	// Token: 0x0600113C RID: 4412 RVA: 0x0000C247 File Offset: 0x0000A447
	private void OnChallenge(GameObject caller)
	{
		this._pressedButton = PopupScript.CALLBACK_BUTTON.OK;
		base.ClosePopup();
	}

	// Token: 0x0600113D RID: 4413 RVA: 0x0000CCDB File Offset: 0x0000AEDB
	private new void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_misc/leaderboard_challenge");
	}

	// Token: 0x04001243 RID: 4675
	private IAchievementDescription _achievementData;

	// Token: 0x04001244 RID: 4676
	private GameCenterChallengeManager.Leaderboard _leaderboard;

	// Token: 0x04001245 RID: 4677
	private int _score;
}
