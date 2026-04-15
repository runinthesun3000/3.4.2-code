using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021A RID: 538
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class BlockCull : MonoBehaviour
{
	// Token: 0x06000D58 RID: 3416 RVA: 0x00002A75 File Offset: 0x00000C75
	private void Start()
	{
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x00057F20 File Offset: 0x00056120
	private void OnPreRender()
	{
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(base.camera);
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			bool flag = GeometryUtility.TestPlanesAABB(array, blockInfo.bounds);
			if (blockInfo.enabled != flag)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = flag;
					}
				}
				blockInfo.enabled = flag;
			}
		}
	}

	// Token: 0x06000D5A RID: 3418 RVA: 0x00057FF8 File Offset: 0x000561F8
	public void EnableAllForAFrame()
	{
		foreach (BlockCull.BlockInfo blockInfo in this.gameBlockInfo)
		{
			if (!blockInfo.enabled)
			{
				foreach (MeshRenderer meshRenderer in blockInfo.meshRenderers)
				{
					if (meshRenderer)
					{
						meshRenderer.enabled = true;
					}
				}
				blockInfo.enabled = true;
			}
		}
	}

	// Token: 0x06000D5B RID: 3419 RVA: 0x000580B4 File Offset: 0x000562B4
	public void AddBlock(GameObject block)
	{
		Transform transform = block.transform.Find("z_merged");
		if (!transform || !transform.gameObject)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		BlockCull.BlockInfo blockInfo = new BlockCull.BlockInfo();
		blockInfo.enabled = true;
		blockInfo.bounds = default(Bounds);
		blockInfo.meshRenderers = new List<MeshRenderer>();
		MeshRenderer[] componentsInChildren = gameObject.GetComponentsInChildren<MeshRenderer>();
		bool flag = false;
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!this.ObjectIsOnHiddenLayer(meshRenderer.transform))
			{
				if (!flag)
				{
					blockInfo.bounds = meshRenderer.bounds;
					flag = true;
				}
				else
				{
					blockInfo.bounds.Encapsulate(meshRenderer.bounds);
				}
				blockInfo.meshRenderers.Add(meshRenderer);
			}
		}
		this.gameBlockInfo.Add(blockInfo);
		foreach (Transform transform2 in block.GetComponentsInChildren<Transform>())
		{
			if (this.ObjectIsOnHiddenLayer(transform2))
			{
				transform2.gameObject.SetActive(false);
			}
		}
		if (RenderQualitySettings.IsSlowDevice())
		{
			foreach (ParticleSystem particleSystem in block.GetComponentsInChildren<ParticleSystem>())
			{
				particleSystem.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x0000AC44 File Offset: 0x00008E44
	public void TrackUnloaded()
	{
		this.gameBlockInfo.Clear();
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x0000AC51 File Offset: 0x00008E51
	private bool ObjectIsOnHiddenLayer(Transform t)
	{
		return t.gameObject && ((1 << t.gameObject.layer) & RenderQualitySettings.m_platformHiddenLayerMask) != 0;
	}

	// Token: 0x04000D49 RID: 3401
	private List<BlockCull.BlockInfo> gameBlockInfo = new List<BlockCull.BlockInfo>();

	// Token: 0x0200021B RID: 539
	private class BlockInfo
	{
		// Token: 0x04000D4A RID: 3402
		public bool enabled;

		// Token: 0x04000D4B RID: 3403
		public Bounds bounds;

		// Token: 0x04000D4C RID: 3404
		public List<MeshRenderer> meshRenderers;
	}
}
