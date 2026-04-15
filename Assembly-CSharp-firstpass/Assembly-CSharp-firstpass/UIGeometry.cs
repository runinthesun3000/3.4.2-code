using System;
using UnityEngine;

// Token: 0x0200028D RID: 653
public class UIGeometry
{
	// Token: 0x1700022B RID: 555
	// (get) Token: 0x060010AD RID: 4269 RVA: 0x0000FB02 File Offset: 0x0000DD02
	public bool hasVertices
	{
		get
		{
			return this.verts.size > 0;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x060010AE RID: 4270 RVA: 0x0000FB12 File Offset: 0x0000DD12
	public bool hasTransformed
	{
		get
		{
			return this.mRtpVerts != null && this.mRtpVerts.size > 0 && this.mRtpVerts.size == this.verts.size;
		}
	}

	// Token: 0x060010AF RID: 4271 RVA: 0x0000FB4B File Offset: 0x0000DD4B
	public void Clear()
	{
		this.verts.Clear();
		this.uvs.Clear();
		this.cols.Clear();
		this.mRtpVerts.Clear();
	}

	// Token: 0x060010B0 RID: 4272 RVA: 0x0004D23C File Offset: 0x0004B43C
	public void ApplyOffset(Vector3 pivotOffset)
	{
		for (int i = 0; i < this.verts.size; i++)
		{
			this.verts.buffer[i] += pivotOffset;
		}
	}

	// Token: 0x060010B1 RID: 4273 RVA: 0x0004D288 File Offset: 0x0004B488
	public void ApplyTransform(Matrix4x4 widgetToPanel, bool normals)
	{
		if (this.verts.size > 0)
		{
			this.mRtpVerts.Clear();
			int i = 0;
			int size = this.verts.size;
			while (i < size)
			{
				this.mRtpVerts.Add(widgetToPanel.MultiplyPoint3x4(this.verts[i]));
				i++;
			}
			this.mRtpNormal = widgetToPanel.MultiplyVector(Vector3.back).normalized;
			Vector3 normalized = widgetToPanel.MultiplyVector(Vector3.right).normalized;
			this.mRtpTan = new Vector4(normalized.x, normalized.y, normalized.z, -1f);
		}
		else
		{
			this.mRtpVerts.Clear();
		}
	}

	// Token: 0x060010B2 RID: 4274 RVA: 0x0004D354 File Offset: 0x0004B554
	public void WriteToBuffers(BetterList<Vector3> v, BetterList<Vector2> u, BetterList<Color32> c, BetterList<Vector3> n, BetterList<Vector4> t)
	{
		if (this.mRtpVerts != null && this.mRtpVerts.size > 0)
		{
			if (n == null)
			{
				for (int i = 0; i < this.mRtpVerts.size; i++)
				{
					v.Add(this.mRtpVerts.buffer[i]);
					u.Add(this.uvs.buffer[i]);
					c.Add(this.cols.buffer[i]);
				}
			}
			else
			{
				for (int j = 0; j < this.mRtpVerts.size; j++)
				{
					v.Add(this.mRtpVerts.buffer[j]);
					u.Add(this.uvs.buffer[j]);
					c.Add(this.cols.buffer[j]);
					n.Add(this.mRtpNormal);
					t.Add(this.mRtpTan);
				}
			}
		}
	}

	// Token: 0x04000BA1 RID: 2977
	public BetterList<Vector3> verts = new BetterList<Vector3>();

	// Token: 0x04000BA2 RID: 2978
	public BetterList<Vector2> uvs = new BetterList<Vector2>();

	// Token: 0x04000BA3 RID: 2979
	public BetterList<Color32> cols = new BetterList<Color32>();

	// Token: 0x04000BA4 RID: 2980
	private BetterList<Vector3> mRtpVerts = new BetterList<Vector3>();

	// Token: 0x04000BA5 RID: 2981
	private Vector3 mRtpNormal;

	// Token: 0x04000BA6 RID: 2982
	private Vector4 mRtpTan;
}
