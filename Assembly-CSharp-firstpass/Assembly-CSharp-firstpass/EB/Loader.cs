using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x02000086 RID: 134
	public static class Loader
	{
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00007F73 File Offset: 0x00006173
		public static string Folder
		{
			get
			{
				return "android/";
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00022D88 File Offset: 0x00020F88
		public static string DataPath
		{
			get
			{
				if (string.IsNullOrEmpty(Loader._dataPath))
				{
					if (Application.isWebPlayer)
					{
						Loader._dataPath = Application.dataPath + "/" + Loader.Folder;
					}
					else if (Application.platform == RuntimePlatform.Android)
					{
						Loader._dataPath = "jar:file://" + Application.dataPath + "!/assets/";
					}
					else if (Application.platform == RuntimePlatform.IPhonePlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/" + Loader.Folder;
					}
					else if (Application.platform == RuntimePlatform.OSXPlayer)
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../../" + Loader.Folder;
					}
					else
					{
						Loader._dataPath = "file://" + Application.dataPath + "/../" + Loader.Folder;
					}
				}
				return Loader._dataPath;
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00007F7A File Offset: 0x0000617A
		public static void OverridePath(string pack, string path)
		{
			Loader._packs[pack] = path;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00022E78 File Offset: 0x00021078
		public static string GetBaseURL(string pack)
		{
			string empty = string.Empty;
			if (Loader._packs.TryGetValue(pack, out empty))
			{
				return empty;
			}
			return Loader.DataPath + pack + "/";
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00022EB0 File Offset: 0x000210B0
		public static WWW Load(string pack, string path)
		{
			string text = Loader.GetBaseURL(pack) + path;
			if (Loader.CanUseCache)
			{
				Debug.Log("Loading " + text + " from cache", new object[0]);
				return WWW.LoadFromCacheOrDownload(text, 1);
			}
			Debug.Log("Loading " + text, new object[0]);
			return new WWW(text);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x00022F14 File Offset: 0x00021114
		public static string GetBundlePath(string bundleId)
		{
			string text = string.Empty;
			string text2 = bundleId;
			int num = bundleId.LastIndexOf('/');
			if (num >= 0)
			{
				text = bundleId.Substring(0, num + 1);
				text2 = bundleId.Substring(num + 1);
			}
			return string.Format("{0}bundle_{1}.assetbundle", text, text2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00022F5C File Offset: 0x0002115C
		public static WWW LoadBundle(string pack, string bundleId)
		{
			string bundlePath = Loader.GetBundlePath(bundleId);
			return Loader.Load(pack, bundlePath);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00022F78 File Offset: 0x00021178
		public static WWW LoadScene(string pack, string name)
		{
			string text = string.Format("scene_{0}.assetbundle", name);
			return Loader.Load(pack, text);
		}

		// Token: 0x040002FB RID: 763
		public static bool CanUseCache = false;

		// Token: 0x040002FC RID: 764
		private static string _dataPath = string.Empty;

		// Token: 0x040002FD RID: 765
		private static Dictionary<string, string> _packs = new Dictionary<string, string>();
	}
}
