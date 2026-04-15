using System;
using System.Collections;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000313 RID: 787
public class PhotoShareUI : MonoBehaviour
{
	// Token: 0x0600145E RID: 5214 RVA: 0x00086A98 File Offset: 0x00084C98
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Texture");
		if (objectExactMatch != null)
		{
			UITexture component = objectExactMatch.GetComponent<UITexture>();
			if (component != null)
			{
				component.mainTexture = PhotoManager.Instance.GetPhoto("sharing");
			}
		}
		base.transform.localPosition = new Vector3(0f, 0f, -295f);
	}

	// Token: 0x0600145F RID: 5215 RVA: 0x00086B0C File Offset: 0x00084D0C
	private void OnShare(GameObject caller)
	{
		this._doShare = true;
		ScreenManager.Instance.ShowBlockingOperationUI("ID_UI_PLEASE_WAIT", "ID_UI_COMMUNICATING_WITH_SERVER");
		if (Hub.Instance.FacebookManager.HasAccessToken)
		{
			global::UnityEngine.Debug.Log("I have an access token already");
			base.StartCoroutine(this.DoShare());
		}
		else
		{
			global::UnityEngine.Debug.Log("Need access token");
			Hub.Instance.FacebookManager.Authorize(false, new global::EB.Action<string>(this.OnFacebookAuthorize));
		}
	}

	// Token: 0x06001460 RID: 5216 RVA: 0x00086B8C File Offset: 0x00084D8C
	private void OnFacebookAuthorize(string err)
	{
		if (!string.IsNullOrEmpty(err))
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			ScreenManager.Instance.ShowError("ID_SPARX_ERROR_FACEBOOK", null);
			return;
		}
		Hub.Instance.FacebookManager.State = SubSystemState.Connecting;
		Hub.Instance.FacebookManager.Connect();
		base.StartCoroutine(this.DoShare());
	}

	// Token: 0x06001461 RID: 5217 RVA: 0x0000E5FC File Offset: 0x0000C7FC
	private void OnLoggedIn()
	{
		if (this._doShare && Hub.Instance.FacebookManager.HasAccessToken)
		{
			base.StartCoroutine(this.DoShare());
		}
	}

	// Token: 0x06001462 RID: 5218 RVA: 0x00086BEC File Offset: 0x00084DEC
	private IEnumerator DoShare()
	{
		while (Hub.Instance.FacebookManager.State == SubSystemState.Connecting)
		{
			yield return new WaitForFixedUpdate();
		}
		this._doShare = false;
		byte[] bytes = global::EB.TextureUtils.ToJPG(PhotoManager.Instance.GetPhoto("sharing"), 100f);
		Hashtable options = new Hashtable();
		if (RaceManager.Instance.LocalPlayerController != null && RaceManager.Instance.LocalPlayerController.FinishTime > 0f)
		{
			if (RaceDB.GetRaceMode(Profile.Instance.CurrentRaceId) == RaceDB.RACE_MODE.ONLINE)
			{
				options["message"] = Localizer.Format("ID_UI_FB_ONLINE_SHARE", new object[]
				{
					Hub.Instance.FacebookManager.LocalUser.FirstName,
					OnlineRaceManager.Instance.GetOnlineRaceTotalStreak()
				});
			}
			else
			{
				options["message"] = Localizer.Format("ID_UI_FB_SHARE", new object[]
				{
					Hub.Instance.FacebookManager.LocalUser.FirstName,
					RaceManager.Instance.LocalPlayerController.FinishTime.ToString("0.000")
				});
			}
		}
		else
		{
			options["message"] = Localizer.Format("ID_UI_FB_GARAGE", new object[] { Hub.Instance.FacebookManager.LocalUser.FirstName });
		}
		options["source"] = bytes;
		Hub.Instance.FacebookManager.API.Post("/me/photos", options, SafeAction.Wrap<string, object>(this, delegate(string error, object result)
		{
			ScreenManager.Instance.HideBlockingOperationUI();
			if (string.IsNullOrEmpty(error))
			{
				ScreenManager.Instance.CloseScreen();
			}
			else
			{
				global::UnityEngine.Debug.LogError(error);
				ScreenManager.Instance.ShowError(error, null);
			}
		}));
		yield break;
	}

	// Token: 0x06001463 RID: 5219 RVA: 0x0000E62A File Offset: 0x0000C82A
	private void OnCancel(GameObject caller)
	{
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x06001464 RID: 5220 RVA: 0x00002A75 File Offset: 0x00000C75
	private void OnDestroy()
	{
	}

	// Token: 0x040015BE RID: 5566
	private bool _doShare;
}
