using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x0200005B RID: 91
internal class CoreAssets : MonoBehaviour
{
	// Token: 0x1700004A RID: 74
	// (get) Token: 0x0600032F RID: 815 RVA: 0x0001E608 File Offset: 0x0001C808
	public static CoreAssets Instance
	{
		get
		{
			if (CoreAssets._this == null)
			{
				GameObject gameObject = new GameObject("_Assets");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				CoreAssets._this = gameObject.AddComponent<CoreAssets>();
			}
			return CoreAssets._this;
		}
	}

	// Token: 0x06000330 RID: 816 RVA: 0x0001E650 File Offset: 0x0001C850
	private int IndexOf(string path)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].path == path)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x0001E698 File Offset: 0x0001C898
	private int IndexOf(global::UnityEngine.Object asset)
	{
		for (int i = 0; i < this.Loaded.Count; i++)
		{
			if (this.Loaded[i].asset == asset)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000332 RID: 818 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
	public global::UnityEngine.Object Find(string path)
	{
		int num = this.IndexOf(path);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount++;
			return info.asset;
		}
		return null;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x00007332 File Offset: 0x00005532
	private void OnDestroy()
	{
		this.Loaded.Clear();
	}

	// Token: 0x06000334 RID: 820 RVA: 0x0001E720 File Offset: 0x0001C920
	public void Add(string path, global::UnityEngine.Object asset, AssetSource source)
	{
		int num = this.IndexOf(path);
		if (num == -1)
		{
			num = this.Loaded.Count;
			this.Loaded.Add(new CoreAssets.Info
			{
				path = path,
				asset = asset,
				source = source
			});
		}
		else
		{
			global::EB.Debug.LogError("Error: loaded asset more than once for path " + path, new object[0]);
		}
		this.Loaded[num].refCount++;
	}

	// Token: 0x06000335 RID: 821 RVA: 0x0001E7A4 File Offset: 0x0001C9A4
	public bool Unload(global::UnityEngine.Object asset)
	{
		int num = this.IndexOf(asset);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x0001E7F0 File Offset: 0x0001C9F0
	public bool Unload(string name)
	{
		int num = this.IndexOf(name);
		if (num >= 0)
		{
			CoreAssets.Info info = this.Loaded[num];
			info.refCount--;
			if (info.refCount == 0)
			{
				this.Unload(num);
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0001E83C File Offset: 0x0001CA3C
	private void Unload(int index)
	{
		CoreAssets.Info info = this.Loaded[index];
		if (info.asset != null)
		{
			AssetSource source = info.source;
			if (source != AssetSource.Resources)
			{
				if (source != AssetSource.Bundle)
				{
				}
			}
			else if (!(info.asset is GameObject))
			{
				Resources.UnloadAsset(info.asset);
			}
			info.asset = null;
		}
		this.Loaded[index] = this.Loaded[this.Loaded.Count - 1];
		this.Loaded.RemoveAt(this.Loaded.Count - 1);
	}

	// Token: 0x0400026A RID: 618
	public List<CoreAssets.Info> Loaded = new List<CoreAssets.Info>();

	// Token: 0x0400026B RID: 619
	private static CoreAssets _this;

	// Token: 0x0200005C RID: 92
	[global::System.Serializable]
	public class Info
	{
		// Token: 0x0400026C RID: 620
		public string path;

		// Token: 0x0400026D RID: 621
		public global::UnityEngine.Object asset;

		// Token: 0x0400026E RID: 622
		public int refCount;

		// Token: 0x0400026F RID: 623
		public AssetSource source;
	}
}
