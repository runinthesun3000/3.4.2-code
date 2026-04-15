using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001B6 RID: 438
public class MessengerManager : SubSystem
{
	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00009229 File Offset: 0x00007429
	// (set) Token: 0x06000A1D RID: 2589 RVA: 0x00009231 File Offset: 0x00007431
	public int Count { get; set; }

	// Token: 0x06000A1E RID: 2590 RVA: 0x0004A0A8 File Offset: 0x000482A8
	public override void Async(string message, object payload)
	{
		string text = message.ToLower();
		if (text != null)
		{
			if (MessengerManager.<>f__switch$map2 == null)
			{
				MessengerManager.<>f__switch$map2 = new Dictionary<string, int>(2)
				{
					{ "count", 0 },
					{ "sync", 1 }
				};
			}
			int num;
			if (MessengerManager.<>f__switch$map2.TryGetValue(text, out num))
			{
				if (num != 0)
				{
					if (num == 1)
					{
						this.FetchCounts();
					}
				}
				else
				{
					this.Count = int.Parse(payload.ToString());
					this.NotifyChanged();
				}
			}
		}
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x00002A75 File Offset: 0x00000C75
	public override void Initialize(Config config)
	{
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x0004A13C File Offset: 0x0004833C
	public override IEnumerator LoadOfflineData()
	{
		this.Count = 0;
		yield break;
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x0000923A File Offset: 0x0000743A
	public override void Connect()
	{
		base.State = SubSystemState.Connected;
		this.Count = 0;
		this.FetchCounts();
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x0004A158 File Offset: 0x00048358
	public void LoadMotd(global::EB.Action<Hashtable> callback)
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/motd");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				callback(res.hashtable);
				return;
			}
		});
	}

	// Token: 0x06000A23 RID: 2595 RVA: 0x00009250 File Offset: 0x00007450
	public override void Disconnect(bool isLogout)
	{
		this.Count = 0;
	}

	// Token: 0x06000A24 RID: 2596 RVA: 0x0004A1A0 File Offset: 0x000483A0
	public void FetchCounts()
	{
		EndPoint apiEndPoint = base.Hub.ApiEndPoint;
		Request request = apiEndPoint.Get("/messenger/count");
		apiEndPoint.Service(request, delegate(Response res)
		{
			if (res.sucessful)
			{
				this.Count = (int)res.number;
				this.NotifyChanged();
			}
		});
	}

	// Token: 0x06000A25 RID: 2597 RVA: 0x00009259 File Offset: 0x00007459
	private void NotifyChanged()
	{
		ScreenManager.Instance.BroadcastMessage("OnMessageCountChanged", SendMessageOptions.DontRequireReceiver);
	}
}
