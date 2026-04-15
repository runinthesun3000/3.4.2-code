using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001B9 RID: 441
public class TournamentCarUseTracker : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000A30 RID: 2608 RVA: 0x000092F4 File Offset: 0x000074F4
	// (set) Token: 0x06000A31 RID: 2609 RVA: 0x000092FB File Offset: 0x000074FB
	public static TournamentCarUseTracker Instance { get; private set; }

	// Token: 0x06000A32 RID: 2610 RVA: 0x0004A1DC File Offset: 0x000483DC
	public bool IsSetCarProgressInProgress(string carId)
	{
		bool flag = false;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			flag = carUseInfo.waitingForServer;
		}
		return flag;
	}

	// Token: 0x06000A33 RID: 2611 RVA: 0x0004A220 File Offset: 0x00048420
	public string GetPrizeForCarProgress(string carId, bool clearPrize = true)
	{
		string text = string.Empty;
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		if (carUseInfo != null)
		{
			text = carUseInfo.prize;
			if (clearPrize)
			{
				carUseInfo.prize = string.Empty;
			}
		}
		return text;
	}

	// Token: 0x06000A34 RID: 2612 RVA: 0x0004A278 File Offset: 0x00048478
	public void SetCarProgress(string carId, int progress)
	{
		CarManager.CarRecord car2 = CarManager.Instance.GetCar(carId, 0);
		if (car2 != null)
		{
			TournamentCarUseTracker.CarUseInfo carUse = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
			if (carUse == null)
			{
				carUse = new TournamentCarUseTracker.CarUseInfo(carId, progress);
				this.carUseInfo.Add(carUse);
			}
			carUse.progress = progress;
			Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
			Request request = Hub.Instance.ApiEndPoint.Get("/trials/setCarProgress");
			request.AddData("car", car2.ToJson());
			request.AddData("tournament", TournamentManager.Instance.Latest.id);
			request.AddData("progress", progress);
			request.AddData("nonce", Nonce.Generate());
			carUse.waitingForServer = true;
			Hub.Instance.ApiEndPoint.Service(request, SafeAction.Wrap<Response>(this, delegate(Response response)
			{
				carUse.waitingForServer = false;
				if (response.sucessful)
				{
					carUse.prize = response.str;
				}
				else
				{
					global::EB.Debug.LogError("Problem setting the car progress on the server", new object[0]);
				}
			}));
		}
		else
		{
			global::EB.Debug.LogError("Couldn't find the car {0}", new object[] { carId });
		}
	}

	// Token: 0x06000A35 RID: 2613 RVA: 0x0004A3D8 File Offset: 0x000485D8
	public int GetCarProgress(string carId)
	{
		TournamentCarUseTracker.CarUseInfo carUseInfo = this.carUseInfo.Find((TournamentCarUseTracker.CarUseInfo car) => car.carId == carId);
		return (carUseInfo != null) ? carUseInfo.progress : 0;
	}

	// Token: 0x06000A36 RID: 2614 RVA: 0x0004A41C File Offset: 0x0004861C
	public bool IsCarComplete(string carId)
	{
		int carProgress = this.GetCarProgress(carId);
		int num = 6;
		return carProgress >= num;
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00009303 File Offset: 0x00007503
	private void Awake()
	{
		TournamentCarUseTracker.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000A38 RID: 2616 RVA: 0x0004A43C File Offset: 0x0004863C
	public IEnumerator Save(Id userId, Hashtable data)
	{
		if (TournamentManager.Instance.Latest == null || !TournamentManager.Instance.Latest.IsActive())
		{
			yield break;
		}
		data["tourneyId"] = TournamentManager.Instance.Latest.id;
		Hashtable useInfo = new Hashtable();
		foreach (TournamentCarUseTracker.CarUseInfo info in this.carUseInfo)
		{
			useInfo[info.carId] = info.progress;
		}
		data["useInfo"] = useInfo;
		yield break;
	}

	// Token: 0x06000A39 RID: 2617 RVA: 0x0004A468 File Offset: 0x00048668
	public IEnumerator Load(Id userId, Hashtable data)
	{
		while (TournamentManager.Instance.GetLastFetchTime() < 1)
		{
			yield return null;
		}
		this.carUseInfo.Clear();
		string tourneyId = Dot.String("tourneyId", data, null);
		Hashtable useInfo = Dot.Object("useInfo", data, new Hashtable());
		if (TournamentManager.Instance.Latest != null && TournamentManager.Instance.Latest.IsActive() && tourneyId == TournamentManager.Instance.Latest.id)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Old tourney, load used car info.", new object[0]);
			this._postLoadSaveRequired = false;
			foreach (object obj in useInfo)
			{
				DictionaryEntry entry = (DictionaryEntry)obj;
				TournamentCarUseTracker.CarUseInfo info = new TournamentCarUseTracker.CarUseInfo(entry.Key as string, Convert.ToInt32(entry.Value));
				this.carUseInfo.Add(info);
			}
		}
		else if (useInfo.Count > 0)
		{
			global::EB.Debug.Log("TournamentCarUseTracker > Load > Car info does not match current tourney. Discard.", new object[0]);
			this._postLoadSaveRequired = true;
		}
		else
		{
			this._postLoadSaveRequired = false;
		}
		yield break;
	}

	// Token: 0x06000A3A RID: 2618 RVA: 0x0004A494 File Offset: 0x00048694
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0000931B File Offset: 0x0000751B
	public string Key
	{
		get
		{
			return "tourneyCarUse";
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000A3C RID: 2620 RVA: 0x00009322 File Offset: 0x00007522
	public bool PostLoadSaveRequired
	{
		get
		{
			return this._postLoadSaveRequired;
		}
	}

	// Token: 0x04000ABB RID: 2747
	private List<TournamentCarUseTracker.CarUseInfo> carUseInfo = new List<TournamentCarUseTracker.CarUseInfo>();

	// Token: 0x04000ABC RID: 2748
	private bool _postLoadSaveRequired;

	// Token: 0x020001BA RID: 442
	public class CarUseInfo
	{
		// Token: 0x06000A3D RID: 2621 RVA: 0x0000932A File Offset: 0x0000752A
		public CarUseInfo(string carId, int progress)
		{
			this.carId = carId;
			this.progress = progress;
		}

		// Token: 0x04000ABE RID: 2750
		public string carId;

		// Token: 0x04000ABF RID: 2751
		public int progress;

		// Token: 0x04000AC0 RID: 2752
		public bool waitingForServer;

		// Token: 0x04000AC1 RID: 2753
		public string prize = string.Empty;
	}
}
