using System;
using UnityEngine;

// Token: 0x02000308 RID: 776
[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class ImageEffectBase : MonoBehaviour
{
	// Token: 0x0600148F RID: 5263 RVA: 0x000128ED File Offset: 0x00010AED
	protected virtual void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (!this.shader || !this.shader.isSupported)
		{
			base.enabled = false;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06001490 RID: 5264 RVA: 0x00012928 File Offset: 0x00010B28
	protected Material material
	{
		get
		{
			if (this.m_Material == null)
			{
				this.m_Material = new Material(this.shader);
				this.m_Material.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m_Material;
		}
	}

	// Token: 0x06001491 RID: 5265 RVA: 0x0001295F File Offset: 0x00010B5F
	protected virtual void OnDisable()
	{
		if (this.m_Material)
		{
			global::UnityEngine.Object.DestroyImmediate(this.m_Material);
		}
	}

	// Token: 0x04000F35 RID: 3893
	public Shader shader;

	// Token: 0x04000F36 RID: 3894
	private Material m_Material;
}
