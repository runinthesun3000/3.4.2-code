using System;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000090 RID: 144
public class Selector : MonoBehaviour
{
	// Token: 0x06000437 RID: 1079 RVA: 0x00027864 File Offset: 0x00025A64
	private void Awake()
	{
		foreach (object obj in Enum.GetValues(typeof(Language)))
		{
			Language language = (Language)((int)obj);
			if (language != Language.Unknown)
			{
				this.languages.Add(language.ToString());
				this.languageValues.Add(language);
			}
			else
			{
				this.languages.Add("Auto");
				this.languageValues.Add(language);
			}
		}
		Setup.NoStats = true;
	}

	// Token: 0x06000438 RID: 1080 RVA: 0x00027918 File Offset: 0x00025B18
	private void Update()
	{
		if (Device.MobilePlatform == "amazonapp")
		{
			if (SystemInfo.deviceModel == "Amazon KFAPWA" || SystemInfo.deviceModel == "Amazon KFAPWI" || SystemInfo.deviceModel == "Amazon KFTHWA" || SystemInfo.deviceModel == "Amazon KFTHWI" || SystemInfo.deviceModel == "Amazon KFSOWI")
			{
				if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
				{
					Screen.orientation = ScreenOrientation.LandscapeRight;
				}
				else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
				{
					Screen.orientation = ScreenOrientation.LandscapeLeft;
				}
			}
			else if (Input.deviceOrientation == DeviceOrientation.LandscapeLeft)
			{
				Screen.orientation = ScreenOrientation.LandscapeLeft;
			}
			else if (Input.deviceOrientation == DeviceOrientation.LandscapeRight)
			{
				Screen.orientation = ScreenOrientation.LandscapeRight;
			}
		}
	}

	// Token: 0x06000439 RID: 1081 RVA: 0x000227B8 File Offset: 0x000209B8
	private int IntField(int value, params GUILayoutOption[] options)
	{
		string text = GUILayout.TextField(value.ToString(), options);
		int num;
		if (int.TryParse(text, out num))
		{
			return num;
		}
		return value;
	}

	// Token: 0x0600043A RID: 1082 RVA: 0x000279F0 File Offset: 0x00025BF0
	private void OnGUI()
	{
		float num = (float)Screen.width / 1.5f;
		int num2 = Screen.height / 7;
		GUILayout.BeginArea(new Rect(0f, 0f, (float)Screen.width, (float)Screen.height));
		GUILayout.BeginVertical(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		if (GUILayout.Button("Production", new GUILayoutOption[]
		{
			GUILayout.Width(num / 2f),
			GUILayout.Height((float)num2)
		}))
		{
			Setup.ApiEndPoint = "https://api.fast.sparx.io";
			Application.LoadLevel("1_boot");
		}
		if (GUILayout.Button("Development", new GUILayoutOption[]
		{
			GUILayout.Width(num / 2f),
			GUILayout.Height((float)num2)
		}))
		{
			Setup.ApiEndPoint = "https://api-dev.fast.sparx.io";
			Application.LoadLevel("1_boot");
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		foreach (string text in this.localIps)
		{
			if (GUILayout.Button(text, new GUILayoutOption[]
			{
				GUILayout.Width(num / (float)this.localIps.Length),
				GUILayout.Height((float)num2)
			}))
			{
				Setup.ApiEndPoint = "https://" + text;
				Application.LoadLevel("1_boot");
			}
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		int num3 = 7;
		if (GUILayout.Button("New UDID", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			DebugMenu.DeletePlayerPrefs();
			string text2 = Device.NewUniqueIdentifier();
			PlayerPrefs.Save();
			global::EB.Debug.Log("udid: " + text2, new object[0]);
		}
		if (GUILayout.Button("Set All Tutorials\nCompleted", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			DebugSettings.SkipTutorials = true;
		}
		if (GUILayout.Button("Unlock All", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			DebugSettings.UnlockAll = true;
		}
		if (GUILayout.Button("Rainbow", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			Localizer.ShowStatuses = true;
		}
		if (GUILayout.Button("Show IDs", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			Localizer.ShowStringIds = true;
		}
		if (GUILayout.Button("WebView", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			ScreenManager.OpenWebView(ScreenManager.PageType.TournamentInfo, true);
		}
		if (GUILayout.Button("Show TrialPay", new GUILayoutOption[]
		{
			GUILayout.Width(num / (float)num3),
			GUILayout.Height((float)num2)
		}))
		{
			GarageUI.debugForceShowTrialPay = true;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		this._language = GUILayout.SelectionGrid(this._language, this.languages.ToArray(), 6, new GUILayoutOption[]
		{
			GUILayout.Height((float)(num2 * 2)),
			GUILayout.Width(num)
		});
		Setup.Locale = this.languageValues[this._language];
		Setup.ForceSelectLanguage = true;
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(new GUILayoutOption[0]);
		GUILayout.FlexibleSpace();
		GUILayout.Label("Length of Day (seconds) for Daily Races", new GUILayoutOption[0]);
		this._dayPeriod = this.IntField(this._dayPeriod, new GUILayoutOption[]
		{
			GUILayout.Width(num / 4f),
			GUILayout.MinHeight(50f)
		});
		if (GUILayout.Button("Set Length of Day", new GUILayoutOption[]
		{
			GUILayout.Width(num / 4f),
			GUILayout.MinHeight(50f)
		}))
		{
			DailyRaceManager.DailyRacesPeriod = this._dayPeriod;
		}
		GUILayout.FlexibleSpace();
		GUILayout.EndHorizontal();
		GUILayout.FlexibleSpace();
		GUILayout.EndVertical();
		GUILayout.EndArea();
	}

	// Token: 0x04000449 RID: 1097
	private int _language;

	// Token: 0x0400044A RID: 1098
	private int _dayPeriod = 86400;

	// Token: 0x0400044B RID: 1099
	private List<string> languages = new List<string>();

	// Token: 0x0400044C RID: 1100
	private List<Language> languageValues = new List<Language>();

	// Token: 0x0400044D RID: 1101
	private string[] localIps = new string[] { "127.0.0.1", "10.10.1.106", "10.10.1.111", "192.168.1.142", "192.168.1.11", "10.210.0.37" };
}
