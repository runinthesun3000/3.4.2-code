using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009E RID: 158
	public static class SecurePrefs
	{
		// Token: 0x06000505 RID: 1285 RVA: 0x00007BE7 File Offset: 0x00005DE7
		private static string GetKey(string key)
		{
			return key;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00024BA4 File Offset: 0x00022DA4
		private static byte[] Get(string key)
		{
			string @string = PlayerPrefs.GetString(SecurePrefs.GetKey(key), string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return SignedRequest.Parse(@string, SecurePrefs.Key);
			}
			return null;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00008406 File Offset: 0x00006606
		private static void Set(string key, byte[] data)
		{
			if (data != null)
			{
				PlayerPrefs.SetString(SecurePrefs.GetKey(key), SignedRequest.Stringify(data, SecurePrefs.Key));
			}
			else
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(key));
			}
			SecurePrefs.Save();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00008439 File Offset: 0x00006639
		public static void Save()
		{
			PlayerPrefs.Save();
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00024BDC File Offset: 0x00022DDC
		public static void DeleteKey(params string[] keys)
		{
			foreach (string text in keys)
			{
				PlayerPrefs.DeleteKey(SecurePrefs.GetKey(text));
			}
			SecurePrefs.Save();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00024C14 File Offset: 0x00022E14
		public static int GetInt(string key, int defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToInt32(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00008440 File Offset: 0x00006640
		public static void SetInt(string key, int value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00024C38 File Offset: 0x00022E38
		public static float GetFloat(string key, float defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return BitConverter.ToSingle(array, 0);
			}
			return defaultValue;
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x0000844E File Offset: 0x0000664E
		public static void SetFloat(string key, float value)
		{
			SecurePrefs.Set(key, BitConverter.GetBytes(value));
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00024C5C File Offset: 0x00022E5C
		public static string GetString(string key, string defaultValue)
		{
			byte[] array = SecurePrefs.Get(key);
			if (array != null)
			{
				return Encoding.GetString(array);
			}
			return defaultValue;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0000845C File Offset: 0x0000665C
		public static void SetString(string key, string value)
		{
			SecurePrefs.Set(key, Encoding.GetBytes(value));
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00024C80 File Offset: 0x00022E80
		public static object GetJSON(string key)
		{
			string @string = SecurePrefs.GetString(key, string.Empty);
			if (!string.IsNullOrEmpty(@string))
			{
				return JSON.Parse(@string);
			}
			return null;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00024CAC File Offset: 0x00022EAC
		public static string SetJSON(string key, object json)
		{
			string text = JSON.Stringify(json);
			SecurePrefs.SetString(key, text);
			return text;
		}

		// Token: 0x04000361 RID: 865
		public static Hmac Key = Hmac.Sha1(Crypto.CreateKey("3498=32wcqeDS#!wfad93r2/3tf"));
	}
}
