using System;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class DebugGraph : MonoBehaviour
{
	// Token: 0x060003D3 RID: 979 RVA: 0x00002A75 File Offset: 0x00000C75
	public void AddPoint(float newPoint)
	{
	}

	// Token: 0x040003BC RID: 956
	public bool _visible = true;

	// Token: 0x040003BD RID: 957
	public int _min;

	// Token: 0x040003BE RID: 958
	public int _max = 5;

	// Token: 0x040003BF RID: 959
	public Vector2 _location = new Vector2(0f, 0f);

	// Token: 0x040003C0 RID: 960
	public Vector2 _bgSize = new Vector2(100f, 100f);

	// Token: 0x040003C1 RID: 961
	public Color _graphColor = Color.red;

	// Token: 0x040003C2 RID: 962
	public Color _bgColor = Color.white;

	// Token: 0x040003C3 RID: 963
	public string _label = "Graph";

	// Token: 0x040003C4 RID: 964
	public int _widthScale = 1;

	// Token: 0x040003C5 RID: 965
	public float _latestValue;
}
