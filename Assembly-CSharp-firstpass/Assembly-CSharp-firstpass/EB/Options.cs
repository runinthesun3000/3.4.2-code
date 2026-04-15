using System;

namespace EB
{
	// Token: 0x02000093 RID: 147
	public static class Options
	{
		// Token: 0x14000014 RID: 20
		// (add) Token: 0x060004C1 RID: 1217 RVA: 0x000080FB File Offset: 0x000062FB
		// (remove) Token: 0x060004C2 RID: 1218 RVA: 0x00008112 File Offset: 0x00006312
		public static event Action SettingsChanged;

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00008129 File Offset: 0x00006329
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0000813A File Offset: 0x0000633A
		public static float SFX
		{
			get
			{
				return Options.GetOption("sfx", 1f);
			}
			set
			{
				Options.SetOption("sfx", value);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00008147 File Offset: 0x00006347
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x00008158 File Offset: 0x00006358
		public static float Music
		{
			get
			{
				return Options.GetOption("music", 1f);
			}
			set
			{
				Options.SetOption("music", value);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00008165 File Offset: 0x00006365
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x00008179 File Offset: 0x00006379
		public static bool UseImperial
		{
			get
			{
				return Options.GetOption("units", Options.defaultUnit) == 1;
			}
			set
			{
				Options.SetOption("units", (!value) ? 0 : 1);
			}
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00008192 File Offset: 0x00006392
		public static int GetOption(string name, int def)
		{
			return SecurePrefs.GetInt(name, def);
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0000819B File Offset: 0x0000639B
		public static void SetOption(string name, int value)
		{
			SecurePrefs.SetInt(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000081BD File Offset: 0x000063BD
		public static float GetOption(string name, float def)
		{
			return SecurePrefs.GetFloat(name, def);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x000081C6 File Offset: 0x000063C6
		public static void SetOption(string name, float value)
		{
			SecurePrefs.SetFloat(name, value);
			SecurePrefs.Save();
			if (Options.SettingsChanged != null)
			{
				Options.SettingsChanged();
			}
		}

		// Token: 0x04000351 RID: 849
		public static int defaultUnit;
	}
}
