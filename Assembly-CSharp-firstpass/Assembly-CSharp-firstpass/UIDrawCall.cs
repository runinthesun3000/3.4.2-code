using System;
using UnityEngine;

// Token: 0x02000283 RID: 643
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Draw Call")]
public class UIDrawCall : MonoBehaviour
{
	// Token: 0x17000224 RID: 548
	// (get) Token: 0x06001072 RID: 4210 RVA: 0x0000F8AE File Offset: 0x0000DAAE
	// (set) Token: 0x06001073 RID: 4211 RVA: 0x0000F8B6 File Offset: 0x0000DAB6
	public bool depthPass
	{
		get
		{
			return this.mDepthPass;
		}
		set
		{
			if (this.mDepthPass != value)
			{
				this.mDepthPass = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x17000225 RID: 549
	// (get) Token: 0x06001074 RID: 4212 RVA: 0x0000F8D2 File Offset: 0x0000DAD2
	public Transform cachedTransform
	{
		get
		{
			if (this.mTrans == null)
			{
				this.mTrans = base.transform;
			}
			return this.mTrans;
		}
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06001075 RID: 4213 RVA: 0x0000F8F7 File Offset: 0x0000DAF7
	// (set) Token: 0x06001076 RID: 4214 RVA: 0x0000F8FF File Offset: 0x0000DAFF
	public Material material
	{
		get
		{
			return this.mSharedMat;
		}
		set
		{
			this.mSharedMat = value;
		}
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06001077 RID: 4215 RVA: 0x0004C8C8 File Offset: 0x0004AAC8
	public int triangles
	{
		get
		{
			Mesh mesh = ((!this.mEven) ? this.mMesh1 : this.mMesh0);
			return (!(mesh != null)) ? 0 : (mesh.vertexCount >> 1);
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06001078 RID: 4216 RVA: 0x0000F908 File Offset: 0x0000DB08
	// (set) Token: 0x06001079 RID: 4217 RVA: 0x0000F910 File Offset: 0x0000DB10
	public UIDrawCall.Clipping clipping
	{
		get
		{
			return this.mClipping;
		}
		set
		{
			if (this.mClipping != value)
			{
				this.mClipping = value;
				this.mReset = true;
			}
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x0600107A RID: 4218 RVA: 0x0000F92C File Offset: 0x0000DB2C
	// (set) Token: 0x0600107B RID: 4219 RVA: 0x0000F934 File Offset: 0x0000DB34
	public Vector4 clipRange
	{
		get
		{
			return this.mClipRange;
		}
		set
		{
			this.mClipRange = value;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x0600107C RID: 4220 RVA: 0x0000F93D File Offset: 0x0000DB3D
	// (set) Token: 0x0600107D RID: 4221 RVA: 0x0000F945 File Offset: 0x0000DB45
	public Vector2 clipSoftness
	{
		get
		{
			return this.mClipSoft;
		}
		set
		{
			this.mClipSoft = value;
		}
	}

	// Token: 0x0600107E RID: 4222 RVA: 0x0004C90C File Offset: 0x0004AB0C
	private Mesh GetMesh(ref bool rebuildIndices, int vertexCount)
	{
		this.mEven = !this.mEven;
		if (this.mEven)
		{
			if (this.mMesh0 == null)
			{
				this.mMesh0 = new Mesh();
				this.mMesh0.hideFlags = HideFlags.DontSave;
				this.mMesh0.name = "Mesh0 for " + this.mSharedMat.name;
				rebuildIndices = true;
			}
			else if (rebuildIndices || this.mMesh0.vertexCount != vertexCount)
			{
				rebuildIndices = true;
				this.mMesh0.Clear();
			}
			return this.mMesh0;
		}
		if (this.mMesh1 == null)
		{
			this.mMesh1 = new Mesh();
			this.mMesh1.hideFlags = HideFlags.DontSave;
			this.mMesh1.name = "Mesh1 for " + this.mSharedMat.name;
			rebuildIndices = true;
		}
		else if (rebuildIndices || this.mMesh1.vertexCount != vertexCount)
		{
			rebuildIndices = true;
			this.mMesh1.Clear();
		}
		return this.mMesh1;
	}

	// Token: 0x0600107F RID: 4223 RVA: 0x0004CA2C File Offset: 0x0004AC2C
	private void UpdateMaterials()
	{
		bool flag = this.mClipping != UIDrawCall.Clipping.None;
		if (flag)
		{
			Shader shader = null;
			if (this.mClipping != UIDrawCall.Clipping.None)
			{
				string text = this.mSharedMat.shader.name;
				text = text.Replace(" (AlphaClip)", string.Empty);
				text = text.Replace(" (SoftClip)", string.Empty);
				if (this.mClipping == UIDrawCall.Clipping.HardClip || this.mClipping == UIDrawCall.Clipping.AlphaClip)
				{
					shader = Shader.Find(text + " (AlphaClip)");
				}
				else if (this.mClipping == UIDrawCall.Clipping.SoftClip)
				{
					shader = Shader.Find(text + " (SoftClip)");
				}
				if (shader == null)
				{
					this.mClipping = UIDrawCall.Clipping.None;
				}
			}
			if (shader != null)
			{
				if (this.mClippedMat == null)
				{
					this.mClippedMat = new Material(this.mSharedMat);
					this.mClippedMat.hideFlags = HideFlags.DontSave;
				}
				this.mClippedMat.shader = shader;
				this.mClippedMat.mainTexture = this.mSharedMat.mainTexture;
			}
			else if (this.mClippedMat != null)
			{
				NGUITools.Destroy(this.mClippedMat);
				this.mClippedMat = null;
			}
		}
		else if (this.mClippedMat != null)
		{
			NGUITools.Destroy(this.mClippedMat);
			this.mClippedMat = null;
		}
		if (this.mDepthPass)
		{
			if (this.mDepthMat == null)
			{
				Shader shader2 = Shader.Find("Unlit/Depth Cutout");
				this.mDepthMat = new Material(shader2);
				this.mDepthMat.hideFlags = HideFlags.DontSave;
			}
			this.mDepthMat.mainTexture = this.mSharedMat.mainTexture;
		}
		else if (this.mDepthMat != null)
		{
			NGUITools.Destroy(this.mDepthMat);
			this.mDepthMat = null;
		}
		Material material = ((!(this.mClippedMat != null)) ? this.mSharedMat : this.mClippedMat);
		if (this.mDepthMat != null)
		{
			if (this.mRen.sharedMaterials != null && this.mRen.sharedMaterials.Length == 2 && this.mRen.sharedMaterials[1] == material)
			{
				return;
			}
			this.mRen.sharedMaterials = new Material[] { this.mDepthMat, material };
		}
		else if (this.mRen.sharedMaterial != material)
		{
			this.mRen.sharedMaterials = new Material[] { material };
		}
	}

	// Token: 0x06001080 RID: 4224 RVA: 0x0004CCE0 File Offset: 0x0004AEE0
	public void Set(BetterList<Vector3> verts, BetterList<Vector3> norms, BetterList<Vector4> tans, BetterList<Vector2> uvs, BetterList<Color32> cols)
	{
		int size = verts.size;
		if (size > 0 && size == uvs.size && size == cols.size && size % 4 == 0)
		{
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.GetComponent<MeshFilter>();
			}
			if (this.mFilter == null)
			{
				this.mFilter = base.gameObject.AddComponent<MeshFilter>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.GetComponent<MeshRenderer>();
			}
			if (this.mRen == null)
			{
				this.mRen = base.gameObject.AddComponent<MeshRenderer>();
				this.UpdateMaterials();
			}
			else if (this.mClippedMat != null && this.mClippedMat.mainTexture != this.mSharedMat.mainTexture)
			{
				this.UpdateMaterials();
			}
			if (verts.size < 65000)
			{
				int num = (size >> 1) * 3;
				bool flag = this.mIndices == null || this.mIndices.Length != num;
				if (this.mVerts == null || size != this.mVerts.Length)
				{
					this.mVerts = new Vector3[size];
					this.mColors = new Color32[size];
					this.mUVs = new Vector2[size];
				}
				if (norms != null && (this.mNormals == null || norms.size != this.mNormals.Length))
				{
					this.mNormals = new Vector3[norms.size];
				}
				if (tans != null && (this.mTans == null || tans.size != this.mTans.Length))
				{
					this.mTans = new Vector4[tans.size];
				}
				if (flag)
				{
					this.mIndices = new int[num];
					int num2 = 0;
					for (int i = 0; i < size; i += 4)
					{
						this.mIndices[num2++] = i;
						this.mIndices[num2++] = i + 1;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 2;
						this.mIndices[num2++] = i + 3;
						this.mIndices[num2++] = i;
					}
				}
				Mesh mesh = this.GetMesh(ref flag, verts.size);
				Array.Copy(verts.buffer, 0, this.mVerts, 0, this.mVerts.Length);
				Array.Copy(uvs.buffer, 0, this.mUVs, 0, this.mUVs.Length);
				Array.Copy(cols.buffer, 0, this.mColors, 0, this.mColors.Length);
				mesh.vertices = this.mVerts;
				mesh.colors32 = this.mColors;
				mesh.uv = this.mUVs;
				if (norms != null)
				{
					Array.Copy(norms.buffer, 0, this.mNormals, 0, this.mNormals.Length);
					mesh.normals = this.mNormals;
				}
				if (tans != null)
				{
					Array.Copy(tans.buffer, 0, this.mTans, 0, this.mTans.Length);
					mesh.tangents = this.mTans;
				}
				if (flag)
				{
					mesh.triangles = this.mIndices;
				}
				mesh.RecalculateBounds();
				this.mFilter.mesh = mesh;
			}
			else
			{
				if (this.mFilter.mesh != null)
				{
					this.mFilter.mesh.Clear();
				}
				Debug.LogError("Too many vertices on one panel: " + verts.size);
			}
		}
		else
		{
			if (this.mFilter.mesh != null)
			{
				this.mFilter.mesh.Clear();
			}
			Debug.LogError("UIWidgets must fill the buffer with 4 vertices per quad. Found " + size);
		}
	}

	// Token: 0x06001081 RID: 4225 RVA: 0x0004D0DC File Offset: 0x0004B2DC
	private void OnWillRenderObject()
	{
		if (this.mReset)
		{
			this.mReset = false;
			this.UpdateMaterials();
		}
		if (this.mClippedMat != null)
		{
			this.mClippedMat.mainTextureOffset = new Vector2(-this.mClipRange.x / this.mClipRange.z, -this.mClipRange.y / this.mClipRange.w);
			this.mClippedMat.mainTextureScale = new Vector2(1f / this.mClipRange.z, 1f / this.mClipRange.w);
			Vector2 vector = new Vector2(1000f, 1000f);
			if (this.mClipSoft.x > 0f)
			{
				vector.x = this.mClipRange.z / this.mClipSoft.x;
			}
			if (this.mClipSoft.y > 0f)
			{
				vector.y = this.mClipRange.w / this.mClipSoft.y;
			}
			this.mClippedMat.SetVector("_ClipSharpness", vector);
		}
	}

	// Token: 0x06001082 RID: 4226 RVA: 0x0000F94E File Offset: 0x0000DB4E
	private void OnDestroy()
	{
		NGUITools.DestroyImmediate(this.mMesh0);
		NGUITools.DestroyImmediate(this.mMesh1);
		NGUITools.DestroyImmediate(this.mClippedMat);
		NGUITools.DestroyImmediate(this.mDepthMat);
	}

	// Token: 0x04000B7C RID: 2940
	private Transform mTrans;

	// Token: 0x04000B7D RID: 2941
	private Material mSharedMat;

	// Token: 0x04000B7E RID: 2942
	private Mesh mMesh0;

	// Token: 0x04000B7F RID: 2943
	private Mesh mMesh1;

	// Token: 0x04000B80 RID: 2944
	private MeshFilter mFilter;

	// Token: 0x04000B81 RID: 2945
	private MeshRenderer mRen;

	// Token: 0x04000B82 RID: 2946
	private UIDrawCall.Clipping mClipping;

	// Token: 0x04000B83 RID: 2947
	private Vector4 mClipRange;

	// Token: 0x04000B84 RID: 2948
	private Vector2 mClipSoft;

	// Token: 0x04000B85 RID: 2949
	private Material mClippedMat;

	// Token: 0x04000B86 RID: 2950
	private Material mDepthMat;

	// Token: 0x04000B87 RID: 2951
	private int[] mIndices;

	// Token: 0x04000B88 RID: 2952
	private Vector3[] mVerts;

	// Token: 0x04000B89 RID: 2953
	private Vector2[] mUVs;

	// Token: 0x04000B8A RID: 2954
	private Color32[] mColors;

	// Token: 0x04000B8B RID: 2955
	private Vector3[] mNormals;

	// Token: 0x04000B8C RID: 2956
	private Vector4[] mTans;

	// Token: 0x04000B8D RID: 2957
	private bool mDepthPass;

	// Token: 0x04000B8E RID: 2958
	private bool mReset = true;

	// Token: 0x04000B8F RID: 2959
	private bool mEven = true;

	// Token: 0x02000284 RID: 644
	public enum Clipping
	{
		// Token: 0x04000B91 RID: 2961
		None,
		// Token: 0x04000B92 RID: 2962
		HardClip,
		// Token: 0x04000B93 RID: 2963
		AlphaClip,
		// Token: 0x04000B94 RID: 2964
		SoftClip
	}
}
