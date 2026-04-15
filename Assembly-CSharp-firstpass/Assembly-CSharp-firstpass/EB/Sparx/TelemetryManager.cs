using System;
using System.Collections;
using System.Collections.Generic;
using EB.Collections;

namespace EB.Sparx
{
	// Token: 0x020001D6 RID: 470
	public class TelemetryManager : SubSystem, Updatable
	{
		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0000C651 File Offset: 0x0000A851
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0000C658 File Offset: 0x0000A858
		public static int UserLevel { get; set; }

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0000C660 File Offset: 0x0000A860
		public override void Initialize(Config config)
		{
			TelemetryManager.UserLevel = 1;
			this._ep = base.Hub.ApiEndPoint;
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0003B55C File Offset: 0x0003975C
		public override IEnumerator LoadOfflineData()
		{
			TelemetryManager.UserLevel = 1;
			yield break;
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00008FA5 File Offset: 0x000071A5
		public bool UpdateOffline
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000BFC RID: 3068 RVA: 0x0003B570 File Offset: 0x00039770
		public override void Connect()
		{
			Hashtable hashtable = Dot.Object("tele", base.Hub.LoginManager.LoginData, null);
			TelemetryManager._flushInterval = Dot.Single("interval", hashtable, TelemetryManager._flushInterval);
			TelemetryManager._flushTimer = ((TelemetryManager._buffer.Count <= 0) ? TelemetryManager._flushInterval : 0f);
			ArrayList arrayList = Dot.Array("filter", hashtable, null);
			if (arrayList != null)
			{
				TelemetryManager._filter.Clear();
				foreach (object obj in arrayList)
				{
					TelemetryManager._filter.Add(obj.ToString());
				}
			}
			base.State = SubSystemState.Connected;
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0000C679 File Offset: 0x0000A879
		public void Update()
		{
			TelemetryManager._flushTimer -= Time.deltaTime;
			if (TelemetryManager._flushTimer < 0f)
			{
				this.Flush();
			}
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0000C6A0 File Offset: 0x0000A8A0
		public override void Disconnect(bool isLogout)
		{
			if (isLogout)
			{
				this.Flush();
			}
			TelemetryManager._buffer.Clear();
		}

		// Token: 0x06000BFF RID: 3071 RVA: 0x0003B650 File Offset: 0x00039850
		private static bool IsFiltered(string name)
		{
			foreach (string text in TelemetryManager._filter)
			{
				if (name.StartsWith(text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C00 RID: 3072 RVA: 0x0000C6B8 File Offset: 0x0000A8B8
		public static void Event(string name, int value, object eventData)
		{
			TelemetryManager.EventInternal(Time.Now, name, value, eventData);
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0003B6B8 File Offset: 0x000398B8
		private static void EventInternal(int time, string name, int value, object eventData)
		{
			name = StringUtil.SafeKey(name);
			if (TelemetryManager.IsFiltered(name))
			{
				Debug.Log("filtering out event " + name, new object[0]);
				return;
			}
			Debug.Log(string.Concat(new object[] { "Event: ", name, " ", value }), new object[0]);
			TelemetryManager._buffer.Push(new object[]
			{
				time,
				name,
				value,
				TelemetryManager.UserLevel,
				eventData
			});
			if (TelemetryManager._flushTimer < 0f)
			{
				TelemetryManager._flushTimer = 0.5f;
			}
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0003B774 File Offset: 0x00039974
		public void Flush()
		{
			if (TelemetryManager._buffer.Count > 0 && base.Hub.State == HubState.Connected)
			{
				object[] array = TelemetryManager._buffer.ToArray();
				TelemetryManager._buffer.Clear();
				Request request = this._ep.Post("/telemetry");
				request.AddData("events", array);
				this._ep.Service(request, delegate(Response r)
				{
				});
				TelemetryManager._flushTimer = TelemetryManager._flushInterval;
			}
			else
			{
				TelemetryManager._flushTimer = 1f;
			}
		}

		// Token: 0x04000820 RID: 2080
		public static TelemetryManager.GetPremiumAccountType getPremiumAccountType;

		// Token: 0x04000821 RID: 2081
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x04000822 RID: 2082
		private static List<string> _filter = new List<string>();

		// Token: 0x04000823 RID: 2083
		private static float _flushInterval = 60f;

		// Token: 0x04000824 RID: 2084
		private static float _flushTimer = 0f;

		// Token: 0x04000825 RID: 2085
		private EndPoint _ep;

		// Token: 0x020001D7 RID: 471
		// (Invoke) Token: 0x06000C05 RID: 3077
		public delegate string GetPremiumAccountType();
	}
}
