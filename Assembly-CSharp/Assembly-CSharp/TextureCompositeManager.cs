using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000230 RID: 560
public class TextureCompositeManager : MonoBehaviour
{
	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0000B065 File Offset: 0x00009265
	public static TextureCompositeManager Instance
	{
		get
		{
			return TextureCompositeManager._this;
		}
	}

	// Token: 0x06000DBC RID: 3516 RVA: 0x0005A0CC File Offset: 0x000582CC
	public static void Create()
	{
		if (TextureCompositeManager._this == null)
		{
			GameObject gameObject = new GameObject("TextureCompositeManager");
			TextureCompositeManager._this = gameObject.AddComponent<TextureCompositeManager>();
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
	}

	// Token: 0x06000DBD RID: 3517 RVA: 0x0005A110 File Offset: 0x00058310
	private RenderTextureFormat GetCompositeRenderTextureFormat()
	{
		RenderTextureFormat[] array = new RenderTextureFormat[2];
		array[0] = RenderTextureFormat.ARGB4444;
		RenderTextureFormat[] array2 = array;
		foreach (RenderTextureFormat renderTextureFormat in array2)
		{
			if (SystemInfo.SupportsRenderTextureFormat(renderTextureFormat))
			{
				return renderTextureFormat;
			}
		}
		return RenderTextureFormat.Default;
	}

	// Token: 0x06000DBE RID: 3518 RVA: 0x0005A150 File Offset: 0x00058350
	private void Start()
	{
		RenderTextureFormat compositeRenderTextureFormat = this.GetCompositeRenderTextureFormat();
		this.m_RenderTexture = new RenderTexture(1024, 1024, 0, compositeRenderTextureFormat);
		this.m_RenderTexture.isPowerOfTwo = true;
		this.m_RenderTexture.hideFlags = HideFlags.HideAndDontSave;
		this.m_RenderTexture.name = "CompositeTexturePlayer";
		this.m_RenderTexture.Create();
		this.m_RenderTextureAI = new RenderTexture(512, 512, 0, compositeRenderTextureFormat);
		this.m_RenderTextureAI.isPowerOfTwo = true;
		this.m_RenderTextureAI.hideFlags = HideFlags.HideAndDontSave;
		this.m_RenderTextureAI.name = "CompositeTextureAI";
		this.m_RenderTextureAI.Create();
		this.m_CompositeShader = Shader.Find("EBG/Car/TextureComposite");
		if (!this.m_CompositeShader)
		{
			global::UnityEngine.Debug.Log("Couldn't find texture composite shader");
		}
		this.m_CompositeMaterialBody = new Material(this.m_CompositeShader);
		this.m_CompositeMaterialHood = new Material(this.m_CompositeShader);
		this.m_CompositeMaterialBody.hideFlags = HideFlags.NotEditable;
		this.m_CompositeMaterialHood.hideFlags = HideFlags.NotEditable;
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_CompositeMaterialBody);
		global::UnityEngine.Object.DontDestroyOnLoad(this.m_CompositeMaterialHood);
		this.m_LayerMask = LayerMask.NameToLayer("DecalComposite");
		GameObject gameObject = new GameObject("decal camera", new Type[] { typeof(Camera) });
		global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
		this.m_Camera = gameObject.camera;
		this.m_Camera.isOrthoGraphic = true;
		this.m_Camera.orthographicSize = 1f;
		this.m_Camera.nearClipPlane = -1f;
		this.m_Camera.farClipPlane = 1E+11f;
		this.m_Camera.clearFlags = CameraClearFlags.Nothing;
		this.m_Camera.targetTexture = this.m_RenderTexture;
		this.m_Camera.depthTextureMode = DepthTextureMode.None;
		this.m_Camera.cullingMask = 1 << this.m_LayerMask;
		this.m_Camera.enabled = false;
		this.m_Camera.gameObject.hideFlags = HideFlags.HideAndDontSave;
	}

