using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000175 RID: 373
	public class SparxFacebookSDK_Android : MonoBehaviour
	{
		// Token: 0x0600094B RID: 2379 RVA: 0x00034A4C File Offset: 0x00032C4C
		private void OnAuthorize(string access_token)
		{
			Debug.Log("!*!*!*Facebook Authorize: Success - access_token = " + access_token, new object[0]);
			object obj = new Hashtable { { "access_token", access_token } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x00034A94 File Offset: 0x00032C94
		private void OnAuthorizeFailed(string cancel)
		{
			bool flag = false;
			bool.TryParse(cancel, out flag);
			string text = string.Empty;
			if (flag)
			{
				text = "ID_SPARX_ERROR_FACEBOOK_CANCELED";
				Debug.Log("!*!*!*Facebook Authorize: Failed - Cancelled by user", new object[0]);
			}
			else
			{
				text = "ID_SPARX_ERROR_FACEBOOK";
				Debug.LogError("!*!*!*Facebook Authorize: Failed - Facebook error while authorizing", new object[0]);
			}
			object obj = new Hashtable { { "err", text } };
			this.Emitter.Emit<object>("authorize", obj);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0000AE5A File Offset: 0x0000905A
		private void OnStreamPostSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook StreamPost: Success - values = " + values, new object[0]);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0000AE72 File Offset: 0x00009072
		private void OnStreamPostFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook StreamPost: Failed - error = " + error, new object[0]);
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0000AE8A File Offset: 0x0000908A
		private void OnRequestSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Request: Success - values = " + values, new object[0]);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0000AEA2 File Offset: 0x000090A2
		private void OnRequestFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Request: Failed - error = " + error, new object[0]);
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0000AEBA File Offset: 0x000090BA
		private void OnInviteSuccess(string values)
		{
			Debug.Log("!*!*!*Facebook Invite: Success - values = " + values, new object[0]);
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0000AED2 File Offset: 0x000090D2
		private void OnInviteFailed(string error)
		{
			Debug.LogError("!*!*!*Facebook Invite: Failed - error = " + error, new object[0]);
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0000AEEA File Offset: 0x000090EA
		private void OnDialog(string data)
		{
			Debug.Log("!*!*!*Facebook OnDialog - data = " + data, new object[0]);
		}

		// Token: 0x04000684 RID: 1668
		public EventEmitter Emitter = new EventEmitter();
	}
}
