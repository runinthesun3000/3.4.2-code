using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class LightmapController : MonoBehaviour
{
	// Token: 0x1700001F RID: 31
	// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002AD6 File Offset: 0x00000CD6
	public static LightmapController Instance
	{
		get
		{
			return LightmapController._instance;
		}
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00002ADD File Offset: 0x00000CDD
	private void Awake()
	{
		LightmapController._instance = this;
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00002AE5 File Offset: 0x00000CE5
	public void LoadGarageLightMaps()
	{
		this.offsets.Clear();
		LightmapSettings.lightmaps = new LightmapData[0];
		this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece("garage_clean"), "garage_clean");
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00002B13 File Offset: 0x00000D13
	public void ResetLightMaps()
	{
		base.StartCoroutine("SetLightmaps");
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00012EBC File Offset: 0x000110BC
	private bool IsLightMapLayer(int layer)
	{
		return layer == LayerMask.NameToLayer("environment") || layer == LayerMask.NameToLayer("props") || layer == LayerMask.NameToLayer("road_decal") || layer == LayerMask.NameToLayer("environment_far") || layer == LayerMask.NameToLayer("ground") || layer == LayerMask.NameToLayer("bright");
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00012F2C File Offset: 0x0001112C
	public void GetLightmapsFor(GameObject theGameObject)
	{
		foreach (Renderer renderer in theGameObject.GetComponentsInChildren<Renderer>())
		{
			GameObject gameObject = renderer.gameObject;
			if (gameObject.renderer != null && this.IsLightMapLayer(gameObject.gameObject.layer) && gameObject.renderer.lightmapIndex >= 0 && gameObject.renderer.lightmapIndex != 254)
			{
				string name = gameObject.transform.root.name;
				if (this.offsets.ContainsKey(name))
				{
					gameObject.renderer.lightmapIndex += (int)this.offsets[name];
				}
				else
				{
					gameObject.renderer.lightmapIndex += this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece(name), name);
				}
			}
		}
	}

	// Token: 0x060000B8 RID: 184 RVA: 0x0001301C File Offset: 0x0001121C
	private IEnumerator SetLightmaps()
	{
		this.offsets.Clear();
		LightmapSettings.lightmaps = new LightmapData[0];
		yield return new WaitForEndOfFrame();
		global::UnityEngine.Object[] allObjects = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject));
		foreach (global::UnityEngine.Object obj in allObjects)
		{
			GameObject go = (GameObject)obj;
			if (go.renderer != null && this.IsLightMapLayer(go.layer) && go.renderer.lightmapIndex >= 0 && go.renderer.lightmapIndex != 254)
			{
				string pieceName = go.transform.root.name;
				if (pieceName.Contains("Warehouse"))
				{
					pieceName = "Warehouse_Interior_01";
				}
				if (this.offsets.ContainsKey(pieceName))
				{
					go.renderer.lightmapIndex += (int)this.offsets[pieceName];
				}
				else
				{
					go.renderer.lightmapIndex += this.CopyLightmapsToScene(LightmapController.GetLightmapsForPiece(pieceName), pieceName);
				}
			}
		}
		yield break;
	}

	// Token: 0x060000B9 RID: 185 RVA: 0x00013038 File Offset: 0x00011238
	private static LightmapData[] GetLightmapsForPiece(string name)
	{
		string text = string.Empty;
		if (name.Contains("Warehouse"))
		{
			if (LightmapController.Instance.offsets.ContainsKey("Warehouse_Interior_01"))
			{
				return new LightmapData[0];
			}
			text = "Bundles/environments/Lightmaps/Warehouse_Interior_01";
		}
		else if (name.Contains("garage"))
		{
			if (LightmapController.Instance.offsets.ContainsKey("garage_clean"))
			{
				return new LightmapData[0];
			}
			text = "Bundles/environments/Lightmaps/garage_clean";
		}
		else
		{
			text = "Assets/LightmapsMerged/" + name;
		}
		global::UnityEngine.Object[] array = Assets.LoadAll(text, typeof(global::UnityEngine.Object));
		if (array == null)
		{
			return new LightmapData[0];
		}
		int num = array.Length;
		LightmapData[] array2 = new LightmapData[num];
		int num2 = 0;
		foreach (global::UnityEngine.Object @object in array)
		{
			if (@object.GetType() == typeof(Texture2D))
			{
				LightmapData lightmapData = new LightmapData();
				lightmapData.lightmapFar = (Texture2D)@object;
				array2[num2++] = lightmapData;
			}
		}
		return array2;
	}

	// Token: 0x060000BA RID: 186 RVA: 0x00013154 File Offset: 0x00011354
	private int CopyLightmapsToScene(LightmapData[] lightmaps, string pieceName)
	{
		int num = LightmapSettings.lightmaps.Length;
		LightmapData[] array = new LightmapData[LightmapSettings.lightmaps.Length + lightmaps.Length];
		LightmapSettings.lightmaps.CopyTo(array, 0);
		lightmaps.CopyTo(array, num);
		LightmapSettings.lightmaps = array;
		this.offsets.Add(pieceName, num);
		return (int)this.offsets[pieceName];
	}

	// Token: 0x0400005E RID: 94
	private static LightmapController _instance;

	// Token: 0x0400005F RID: 95
	public Hashtable offsets = new Hashtable();
}
