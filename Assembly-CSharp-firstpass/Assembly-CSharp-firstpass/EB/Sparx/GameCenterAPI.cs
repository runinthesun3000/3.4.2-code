using System;

namespace EB.Sparx
{
	// Token: 0x02000142 RID: 322
	public class GameCenterAPI
	{
		// Token: 0x06000855 RID: 2133 RVA: 0x0000A75A File Offset: 0x0000895A
		public GameCenterAPI(EndPoint ep)
		{
			this._ep = ep;
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00031BB8 File Offset: 0x0002FDB8
		public void SetGameCenterId(string gameCenterId, string gameCenterName, Action<string> callback)
		{
			Request request = this._ep.Post("/gamecenter/id");
			request.AddData("gcid", gameCenterId);
			request.AddData("gcname", gameCenterName);
			this._ep.Service(request, delegate(Response result)
			{
				if (result.sucessful)
				{
					callback(null);
				}
				else
				{
					callback(result.localizedError);
				}
			});
		}

		// Token: 0x040005DD RID: 1501
		private EndPoint _ep;
	}
}
