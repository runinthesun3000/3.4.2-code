using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x020001BB RID: 443
	public class LeaderboardManager : Manager
	{
		// Token: 0x06000B30 RID: 2864 RVA: 0x0000C0C1 File Offset: 0x0000A2C1
		public override void Initialize(Config config)
		{
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000396C8 File Offset: 0x000378C8
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000396DC File Offset: 0x000378DC
		public void ReportScore(int leaderboardId, string context, LeaderboardManager.UpdateType update, int score, params string[] info)
		{
			if (base.Hub.State != HubState.Connected)
			{
				if (update != LeaderboardManager.UpdateType.Inc && update != LeaderboardManager.UpdateType.Dec && base.Hub.GameCenterManager != null)
				{
					base.Hub.GameCenterManager.ReportScore(leaderboardId, score);
				}
				return;
			}
			Request request = this._ep.Post("/leaderboards/" + leaderboardId);
			request.AddData("score", score);
			request.AddData("info", info);
			request.AddData("update", update.ToString().ToLower());
			request.AddData("nonce", Nonce.Generate());
			if (!string.IsNullOrEmpty(context))
			{
				request.AddData("context", context);
			}
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					score = Dot.Integer("global.score", result.hashtable, score);
					if (this.Hub.GameCenterManager != null)
					{
						this.Hub.GameCenterManager.ReportScore(leaderboardId, score);
					}
				}
			});
		}

		// Token: 0x04000793 RID: 1939
		private EndPoint _ep;

		// Token: 0x020001BC RID: 444
		public enum UpdateType
		{
			// Token: 0x04000795 RID: 1941
			Set,
			// Token: 0x04000796 RID: 1942
			Max,
			// Token: 0x04000797 RID: 1943
			Min,
			// Token: 0x04000798 RID: 1944
			Inc,
			// Token: 0x04000799 RID: 1945
			Dec
		}
	}
}
