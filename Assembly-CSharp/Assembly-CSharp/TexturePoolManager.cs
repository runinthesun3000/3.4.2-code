using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Collections;
using UnityEngine;

// Token: 0x02000232 RID: 562
public class TexturePoolManager : MonoBehaviour
{
	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x0000B0A3 File Offset: 0x000092A3
	public static TexturePoolManager Instance
	{
		get
		{
			return TexturePoolManager._this;
		}
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x0000B0AA File Offset: 0x000092AA
	private void Awake()
	{
		TexturePoolManager._this = this;
	}

	// Token: 0x06000DC7 RID: 3527 RVA: 0x0005A674 File Offset: 0x00058874
	private void FixedUpdate()
	{
		if (this._loads.Count > 0 && this._concurrentRequests < 4)
		{
			string text = this._loads.Dequeue();
			TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(text);
			if (textureInfo != null && textureInfo.texture == null)
			{
				this._concurrentRequests++;
				base.StartCoroutine(this.ProcessNextTexture(textureInfo));
			}
		}
	}

	// Token: 0x06000DC8 RID: 3528 RVA: 0x0005A6E8 File Offset: 0x000588E8
	private TexturePoolManager.TextureInfo GetTextureInfo(string textureName)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.textureName == textureName)
			{
				return textureInfo;
			}
		}
		return null;
	}

	// Token: 0x06000DC9 RID: 3529 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Print()
	{
	}

	// Token: 0x06000DCA RID: 3530 RVA: 0x0005A758 File Offset: 0x00058958
	private void Evict()
	{
		List<TexturePoolManager.TextureInfo> list = new List<TexturePoolManager.TextureInfo>();
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			if (textureInfo.refCount <= 0)
			{
				list.Add(textureInfo);
			}
		}
		if (list.Count > 48)
		{
			list.Sort(delegate(TexturePoolManager.TextureInfo ti1, TexturePoolManager.TextureInfo ti2)
			{
				if (ti1.size != ti2.size)
				{
					return ti2.size - ti1.size;
				}
				if (ti1.time > ti2.time)
				{
					return 1;
				}
				if (ti1.time < ti2.time)
				{
					return -1;
				}
				return 0;
			});
			this.Print();
			int num = list.Count - 48;
			int num2 = 0;
			while (num2 < list.Count && num2 < num)
			{
				TexturePoolManager.TextureInfo textureInfo2 = list[num2];
				global::UnityEngine.Object.Destroy(textureInfo2.texture);
				this._all.Remove(textureInfo2);
				this._evictions++;
				num2++;
			}
		}
		if (this._evictions >= 16)
		{
			this._evictions = 0;
		}
	}

	// Token: 0x06000DCB RID: 3531 RVA: 0x0000B0B2 File Offset: 0x000092B2
	public static string GetUrl(string texture)
	{
		if (texture.StartsWith("http://") || texture.StartsWith("https://") || texture.StartsWith("file://"))
		{
			return texture;
		}
		return Assets.FindDiskAsset(texture);
	}

	// Token: 0x06000DCC RID: 3532 RVA: 0x0005A870 File Offset: 0x00058A70
	private IEnumerator ProcessNextTexture(TexturePoolManager.TextureInfo info)
	{
		string url = TexturePoolManager.GetUrl(info.textureName);
		this.Evict();
		WWW textureLoader = null;
		for (int i = 0; i < 5; i++)
		{
			textureLoader = new WWW(url);
			yield return textureLoader;
			if (string.IsNullOrEmpty(textureLoader.error))
			{
				break;
			}
			if (url.StartsWith("file://"))
			{
				break;
			}
			global::EB.Debug.LogWarning("COULD NOT FIND TEXTURE: " + url, new object[0]);
			yield return new WaitForSeconds(0.5f * (float)i);
		}
		if (Application.isEditor)
		{
			yield return new WaitForSeconds(0.15f);
		}
		if (string.IsNullOrEmpty(textureLoader.error))
		{
			info.texture = textureLoader.textureNonReadable;
			info.texture.wrapMode = TextureWrapMode.Clamp;
			info.texture.name = info.textureName;
			info.DoCallbacks();
		}
		else
		{
			info.DoCallbacks();
		}
		textureLoader.Dispose();
		this._concurrentRequests--;
		yield break;
	}

	// Token: 0x06000DCD RID: 3533 RVA: 0x0005A89C File Offset: 0x00058A9C
	public void ClearPool(bool forceGarbageCollect = false)
	{
		foreach (TexturePoolManager.TextureInfo textureInfo in this._all)
		{
			global::UnityEngine.Object.Destroy(textureInfo.texture);
		}
		this._all.Clear();
		this._evictions = 0;
		if (forceGarbageCollect && Assets.RequiresUnloadAssets())
		{
			Assets.UnloadUnusedAssets();
		}
	}

	// Token: 0x06000DCE RID: 3534 RVA: 0x0005A924 File Offset: 0x00058B24
	public void ReleaseTexture(string textureName)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount--;
		}
	}

	// Token: 0x06000DCF RID: 3535 RVA: 0x0000B0EC File Offset: 0x000092EC
	public void LoadTexture(string textureName, MonoBehaviour obj, global::EB.Action<Texture2D> cb)
	{
		this.LoadTexture(textureName, SafeAction.Wrap<Texture2D>(obj, cb));
	}

	// Token: 0x06000DD0 RID: 3536 RVA: 0x0005A95C File Offset: 0x00058B5C
	private void LoadTexture(string textureName, global::EB.Action<Texture2D> cb)
	{
		if (string.IsNullOrEmpty(textureName))
		{
			global::UnityEngine.Debug.LogWarning("Attempt to load empty texture.");
			return;
		}
		TexturePoolManager.TextureInfo textureInfo = this.GetTextureInfo(textureName);
		if (textureInfo != null)
		{
			textureInfo.refCount++;
			textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
			if (textureInfo.texture != null)
			{
				if (cb != null)
				{
					cb(textureInfo.texture);
				}
			}
			else
			{
				textureInfo.callbacks.Add(cb);
				this._loads.Add(textureName);
			}
			return;
		}
		textureInfo = new TexturePoolManager.TextureInfo();
		textureInfo.textureName = textureName;
		textureInfo.refCount = 1;
		textureInfo.time = global::UnityEngine.Time.realtimeSinceStartup;
		textureInfo.callbacks.Add(cb);
		this._all.Add(textureInfo);
		this._loads.Add(textureName);
	}

	// Token: 0x04000E17 RID: 3607
	private const int kMaxConcurrentRequests = 4;

	// Token: 0x04000E18 RID: 3608
	private const int kPoolSize = 48;

	// Token: 0x04000E19 RID: 3609
	private const int kGCAfterEvictions = 16;

	// Token: 0x04000E1A RID: 3610
	private static TexturePoolManager _this;

	// Token: 0x04000E1B RID: 3611
	private int _concurrentRequests;

	// Token: 0x04000E1C RID: 3612
	private int _evictions;

	// Token: 0x04000E1D RID: 3613
	private List<TexturePoolManager.TextureInfo> _all = new List<TexturePoolManager.TextureInfo>();

	// Token: 0x04000E1E RID: 3614
	private global::EB.Collections.Queue<string> _loads = new global::EB.Collections.Queue<string>();

	// Token: 0x02000233 RID: 563
	private class TextureInfo
	{
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0000B10F File Offset: 0x0000930F
		public int size
		{
			get
			{
				if (this.texture != null)
				{
					return this.texture.width * this.texture.height;
				}
				return 0;
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0005AA80 File Offset: 0x00058C80
		public void DoCallbacks()
		{
			while (this.callbacks.Count > 0)
			{
				global::EB.Action<Texture2D> action = this.callbacks[this.callbacks.Count - 1];
				this.callbacks.RemoveAt(this.callbacks.Count - 1);
				if (action != null)
				{
					action(this.texture);
				}
			}
		}

		// Token: 0x04000E20 RID: 3616
		public string textureName;

		// Token: 0x04000E21 RID: 3617
		public Texture2D texture;

		// Token: 0x04000E22 RID: 3618
		public float time;

		// Token: 0x04000E23 RID: 3619
		public List<global::EB.Action<Texture2D>> callbacks = new List<global::EB.Action<Texture2D>>();

		// Token: 0x04000E24 RID: 3620
		public int refCount;
	}
}
