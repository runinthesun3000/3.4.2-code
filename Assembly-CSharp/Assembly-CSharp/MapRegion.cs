using System;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class MapRegion : MonoBehaviour
{
	// Token: 0x060009A5 RID: 2469 RVA: 0x00048320 File Offset: 0x00046520
	private void Awake()
	{
		Material[] materials = base.renderer.materials;
		for (int i = 0; i < materials.Length; i++)
		{
			Material material = materials[i];
			if (material.name.Contains(this.MaterialName))
			{
				this._material = material;
			}
			this.materialIndex = i;
		}
		if (this._material == null)
		{
			Debug.LogError("Could not find material " + this.MaterialName);
		}
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x00008D7F File Offset: 0x00006F7F
	private void Start()
	{
		this.SetColor(MapManager.Instance.Neutral);
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0004839C File Offset: 0x0004659C
	public Color GetColor()
	{
		Color colorFromClass = MapManager.Instance.GetColorFromClass(this.Class);
		colorFromClass.a = ((!MapManager.Instance.IsUnlocked(this.Class)) ? MapManager.Instance.LockedAlpha : MapManager.Instance.UnlockedAlpha);
		return colorFromClass;
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x00008D91 File Offset: 0x00006F91
	private void SetColor(Color color)
	{
		this._color = color;
		if (this._material != null)
		{
			this._material.SetColor("_TintColor", color);
		}
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x000483F0 File Offset: 0x000465F0
	public void LerpColor(bool zoomingOut, float time)
	{
		if (this._material != null)
		{
			Color color = Color.black;
			if (zoomingOut)
			{
				color = Color.Lerp(this._color, this.GetColor(), time);
			}
			else
			{
				color = Color.Lerp(this._color, MapManager.Instance.Neutral, time);
			}
			this.SetColor(color);
		}
	}

	// Token: 0x04000A65 RID: 2661
	public string MaterialName = string.Empty;

	// Token: 0x04000A66 RID: 2662
	private Material _material;

	// Token: 0x04000A67 RID: 2663
	private Color _color;

	// Token: 0x04000A68 RID: 2664
	public MapManager.Class Class;

	// Token: 0x04000A69 RID: 2665
	private int materialIndex;
}
