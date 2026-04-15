using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x020001A2 RID: 418
	public class GachaManager : SubSystem, Updatable
	{
		// Token: 0x06000A94 RID: 2708 RVA: 0x00037E28 File Offset: 0x00036028
		public int GetTokenCount(string box)
		{
			int num = 0;
			if (!this._tokens.TryGetValue(box, out num))
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00037E50 File Offset: 0x00036050
		public GachaSet GetGachaSet(string name)
		{
			GachaSet gachaSet = null;
			if (!this._sets.TryGetValue(name, out gachaSet))
			{
				gachaSet = null;
			}
			return gachaSet;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00037E78 File Offset: 0x00036078
		public void PickFromBox(string group, string setName, string box, string payment, Action<string, GachaPickResult> onComplete)
		{
			GachaSet gachaSet = null;
			if (this._sets.TryGetValue(group, out gachaSet))
			{
				if (gachaSet.Name != setName)
				{
					gachaSet = null;
				}
			}
			else
			{
				gachaSet = null;
			}
			if (gachaSet != null)
			{
				this._api.PickFromBox(group, gachaSet.Version, gachaSet.Name, box, payment, delegate(string error, Hashtable data)
				{
					if (data != null)
					{
						GachaPickResult gachaPickResult = new GachaPickResult(data);
						if (gachaPickResult.Items.Length > 0)
						{
							if (payment == "token")
							{
								int num = Dot.Integer("balance", data, -1);
								if (num != -1)
								{
									this._tokens[box] = num;
								}
							}
							onComplete(null, gachaPickResult);
						}
						else
						{
							string text2 = ((error == null) ? string.Format("Couldn't afford the Gacha Spin {0}-{1}", box, payment) : error);
							Debug.LogError(text2, new object[0]);
							onComplete(text2, null);
						}
					}
					else
					{
						Debug.LogError("Server responded with error to Gacha Pick: '{0}'", new object[] { error });
						onComplete(error, null);
					}
				});
			}
			else
			{
				string text = string.Format("Requested a pick on an unknown set: {0}", setName);
				Debug.LogError(text, new object[0]);
				onComplete(text, null);
			}
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x0000B9A3 File Offset: 0x00009BA3
		public void Sync(Action<Dictionary<string, int>> onComplete)
		{
			this._api.SyncTokens(delegate(string error, ArrayList data)
			{
				if (data != null)
				{
					foreach (object obj in data)
					{
						Hashtable hashtable = (Hashtable)obj;
						string text = Dot.String("token", hashtable, string.Empty);
						int num = Dot.Integer("count", hashtable, 0);
						if (text.Length > 0)
						{
							this._tokens[text] = num;
						}
					}
					this._initialTokensComplete = true;
					if (base.State == SubSystemState.Connecting && this._initialTokensComplete && this._setsComplete)
					{
						base.State = SubSystemState.Connected;
					}
				}
				else
				{
					Debug.LogError("Problem getting tokens in Sync. Error:{0}", new object[] { error });
				}
			});
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public override void Initialize(Config config)
		{
			this._config = config.GachaConfig;
			this._api = new GachaAPI(base.Hub.ApiEndPoint);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00037F38 File Offset: 0x00036138
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00008FA5 File Offset: 0x000071A5
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x0000B9E0 File Offset: 0x00009BE0
		public override void Connect()
		{
			this.Sync(delegate(Dictionary<string, int> tokens)
			{
				this._initialTokensComplete = true;
			});
			this._api.FetchSets(this._config.Groups, new Action<string, Hashtable>(this.OnFetchSets));
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x000055D5 File Offset: 0x000037D5
		public void Update()
		{
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00037F4C File Offset: 0x0003614C
		public override void Async(string message, object payload)
		{
			string text = message.ToLower();
			if (text != null)
			{
				if (GachaManager.<>f__switch$map5 == null)
				{
					GachaManager.<>f__switch$map5 = new Dictionary<string, int>(1) { { "sync", 0 } };
				}
				int num;
				if (GachaManager.<>f__switch$map5.TryGetValue(text, out num))
				{
					if (num == 0)
					{
						this.Sync(null);
					}
				}
			}
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00037FB8 File Offset: 0x000361B8
		private void OnFetchSets(string error, Hashtable data)
		{
			if (string.IsNullOrEmpty(error))
			{
				if (data != null)
				{
					foreach (string text in this._config.Groups)
					{
						Hashtable hashtable = data[text] as Hashtable;
						if (hashtable != null)
						{
							GachaSet gachaSet = new GachaSet(hashtable);
							if (gachaSet.IsValid)
							{
								this._sets[text] = gachaSet;
							}
							else
							{
								Debug.LogError("GachaManager.OnSetFetch Group {0} was inproperly formatted from the server", new object[] { text });
								base.State = SubSystemState.Error;
							}
						}
					}
				}
				this._setsComplete = true;
			}
			else
			{
				Debug.LogError("GachaManager.OnFetchSets got Error:{0}", new object[] { error });
				base.State = SubSystemState.Error;
			}
			if (base.State == SubSystemState.Connecting && this._initialTokensComplete && this._setsComplete)
			{
				base.State = SubSystemState.Connected;
			}
		}

		// Token: 0x0400073E RID: 1854
		private GachaConfig _config = new GachaConfig();

		// Token: 0x0400073F RID: 1855
		private GachaAPI _api;

		// Token: 0x04000740 RID: 1856
		private Dictionary<string, GachaSet> _sets = new Dictionary<string, GachaSet>();

		// Token: 0x04000741 RID: 1857
		private bool _initialTokensComplete;

		// Token: 0x04000742 RID: 1858
		private bool _setsComplete;

		// Token: 0x04000743 RID: 1859
		private Dictionary<string, int> _tokens = new Dictionary<string, int>();
	}
}
