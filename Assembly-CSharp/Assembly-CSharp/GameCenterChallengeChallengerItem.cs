using System;
using EB;
using UnityEngine;

// Token: 0x020002AA RID: 682
public class GameCenterChallengeChallengerItem : MonoBehaviour
{
	// Token: 0x0600112D RID: 4397 RVA: 0x0006DA64 File Offset: 0x0006BC64
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "ButtonDecline");
		if (objectExactMatch != null)
		{
			ButtonScript buttonScript = Util.FindComponent<ButtonScript>(objectExactMatch);
			buttonScript.onButtonClick += this.OnDeclineChallenge;
		}
	}

	// Token: 0x0600112E RID: 4398 RVA: 0x0006DAA8 File Offset: 0x0006BCA8
	public void Initialize(GameCenterChallengeManager.Challenge challenge, global::EB.Action<GameObject> callback)
	{
		this._updateCallback = callback;
		this._challengeData = challenge;
		if (this._challengeData != null)
		{
			global::UnityEngine.Debug.Log("Initialize friend item");
			if (this._challengeData.challengerProfile != null)
			{
				UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
				component.mainTexture = this._challengeData.challengerProfile.image;
				if (component.mainTexture == null)
				{
					global::UnityEngine.Debug.Log("texture is null for " + this._challengeData.challengerProfile.userName);
				}
				string text = ((!string.IsNullOrEmpty(this._challengeData.message)) ? Localizer.Format("ID_UI_GAMECENTERCHALLENGE_SCORE_CHALLENGER_DESC", new object[]
				{
					this._challengeData.challengerProfile.userName,
					this._challengeData.message
				}) : this._challengeData.challengerProfile.userName);
				UIUtils.SetLabelContents(base.gameObject, "LabelDesc", text);
			}
			UIUtils.SetLabelContents(base.gameObject, "LabelTitle", this._challengeData.title);
		}
	}

	// Token: 0x0600112F RID: 4399 RVA: 0x0000CC73 File Offset: 0x0000AE73
	private void OnDeclineChallenge(GameObject caller)
	{
		GameCenterChallengeManager.Instance.DeclineChallenge(this._challengeData);
		if (this._updateCallback != null)
		{
			this._updateCallback(base.gameObject);
		}
	}

	// Token: 0x0400123C RID: 4668
	private GameCenterChallengeManager.Challenge _challengeData;

	// Token: 0x0400123D RID: 4669
	private global::EB.Action<GameObject> _updateCallback;
}
