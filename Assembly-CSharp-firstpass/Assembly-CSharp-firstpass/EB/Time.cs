using System;
using UnityEngine;

namespace EB
{
	// Token: 0x020000AB RID: 171
	public static class Time
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00008573 File Offset: 0x00006773
		public static bool Valid
		{
			get
			{
				return Time._offset > 0;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0000857D File Offset: 0x0000677D
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x00008584 File Offset: 0x00006784
		public static int Now
		{
			get
			{
				return Time.GetNow();
			}
			set
			{
				Time.SetNow(value);
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00025C50 File Offset: 0x00023E50
		private static int GetNow()
		{
			if (!Time.Valid)
			{
				return Time.ToPosixTime(DateTime.UtcNow);
			}
			int num;
			try
			{
				num = Mathf.FloorToInt(Time.realtimeSinceStartup) + Time._offset;
			}
			catch
			{
				num = Time.ToPosixTime(DateTime.UtcNow);
			}
			return num;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00025CB4 File Offset: 0x00023EB4
		public static int Since(DateTime dt)
		{
			int num = (int)(DateTime.Now - dt).TotalSeconds;
			return Mathf.Max(0, num);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000858C File Offset: 0x0000678C
		public static int Since(int t)
		{
			return Mathf.Max(0, Time.Now - t);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000859B File Offset: 0x0000679B
		private static void SetNow(int value)
		{
			Time._offset = value - Mathf.FloorToInt(Time.realtimeSinceStartup);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00025CE0 File Offset: 0x00023EE0
		public static int ToPosixTime(DateTime time)
		{
			return (int)(time - Time._epoc).TotalSeconds;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000085AE File Offset: 0x000067AE
		public static DateTime FromPosixTime(int time)
		{
			return Time._epoc + TimeSpan.FromSeconds((double)time);
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000085C1 File Offset: 0x000067C1
		public static float deltaTime
		{
			get
			{
				return Time.deltaTime;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x000085C8 File Offset: 0x000067C8
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x000085CF File Offset: 0x000067CF
		public static float timeScale
		{
			get
			{
				return Time.timeScale;
			}
			set
			{
				Time.timeScale = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x000085D7 File Offset: 0x000067D7
		public static float realtimeSinceStartup
		{
			get
			{
				return Time.realtimeSinceStartup;
			}
		}

		// Token: 0x04000376 RID: 886
		private static int _offset = -1;

		// Token: 0x04000377 RID: 887
		private static DateTime _epoc = new DateTime(1970, 1, 1);
	}
}
