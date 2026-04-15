using System;
using System.Collections;
using System.Collections.Generic;
using EB.Sparx;
using UnityEngine;

namespace EB
{
	// Token: 0x020000B0 RID: 176
	public static class Version
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00008763 File Offset: 0x00006963
		public static string GetUDID()
		{
			return SystemInfo.deviceUniqueIdentifier;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00026AAC File Offset: 0x00024CAC
		public static Hashtable GetDeviceInfo()
		{
			Hashtable hashtable = new Hashtable();
			hashtable["mac"] = Version.GetMACAddress();
			hashtable["device_id"] = Version.GetAndroidDeviceID();
			hashtable["model"] = SystemInfo.deviceModel;
			return hashtable;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0000876A File Offset: 0x0000696A
		public static string GetVersion()
		{
			if (string.IsNullOrEmpty(Version._version))
			{
				Version._version = Assets.Load<TextAsset>("version").text;
			}
			return Version._version;
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00008794 File Offset: 0x00006994
		public static string GetLocale()
		{
			return Version.GetLanguageCode() + "_" + Version.GetCountryCode();
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00026AF0 File Offset: 0x00024CF0
		public static Language GetDefaultLanguageFromLanguageCode()
		{
			string preferredLanguageCode = Version.GetPreferredLanguageCode();
			Debug.Log("----------Language: " + preferredLanguageCode, new object[0]);
			if (Symbols.LanguageCode.ContainsKey(preferredLanguageCode))
			{
				return Symbols.LanguageCode[preferredLanguageCode];
			}
			return Symbols.LanguageCode["en"];
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00026B44 File Offset: 0x00024D44
		public static Country GetCountry()
		{
			string text = Version.GetCountryCode();
			string country = (Hub.Instance.LoginManager as LoginManagerKabam).Country;
			if (!string.IsNullOrEmpty(country))
			{
				text = country;
			}
			return Version.GetCountryFromCountryCode(text);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000087AA File Offset: 0x000069AA
		public static bool IsNorthAmerica()
		{
			return Version.IsCountryUS() || Version.GetCountry() == Country.Canada;
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x00026B80 File Offset: 0x00024D80
		public static bool IsCountryUS()
		{
			string countryCode = Version.GetCountryCode();
			return Symbols.CountryCode.ContainsKey(countryCode) && Symbols.CountryCode[countryCode] == Country.USA;
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x00026BB8 File Offset: 0x00024DB8
		public static Country GetCountryFromCountryCode(string country)
		{
			Debug.Log("----------Country: " + country, new object[0]);
			if (Symbols.CountryCode.ContainsKey(country))
			{
				return Symbols.CountryCode[country];
			}
			return Symbols.CountryCode["US"];
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000087C1 File Offset: 0x000069C1
		public static string GetPreferredLanguageCode()
		{
			return Version.GetLanguageCode();
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00026C08 File Offset: 0x00024E08
		public static string GetLanguageCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			string text = androidJavaObject3.Call<string>("toString", new object[0]);
			string text2 = text.Substring(0, 2);
			string text3;
			if (text2.StartsWith("zh"))
			{
				text3 = text;
				if (text3 != null)
				{
					if (Version.<>f__switch$map2 == null)
					{
						Version.<>f__switch$map2 = new Dictionary<string, int>(17)
						{
							{ "zh", 0 },
							{ "zh_CN", 0 },
							{ "zh_rCN", 0 },
							{ "zh_Hans", 0 },
							{ "zh_Hans_CN", 0 },
							{ "zh_Hans_HK", 0 },
							{ "zh_Hans_MO", 0 },
							{ "zh_Hans_SG", 0 },
							{ "zh_SG", 0 },
							{ "zh_TW", 1 },
							{ "zh_rTW", 1 },
							{ "zh_Hant", 1 },
							{ "zh_Hant_HK", 1 },
							{ "zh_HK", 1 },
							{ "zh_Hant_MO", 1 },
							{ "zh_MO", 1 },
							{ "zh_Hant_TW", 1 }
						};
					}
					int num;
					if (Version.<>f__switch$map2.TryGetValue(text3, out num))
					{
						if (num == 0)
						{
							return Localizer.GetLanguageCode(Language.ChineseSimplified);
						}
						if (num == 1)
						{
							return Localizer.GetLanguageCode(Language.ChineseTraditional);
						}
					}
				}
				return Localizer.GetLanguageCode(Language.ChineseSimplified);
			}
			text3 = text2;
			if (text3 != null)
			{
				if (Version.<>f__switch$map3 == null)
				{
					Version.<>f__switch$map3 = new Dictionary<string, int>(10)
					{
						{ "en", 0 },
						{ "fr", 0 },
						{ "it", 0 },
						{ "de", 0 },
						{ "es", 0 },
						{ "pt", 0 },
						{ "ru", 0 },
						{ "ko", 0 },
						{ "ja", 0 },
						{ "tr", 0 }
					};
				}
				int num;
				if (Version.<>f__switch$map3.TryGetValue(text3, out num))
				{
					if (num == 0)
					{
						return text2;
					}
				}
			}
			return "en";
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x00026E9C File Offset: 0x0002509C
		public static string GetCountryCode()
		{
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
			AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
			AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getResources", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("getConfiguration", new object[0]);
			AndroidJavaObject androidJavaObject3 = androidJavaObject2.Get<AndroidJavaObject>("locale");
			return androidJavaObject3.Call<string>("getCountry", new object[0]);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00026F04 File Offset: 0x00025104
		public static int GetChangeList()
		{
			string version = Version.GetVersion();
			int num;
			try
			{
				string[] array = version.Split(new char[] { '.' });
				num = int.Parse(array[array.Length - 1]);
			}
			catch
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00026F60 File Offset: 0x00025160
		public static string GetAndroidDeviceID()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("GetDeviceID", new object[0]);
			}
			return text;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00026F98 File Offset: 0x00025198
		public static string GetMACAddress()
		{
			string text = string.Empty;
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.explodingbarrel.android.UnityAndroidDeviceInfo");
			if (androidJavaClass != null)
			{
				text = androidJavaClass.CallStatic<string>("WifiMacAddress", new object[0]);
				text = text.Replace(":", string.Empty);
			}
			return text;
		}

		// Token: 0x04000384 RID: 900
		private static string _version = string.Empty;
	}
}