	// Token: 0x06000DBF RID: 3519 RVA: 0x0005A350 File Offset: 0x00058550
	private void OnDestroy()
	{
		if (this.m_Camera)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_Camera);
		}
		global::UnityEngine.Object.Destroy(this.m_RenderTexture);
		global::UnityEngine.Object.Destroy(this.m_RenderTextureAI);
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeShader);
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterialBody);
		global::UnityEngine.Object.DestroyImmediate(this.m_CompositeMaterialHood);
		TextureCompositeManager._this = null;
	}

	// Token: 0x06000DC0 RID: 3520 RVA: 0x0005A3B8 File Offset: 0x000585B8
	public void CompositeTextures(GameObject car, bool isAI)
	{
		Coroutines.EndOfFrame(delegate
		{
			this._CompositeTextures(car, isAI);
		});
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x0005A3F4 File Offset: 0x000585F4
	public void _CompositeTextures(GameObject car, bool isAI)
	{
		if (car == null)
		{
			return;
		}
		RenderTexture renderTexture = ((!isAI) ? this.m_RenderTexture : this.m_RenderTextureAI);
		List<GameObject> bodyPartObjects = CarCreator.GetBodyPartObjects(CarDB.PART_CATEGORY.BODY, car);
		GameObject gameObject = new GameObject("mesh", new Type[]
		{
			typeof(MeshFilter),
			typeof(MeshRenderer)
		});
		GameObject gameObject2 = new GameObject("mesh", new Type[]
		{
			typeof(MeshFilter),
			typeof(MeshRenderer)
		});
		MeshRenderer component = bodyPartObjects[0].transform.GetChild(0).gameObject.GetComponent<MeshRenderer>();
		MeshFilter component2 = bodyPartObjects[0].transform.GetChild(0).gameObject.GetComponent<MeshFilter>();
		gameObject.GetComponent<MeshFilter>().sharedMesh = component2.sharedMesh;
		Texture texture = component.sharedMaterial.GetTexture("_MainTex");
		Texture texture2 = component.sharedMaterial.GetTexture("_DecalTex");
		Graphics.Blit(texture2, renderTexture);
		this.m_CompositeMaterialBody.SetTexture("_DecalTexture", texture);
		gameObject.GetComponent<MeshRenderer>().sharedMaterial = this.m_CompositeMaterialBody;
		Util.SetLayerRecursive(gameObject, this.m_LayerMask);
		MeshRenderer component3 = bodyPartObjects[0].transform.GetChild(1).gameObject.GetComponent<MeshRenderer>();
		MeshFilter component4 = bodyPartObjects[0].transform.GetChild(1).gameObject.GetComponent<MeshFilter>();
		gameObject2.GetComponent<MeshFilter>().sharedMesh = component4.sharedMesh;
		Texture texture3 = component3.sharedMaterial.GetTexture("_MainTex");
		this.m_CompositeMaterialHood.SetTexture("_DecalTexture", texture3);
		gameObject2.GetComponent<MeshRenderer>().sharedMaterial = this.m_CompositeMaterialHood;
		Util.SetLayerRecursive(gameObject2, this.m_LayerMask);
		this.m_Camera.targetTexture = renderTexture;
		this.m_Camera.Render();
		this.m_Camera.targetTexture = null;
		RenderTexture.active = null;
		global::UnityEngine.Object.Destroy(gameObject);
		global::UnityEngine.Object.Destroy(gameObject2);
		if (renderTexture.texelSize.y < 0f)
		{
			component.material.SetTextureScale("_DecalTex", new Vector2(1f, -1f));
			component3.material.SetTextureScale("_DecalTex", new Vector2(1f, -1f));
		}
		component.material.SetTexture("_MainTex", renderTexture);
		component3.material.SetTexture("_MainTex", renderTexture);
	}

	// Token: 0x04000E0A RID: 3594
	private const int TEXTURE_SIZE = 1024;

	// Token: 0x04000E0B RID: 3595
	private const int TEXTURE_SIZE_AI = 512;

	// Token: 0x04000E0C RID: 3596
	private static TextureCompositeManager _this;

	// Token: 0x04000E0D RID: 3597
	private RenderTexture m_RenderTexture;

	// Token: 0x04000E0E RID: 3598
	private RenderTexture m_RenderTextureAI;

	// Token: 0x04000E0F RID: 3599
	private Shader m_CompositeShader;

	// Token: 0x04000E10 RID: 3600
	private Material m_CompositeMaterialBody;

	// Token: 0x04000E11 RID: 3601
	private Material m_CompositeMaterialHood;

	// Token: 0x04000E12 RID: 3602
	private Camera m_Camera;

	// Token: 0x04000E13 RID: 3603
	private int m_LayerMask;
}
