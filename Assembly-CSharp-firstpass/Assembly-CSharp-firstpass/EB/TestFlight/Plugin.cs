using System;

namespace EB.TestFlight
{
	// Token: 0x02000209 RID: 521
	public static class Plugin
	{
		// Token: 0x06000DB7 RID: 3511 RVA: 0x000055D5 File Offset: 0x000037D5
		private static void TestFlight_TakeOff(string apiToken)
		{
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000055D5 File Offset: 0x000037D5
		private static void TestFlight_SetUDID()
		{
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000055D5 File Offset: 0x000037D5
		private static void TestFlight_Log(string l)
		{
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x000055D5 File Offset: 0x000037D5
		private static void TestFlight_Checkpoint(string l)
		{
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x0000D992 File Offset: 0x0000BB92
		public static void TakeOff(string apiToken)
		{
			Plugin.TestFlight_TakeOff(apiToken);
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x0000D99A File Offset: 0x0000BB9A
		public static void SetUDID()
		{
			Plugin.TestFlight_SetUDID();
		}

		// Token: 0x06000DBD RID: 3517 RVA: 0x0000D9A1 File Offset: 0x0000BBA1
		public static void Log(string message)
		{
			Plugin.TestFlight_Log(message);
		}

		// Token: 0x06000DBE RID: 3518 RVA: 0x0000D9A9 File Offset: 0x0000BBA9
		public static void Checkpoint(string message)
		{
			Plugin.TestFlight_Checkpoint(message);
		}
	}
}
