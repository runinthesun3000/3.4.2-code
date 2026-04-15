using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001CC RID: 460
	public class SaveLoadManager : SubSystem, Updatable
	{
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000BAE RID: 2990 RVA: 0x000071A6 File Offset: 0x000053A6
		public bool UpdateOffline
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x0000C3F9 File Offset: 0x0000A5F9
		public Id LoadedId
		{
			get
			{
				if (this._loadedId != null)
				{
					return this._loadedId;
				}
				return base.Hub.LoginManager.LocalUserId;
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0000C423 File Offset: 0x0000A623
		public void Register(ISaveLoadInterface obj)
		{
			this.Unregister(obj);
			this._saveMap.Add(obj);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0000C438 File Offset: 0x0000A638
		public void Unregister(ISaveLoadInterface obj)
		{
			this._saveMap.Remove(obj);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0003A8B0 File Offset: 0x00038AB0
		public override IEnumerator LoadOfflineData()
		{
			yield return base.StartCoroutine(this.DoLoad(Id.Offline));
			yield break;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0003A8CC File Offset: 0x00038ACC
		public void Update()
		{
			if (this.IsSaving || this.IsLoading)
			{
				return;
			}
			if (this._saves.Count > 0)
			{
				Id localUserId = base.Hub.LoginManager.LocalUserId;
				if (localUserId == this._loadedId)
				{
					base.StartCoroutine(this.DoSave(this._saves.Dequeue()));
					return;
				}
				Debug.LogError("Cant save because we havent loaded yet!", new object[0]);
			}
			if (this._doLoad)
			{
				this._doLoad = false;
				base.StartCoroutine(this.DoLoad(this._loadId ?? base.Hub.LoginManager.LocalUserId));
				return;
			}
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0000C447 File Offset: 0x0000A647
		public Coroutine Save(params ISaveLoadInterface[] saveLoad)
		{
			return this._SaveInternal(saveLoad);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0000C450 File Offset: 0x0000A650
		public void Load(Id userId)
		{
			this._doLoad = true;
			this._loadId = userId;
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0000C460 File Offset: 0x0000A660
		public Coroutine LoadSingle(Id userId, ISaveLoadInterface loader)
		{
			return base.StartCoroutine(this.DoLoadSingle(userId, loader));
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0003A98C File Offset: 0x00038B8C
		public Coroutine _SaveInternal(ISaveLoadInterface[] saveLoad)
		{
			if (saveLoad == null || saveLoad.Length == 0)
			{
				Debug.Log("Full Save Requested", new object[0]);
				saveLoad = this._saveMap.ToArray();
			}
			SaveLoadManager.SaveInfo saveInfo;
			if (this._saves.Count > 0)
			{
				saveInfo = this._saves.Peek();
			}
			else
			{
				saveInfo = new SaveLoadManager.SaveInfo();
				saveInfo.id = this._nextSaveId++;
				this._saves.Enqueue(saveInfo);
			}
			saveInfo.Add(saveLoad);
			return this.Wait(saveInfo.id);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0000C470 File Offset: 0x0000A670
		public Coroutine Wait(int saveId)
		{
			return base.StartCoroutine(this.DoWait(saveId));
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0003AA24 File Offset: 0x00038C24
		private IEnumerator DoWait(int saveId)
		{
			while (this._doneSaveId < saveId)
			{
				yield return this._waiter;
			}
			yield break;
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0003AA50 File Offset: 0x00038C50
		private IEnumerator DoLoadSingle(Id userId, ISaveLoadInterface loader)
		{
			bool complete = false;
			base.Hub.DataManager.Load(userId, loader.Key, delegate(string err, Data result)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err ?? "Failed to load data");
					complete = true;
					return;
				}
			});
			while (!complete)
			{
				yield return 1;
			}
			Data data = base.Hub.DataManager.GetData(userId);
			object obj = data.data[loader.Key];
			Hashtable value = obj as Hashtable;
			if (value == null)
			{
				value = new Hashtable();
			}
			yield return base.StartCoroutine(loader.Load(userId, value));
			yield return base.StartCoroutine(loader.PostLoad(userId));
			yield break;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0003AA88 File Offset: 0x00038C88
		private IEnumerator DoSave(SaveLoadManager.SaveInfo info)
		{
			this.IsSaving = true;
			Debug.Log("Do Save: " + info, new object[0]);
			Id userId = base.Hub.LoginManager.LocalUserId;
			Hashtable master = new Hashtable();
			for (int i = 0; i < info.interfaces.Count; i++)
			{
				ISaveLoadInterface saveLoad = info.interfaces[i];
				Hashtable data = new Hashtable();
				yield return base.StartCoroutine(saveLoad.Save(userId, data));
				master[saveLoad.Key] = data;
			}
			master["version"] = SaveLoadManager.Version.ToString();
			master["platform"] = Application.platform.ToString();
			bool complete = false;
			base.Hub.DataManager.Save(userId, master, delegate(string error)
			{
				if (!string.IsNullOrEmpty(error))
				{
					base.Hub.FatalError(error);
				}
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			this.IsSaving = false;
			this._doneSaveId++;
			yield break;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x0000C47F File Offset: 0x0000A67F
		public Coroutine DebugClear()
		{
			return base.StartCoroutine(this.DoDebugClear());
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x0003AAB4 File Offset: 0x00038CB4
		private IEnumerator DoDebugClear()
		{
			Hashtable tmp = new Hashtable();
			foreach (ISaveLoadInterface saveload in this._saveMap)
			{
				tmp[saveload.Key] = new Hashtable();
			}
			tmp["version"] = 0;
			bool complete = false;
			base.Hub.DataManager.Save(base.Hub.LoginManager.LocalUserId, tmp, delegate(string obj)
			{
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			yield break;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0003AAD0 File Offset: 0x00038CD0
		private int GetVersion(IDictionary data)
		{
			if (data == null)
			{
				return 0;
			}
			object obj = data["version"];
			if (obj != null)
			{
				int num = 0;
				if (int.TryParse(obj.ToString(), out num))
				{
					return num;
				}
			}
			return SaveLoadManager.Version;
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0003AB14 File Offset: 0x00038D14
		private IEnumerator DoLoad(Id userId)
		{
			this.IsLoading = true;
			bool complete = false;
			base.Hub.DataManager.Load(userId, string.Empty, delegate(string err, Data res)
			{
				if (!string.IsNullOrEmpty(err))
				{
					base.Hub.FatalError(err);
				}
				complete = true;
			});
			while (!complete)
			{
				yield return 1;
			}
			this._loadedId = userId;
			IDictionary master = base.Hub.DataManager.GetData(userId).data;
			if (this.GetVersion(master) != SaveLoadManager.Version)
			{
				Debug.Log("Version Mismatch, defaulting data!!", new object[0]);
				master = new Hashtable();
			}
			for (int i = 0; i < this._saveMap.Count; i++)
			{
				ISaveLoadInterface saveLoad = this._saveMap[i];
				object obj = master[saveLoad.Key];
				Hashtable data = obj as Hashtable;
				if (data == null)
				{
					data = new Hashtable();
				}
				yield return base.StartCoroutine(saveLoad.Load(userId, data));
			}
			for (int j = 0; j < this._saveMap.Count; j++)
			{
				ISaveLoadInterface saveLoad2 = this._saveMap[j];
				yield return base.StartCoroutine(saveLoad2.PostLoad(userId));
			}
			if (userId == base.Hub.LoginManager.LocalUserId)
			{
				Hashtable saveData = new Hashtable();
				for (int k = 0; k < this._saveMap.Count; k++)
				{
					ISaveLoadInterface saveLoad3 = this._saveMap[k];
					if (saveLoad3.PostLoadSaveRequired)
					{
						Debug.LogWarning("PostLoadSave: " + saveLoad3.Key, new object[0]);
						Hashtable data2 = new Hashtable();
						yield return base.StartCoroutine(saveLoad3.Save(userId, data2));
						saveData[saveLoad3.Key] = data2;
					}
				}
				if (saveData.Count > 0)
				{
					Debug.Log("Handling post load save", new object[0]);
					complete = false;
					base.Hub.DataManager.Save(userId, saveData, delegate(string error)
					{
						complete = true;
					});
					while (!complete)
					{
						yield return 1;
					}
				}
				base.State = SubSystemState.Connected;
			}
			this.IsLoading = false;
			SaveLoadManager.IsReady = true;
			yield break;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0000C48D File Offset: 0x0000A68D
		public override void Connect()
		{
			base.State = SubSystemState.Connecting;
			this.Load(base.Hub.LoginManager.LocalUserId);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public override void Disconnect(bool isLogout)
		{
			base.State = SubSystemState.Disconnected;
			this._loadedId = Id.Null;
			this._saves.Clear();
			if (isLogout)
			{
				base.Hub.DataManager.ClearOfflineData();
			}
		}

		// Token: 0x040007D3 RID: 2003
		private const string kVersionKey = "version";

		// Token: 0x040007D4 RID: 2004
		public static int Version = 1;

		// Token: 0x040007D5 RID: 2005
		private List<ISaveLoadInterface> _saveMap = new List<ISaveLoadInterface>();

		// Token: 0x040007D6 RID: 2006
		private bool _doLoad;

		// Token: 0x040007D7 RID: 2007
		private Id _loadId = Id.Null;

		// Token: 0x040007D8 RID: 2008
		private Id _loadedId;

		// Token: 0x040007D9 RID: 2009
		public bool IsLoading;

		// Token: 0x040007DA RID: 2010
		public bool IsSaving;

		// Token: 0x040007DB RID: 2011
		public bool IsError;

		// Token: 0x040007DC RID: 2012
		public static bool IsReady;

		// Token: 0x040007DD RID: 2013
		public static bool IsVisiting;

		// Token: 0x040007DE RID: 2014
		private EB.Collections.Queue<SaveLoadManager.SaveInfo> _saves = new EB.Collections.Queue<SaveLoadManager.SaveInfo>();

		// Token: 0x040007DF RID: 2015
		private int _nextSaveId = 1;

		// Token: 0x040007E0 RID: 2016
		private int _doneSaveId;

		// Token: 0x040007E1 RID: 2017
		private WaitForFixedUpdate _waiter = new WaitForFixedUpdate();

		// Token: 0x020001CD RID: 461
		private class SaveInfo
		{
			// Token: 0x06000BC4 RID: 3012 RVA: 0x0003AB40 File Offset: 0x00038D40
			public void Add(ISaveLoadInterface[] other)
			{
				foreach (ISaveLoadInterface saveLoadInterface in other)
				{
					if (!this.interfaces.Contains(saveLoadInterface))
					{
						this.interfaces.Add(saveLoadInterface);
					}
				}
			}

			// Token: 0x06000BC5 RID: 3013 RVA: 0x0003AB84 File Offset: 0x00038D84
			public override string ToString()
			{
				string text = string.Empty;
				for (int i = 0; i < this.interfaces.Count; i++)
				{
					text = text + this.interfaces[i].Key + ",";
				}
				return text;
			}

			// Token: 0x040007E2 RID: 2018
			public int id;

			// Token: 0x040007E3 RID: 2019
			public List<ISaveLoadInterface> interfaces = new List<ISaveLoadInterface>();
		}
	}
}
