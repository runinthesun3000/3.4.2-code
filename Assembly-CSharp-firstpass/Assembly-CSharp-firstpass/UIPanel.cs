using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

// Token: 0x020002C0 RID: 704
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Panel")]
public class UIPanel : MonoBehaviour
{
	// Token: 0x17000286 RID: 646
	// (get) Token: 0x06001216 RID: 4630 RVA: 0x00010DAE File Offset: 0x0000EFAE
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

	// Token: 0x17000287 RID: 647
	// (get) Token: 0x06001217 RID: 4631 RVA: 0x00010DD3 File Offset: 0x0000EFD3
	public bool changedLastFrame
	{
		get
		{
			return this.mChangedLastFrame;
		}
	}

	// Token: 0x17000288 RID: 648
	// (get) Token: 0x06001218 RID: 4632 RVA: 0x00010DDB File Offset: 0x0000EFDB
	// (set) Token: 0x06001219 RID: 4633 RVA: 0x00055C08 File Offset: 0x00053E08
	public float alpha
	{
		get
		{
			return this.mAlpha;
		}
		set
		{
			float num = Mathf.Clamp01(value);
			if (this.mAlpha != num)
			{
				this.mAlpha = num;
				this.mCheckVisibility = true;
				for (int i = 0; i < this.mDrawCalls.size; i++)
				{
					UIDrawCall uidrawCall = this.mDrawCalls[i];
					this.MarkMaterialAsChanged(uidrawCall.material, false);
				}
				for (int j = 0; j < this.mWidgets.size; j++)
				{
					this.mWidgets[j].MarkAsChangedLite();
				}
			}
		}
	}

	// Token: 0x17000289 RID: 649
	// (get) Token: 0x0600121A RID: 4634 RVA: 0x00010DE3 File Offset: 0x0000EFE3
	// (set) Token: 0x0600121B RID: 4635 RVA: 0x00055C9C File Offset: 0x00053E9C
	public UIPanel.DebugInfo debugInfo
	{
		get
		{
			return this.mDebugInfo;
		}
		set
		{
			if (this.mDebugInfo != value)
			{
				this.mDebugInfo = value;
				BetterList<UIDrawCall> drawCalls = this.drawCalls;
				HideFlags hideFlags = ((this.mDebugInfo != UIPanel.DebugInfo.Geometry) ? HideFlags.HideAndDontSave : (HideFlags.DontSave | HideFlags.NotEditable));
				int i = 0;
				int size = drawCalls.size;
				while (i < size)
				{
					UIDrawCall uidrawCall = drawCalls[i];
					GameObject gameObject = uidrawCall.gameObject;
					NGUITools.SetActiveSelf(gameObject, false);
					gameObject.hideFlags = hideFlags;
					NGUITools.SetActiveSelf(gameObject, true);
					i++;
				}
			}
		}
	}

	// Token: 0x1700028A RID: 650
	// (get) Token: 0x0600121C RID: 4636 RVA: 0x00010DEB File Offset: 0x0000EFEB
	// (set) Token: 0x0600121D RID: 4637 RVA: 0x00010DF3 File Offset: 0x0000EFF3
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
				this.mCheckVisibility = true;
				this.mClipping = value;
				this.mMatrixTime = 0f;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x1700028B RID: 651
	// (get) Token: 0x0600121E RID: 4638 RVA: 0x00010E20 File Offset: 0x0000F020
	// (set) Token: 0x0600121F RID: 4639 RVA: 0x00055D1C File Offset: 0x00053F1C
	public Vector4 clipRange
	{
		get
		{
			return this.mClipRange;
		}
		set
		{
			if (this.mClipRange != value)
			{
				this.mCullTime = ((this.mCullTime != 0f) ? (Time.realtimeSinceStartup + 0.15f) : 0.001f);
				this.mCheckVisibility = true;
				this.mClipRange = value;
				this.mMatrixTime = 0f;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x1700028C RID: 652
	// (get) Token: 0x06001220 RID: 4640 RVA: 0x00010E28 File Offset: 0x0000F028
	// (set) Token: 0x06001221 RID: 4641 RVA: 0x00010E30 File Offset: 0x0000F030
	public Vector2 clipSoftness
	{
		get
		{
			return this.mClipSoftness;
		}
		set
		{
			if (this.mClipSoftness != value)
			{
				this.mClipSoftness = value;
				this.UpdateDrawcalls();
			}
		}
	}

	// Token: 0x1700028D RID: 653
	// (get) Token: 0x06001222 RID: 4642 RVA: 0x00010E50 File Offset: 0x0000F050
	public BetterList<UIWidget> widgets
	{
		get
		{
			return this.mWidgets;
		}
	}

	// Token: 0x1700028E RID: 654
	// (get) Token: 0x06001223 RID: 4643 RVA: 0x00055D84 File Offset: 0x00053F84
	public BetterList<UIDrawCall> drawCalls
	{
		get
		{
			int i = this.mDrawCalls.size;
			while (i > 0)
			{
				UIDrawCall uidrawCall = this.mDrawCalls[--i];
				if (uidrawCall == null)
				{
					this.mDrawCalls.RemoveAt(i);
				}
			}
			return this.mDrawCalls;
		}
	}

	// Token: 0x06001224 RID: 4644 RVA: 0x00055DD8 File Offset: 0x00053FD8
	private UINode GetNode(Transform t)
	{
		UINode uinode = null;
		if (t != null && this.mChildren.Contains(t))
		{
			uinode = (UINode)this.mChildren[t];
		}
		return uinode;
	}

	// Token: 0x06001225 RID: 4645 RVA: 0x00055E18 File Offset: 0x00054018
	private bool IsVisible(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		this.UpdateTransformMatrix();
		a = this.mWorldToLocal.MultiplyPoint3x4(a);
		b = this.mWorldToLocal.MultiplyPoint3x4(b);
		c = this.mWorldToLocal.MultiplyPoint3x4(c);
		d = this.mWorldToLocal.MultiplyPoint3x4(d);
		UIPanel.mTemp[0] = a.x;
		UIPanel.mTemp[1] = b.x;
		UIPanel.mTemp[2] = c.x;
		UIPanel.mTemp[3] = d.x;
		float num = Mathf.Min(UIPanel.mTemp);
		float num2 = Mathf.Max(UIPanel.mTemp);
		UIPanel.mTemp[0] = a.y;
		UIPanel.mTemp[1] = b.y;
		UIPanel.mTemp[2] = c.y;
		UIPanel.mTemp[3] = d.y;
		float num3 = Mathf.Min(UIPanel.mTemp);
		float num4 = Mathf.Max(UIPanel.mTemp);
		return num2 >= this.mMin.x && num4 >= this.mMin.y && num <= this.mMax.x && num3 <= this.mMax.y;
	}

	// Token: 0x06001226 RID: 4646 RVA: 0x00055F50 File Offset: 0x00054150
	public bool IsVisible(Vector3 worldPos)
	{
		if (this.mAlpha < 0.001f)
		{
			return false;
		}
		if (this.mClipping == UIDrawCall.Clipping.None)
		{
			return true;
		}
		this.UpdateTransformMatrix();
		Vector3 vector = this.mWorldToLocal.MultiplyPoint3x4(worldPos);
		return vector.x >= this.mMin.x && vector.y >= this.mMin.y && vector.x <= this.mMax.x && vector.y <= this.mMax.y;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x00055FF4 File Offset: 0x000541F4
	public bool IsVisible(UIWidget w)
	{
		if (this.mAlpha < 0.001f)
		{
			return false;
		}
		if (!w.enabled || !NGUITools.GetActive(w.gameObject) || w.color.a < 0.001f)
		{
			return false;
		}
		if (this.mClipping == UIDrawCall.Clipping.None)
		{
			return true;
		}
		Vector2 relativeSize = w.relativeSize;
		Vector2 vector = Vector2.Scale(w.pivotOffset, relativeSize);
		Vector2 vector2 = vector;
		vector.x += relativeSize.x;
		vector.y -= relativeSize.y;
		Transform cachedTransform = w.cachedTransform;
		Vector3 vector3 = cachedTransform.TransformPoint(vector);
		Vector3 vector4 = cachedTransform.TransformPoint(new Vector2(vector.x, vector2.y));
		Vector3 vector5 = cachedTransform.TransformPoint(new Vector2(vector2.x, vector.y));
		Vector3 vector6 = cachedTransform.TransformPoint(vector2);
		return this.IsVisible(vector3, vector4, vector5, vector6);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x00010E58 File Offset: 0x0000F058
	public void MarkMaterialAsChanged(Material mat, bool sort)
	{
		if (mat != null)
		{
			if (sort)
			{
				this.mDepthChanged = true;
			}
			if (!this.mChanged.Contains(mat))
			{
				this.mChanged.Add(mat);
				this.mChangedLastFrame = true;
			}
		}
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00010E97 File Offset: 0x0000F097
	public bool WatchesTransform(Transform t)
	{
		return t == this.cachedTransform || this.mChildren.Contains(t);
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00056108 File Offset: 0x00054308
	private UINode AddTransform(Transform t)
	{
		UINode uinode = null;
		while (t != null && t != this.cachedTransform)
		{
			if (this.mChildren.Contains(t))
			{
				if (uinode == null)
				{
					uinode = (UINode)this.mChildren[t];
				}
				break;
			}
			UINode uinode2 = new UINode(t);
			if (uinode == null)
			{
				uinode = uinode2;
			}
			this.mChildren.Add(t, uinode2);
			t = t.parent;
		}
		return uinode;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00056190 File Offset: 0x00054390
	private void RemoveTransform(Transform t)
	{
		if (t != null)
		{
			while (this.mChildren.Contains(t))
			{
				this.mChildren.Remove(t);
				t = t.parent;
				if (t == null || t == this.mTrans || t.childCount > 1)
				{
					break;
				}
			}
		}
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x00056204 File Offset: 0x00054404
	public void AddWidget(UIWidget w)
	{
		if (w != null)
		{
			UINode uinode = this.AddTransform(w.cachedTransform);
			if (uinode != null)
			{
				uinode.widget = w;
				if (!this.mWidgets.Contains(w))
				{
					this.mWidgets.Add(w);
					if (!this.mChanged.Contains(w.material))
					{
						this.mChanged.Add(w.material);
						this.mChangedLastFrame = true;
					}
					this.mDepthChanged = true;
					this.mWidgetsAdded = true;
				}
			}
			else
			{
				Debug.LogError("Unable to find an appropriate UIRoot for " + NGUITools.GetHierarchy(w.gameObject) + "\nPlease make sure that there is at least one game object above this widget!", w.gameObject);
			}
		}
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x000562BC File Offset: 0x000544BC
	public void RemoveWidget(UIWidget w)
	{
		if (w != null)
		{
			UINode node = this.GetNode(w.cachedTransform);
			if (node != null)
			{
				if (node.visibleFlag == 1 && !this.mChanged.Contains(w.material))
				{
					this.mChanged.Add(w.material);
					this.mChangedLastFrame = true;
				}
				this.RemoveTransform(w.cachedTransform);
			}
			this.mWidgets.Remove(w);
		}
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x0005633C File Offset: 0x0005453C
	private UIDrawCall GetDrawCall(Material mat, bool createIfMissing)
	{
		int i = 0;
		int size = this.drawCalls.size;
		while (i < size)
		{
			UIDrawCall uidrawCall = this.drawCalls.buffer[i];
			if (uidrawCall.material == mat)
			{
				return uidrawCall;
			}
			i++;
		}
		UIDrawCall uidrawCall2 = null;
		if (createIfMissing)
		{
			GameObject gameObject = new GameObject("_UIDrawCall [" + mat.name + "]");
			global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
			gameObject.layer = base.gameObject.layer;
			uidrawCall2 = gameObject.AddComponent<UIDrawCall>();
			uidrawCall2.material = mat;
			this.mDrawCalls.Add(uidrawCall2);
		}
		return uidrawCall2;
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x000563E4 File Offset: 0x000545E4
	private void Start()
	{
		this.mLayer = base.gameObject.layer;
		UICamera uicamera = UICamera.FindCameraForLayer(this.mLayer);
		this.mCam = ((!(uicamera != null)) ? NGUITools.FindCameraForLayer(this.mLayer) : uicamera.cachedCamera);
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x00056438 File Offset: 0x00054638
	private void OnEnable()
	{
		int i = 0;
		int size = this.mWidgets.size;
		while (i < size)
		{
			this.AddWidget(this.mWidgets.buffer[i]);
			i++;
		}
		this.mRebuildAll = true;
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x00056480 File Offset: 0x00054680
	private void OnDisable()
	{
		int i = this.mDrawCalls.size;
		while (i > 0)
		{
			UIDrawCall uidrawCall = this.mDrawCalls.buffer[--i];
			if (uidrawCall != null)
			{
				NGUITools.DestroyImmediate(uidrawCall.gameObject);
			}
		}
		this.mDrawCalls.Clear();
		this.mChanged.Clear();
		this.mChildren.Clear();
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x000564F0 File Offset: 0x000546F0
	private int GetChangeFlag(UINode start)
	{
		int num = start.changeFlag;
		if (num == -1)
		{
			Transform transform = start.trans.parent;
			while (transform != null && this.mChildren.Contains(transform))
			{
				UINode uinode = (UINode)this.mChildren[transform];
				num = uinode.changeFlag;
				transform = transform.parent;
				if (num != -1)
				{
					IL_0089:
					int i = 0;
					int size = UIPanel.mHierarchy.size;
					while (i < size)
					{
						UINode uinode2 = UIPanel.mHierarchy.buffer[i];
						uinode2.changeFlag = num;
						i++;
					}
					UIPanel.mHierarchy.Clear();
					return num;
				}
				UIPanel.mHierarchy.Add(uinode);
			}
			num = 0;
			goto IL_0089;
		}
		return num;
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x000565C8 File Offset: 0x000547C8
	private void UpdateTransformMatrix()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup == 0f || this.mMatrixTime != realtimeSinceStartup)
		{
			this.mMatrixTime = realtimeSinceStartup;
			this.mWorldToLocal = this.cachedTransform.worldToLocalMatrix;
			if (this.mClipping != UIDrawCall.Clipping.None)
			{
				Vector2 vector = new Vector2(this.mClipRange.z, this.mClipRange.w);
				if (vector.x == 0f)
				{
					vector.x = ((!(this.mCam == null)) ? this.mCam.pixelWidth : ((float)Screen.width));
				}
				if (vector.y == 0f)
				{
					vector.y = ((!(this.mCam == null)) ? this.mCam.pixelHeight : ((float)Screen.height));
				}
				vector *= 0.5f;
				this.mMin.x = this.mClipRange.x - vector.x;
				this.mMin.y = this.mClipRange.y - vector.y;
				this.mMax.x = this.mClipRange.x + vector.x;
				this.mMax.y = this.mClipRange.y + vector.y;
			}
		}
	}

	// Token: 0x06001234 RID: 4660 RVA: 0x00056734 File Offset: 0x00054934
	private void UpdateTransforms()
	{
		this.mChangedLastFrame = false;
		bool flag = false;
		bool flag2 = Time.realtimeSinceStartup > this.mCullTime;
		if (!this.widgetsAreStatic || this.mWidgetsAdded || flag2 != this.mCulled)
		{
			int i = 0;
			int count = this.mChildren.Count;
			while (i < count)
			{
				UINode uinode = (UINode)this.mChildren[i];
				if (uinode.trans == null)
				{
					this.mRemoved.Add(uinode.trans);
				}
				else if (uinode.HasChanged())
				{
					uinode.changeFlag = 1;
					flag = true;
				}
				else
				{
					uinode.changeFlag = -1;
				}
				i++;
			}
			int j = 0;
			int count2 = this.mRemoved.Count;
			while (j < count2)
			{
				this.mChildren.Remove(this.mRemoved[j]);
				j++;
			}
			this.mRemoved.Clear();
		}
		if (!this.mCulled && flag2)
		{
			this.mCheckVisibility = true;
		}
		if (this.mCheckVisibility || flag || this.mRebuildAll)
		{
			int k = 0;
			int count3 = this.mChildren.Count;
			while (k < count3)
			{
				UINode uinode2 = (UINode)this.mChildren[k];
				if (uinode2.widget != null)
				{
					int num = 1;
					if (flag2 || flag)
					{
						if (uinode2.changeFlag == -1)
						{
							uinode2.changeFlag = this.GetChangeFlag(uinode2);
						}
						if (flag2)
						{
							num = ((!this.mCheckVisibility && uinode2.changeFlag != 1) ? uinode2.visibleFlag : ((!this.IsVisible(uinode2.widget)) ? 0 : 1));
						}
					}
					if (uinode2.visibleFlag != num)
					{
						uinode2.changeFlag = 1;
					}
					if (uinode2.changeFlag == 1 && (num == 1 || uinode2.visibleFlag != 0))
					{
						uinode2.visibleFlag = num;
						Material material = uinode2.widget.material;
						if (!this.mChanged.Contains(material))
						{
							this.mChanged.Add(material);
							this.mChangedLastFrame = true;
						}
					}
				}
				k++;
			}
		}
		this.mCulled = flag2;
		this.mCheckVisibility = false;
		this.mWidgetsAdded = false;
	}

	// Token: 0x06001235 RID: 4661 RVA: 0x000569B8 File Offset: 0x00054BB8
	private void UpdateWidgets()
	{
		int i = 0;
		int count = this.mChildren.Count;
		while (i < count)
		{
			UINode uinode = (UINode)this.mChildren[i];
			UIWidget widget = uinode.widget;
			if (uinode.visibleFlag == 1 && widget != null && widget.UpdateGeometry(ref this.mWorldToLocal, uinode.changeFlag == 1, this.generateNormals) && !this.mChanged.Contains(widget.material))
			{
				this.mChanged.Add(widget.material);
				this.mChangedLastFrame = true;
			}
			uinode.changeFlag = 0;
			i++;
		}
	}

	// Token: 0x06001236 RID: 4662 RVA: 0x00056A6C File Offset: 0x00054C6C
	public void UpdateDrawcalls()
	{
		Vector4 zero = Vector4.zero;
		if (this.mClipping != UIDrawCall.Clipping.None)
		{
			zero = new Vector4(this.mClipRange.x, this.mClipRange.y, this.mClipRange.z * 0.5f, this.mClipRange.w * 0.5f);
		}
		if (zero.z == 0f)
		{
			zero.z = (float)Screen.width * 0.5f;
		}
		if (zero.w == 0f)
		{
			zero.w = (float)Screen.height * 0.5f;
		}
		RuntimePlatform platform = Application.platform;
		if (platform == RuntimePlatform.WindowsPlayer || platform == RuntimePlatform.WindowsWebPlayer || platform == RuntimePlatform.WindowsEditor)
		{
			zero.x -= 0.5f;
			zero.y += 0.5f;
		}
		Transform cachedTransform = this.cachedTransform;
		int i = 0;
		int size = this.mDrawCalls.size;
		while (i < size)
		{
			UIDrawCall uidrawCall = this.mDrawCalls.buffer[i];
			uidrawCall.clipping = this.mClipping;
			uidrawCall.clipRange = zero;
			uidrawCall.clipSoftness = this.mClipSoftness;
			uidrawCall.depthPass = this.depthPass;
			Transform transform = uidrawCall.transform;
			transform.position = cachedTransform.position;
			transform.rotation = cachedTransform.rotation;
			transform.localScale = cachedTransform.lossyScale;
			i++;
		}
	}

	// Token: 0x06001237 RID: 4663 RVA: 0x00056BE8 File Offset: 0x00054DE8
	private void Fill(Material mat)
	{
		int i = this.mWidgets.size;
		while (i > 0)
		{
			if (this.mWidgets[--i] == null)
			{
				this.mWidgets.RemoveAt(i);
			}
		}
		int j = 0;
		int size = this.mWidgets.size;
		while (j < size)
		{
			UIWidget uiwidget = this.mWidgets.buffer[j];
			if (uiwidget.visibleFlag == 1 && uiwidget.material == mat)
			{
				UINode node = this.GetNode(uiwidget.cachedTransform);
				if (node != null)
				{
					if (this.generateNormals)
					{
						uiwidget.WriteToBuffers(this.mVerts, this.mUvs, this.mCols, this.mNorms, this.mTans);
					}
					else
					{
						uiwidget.WriteToBuffers(this.mVerts, this.mUvs, this.mCols, null, null);
					}
				}
				else
				{
					Debug.LogError("No transform found for " + NGUITools.GetHierarchy(uiwidget.gameObject), this);
				}
			}
			j++;
		}
		if (this.mVerts.size > 0)
		{
			UIDrawCall drawCall = this.GetDrawCall(mat, true);
			drawCall.depthPass = this.depthPass;
			drawCall.Set(this.mVerts, (!this.generateNormals) ? null : this.mNorms, (!this.generateNormals) ? null : this.mTans, this.mUvs, this.mCols);
		}
		else
		{
			UIDrawCall drawCall2 = this.GetDrawCall(mat, false);
			if (drawCall2 != null)
			{
				this.mDrawCalls.Remove(drawCall2);
				NGUITools.DestroyImmediate(drawCall2.gameObject);
			}
		}
		this.mVerts.Clear();
		this.mNorms.Clear();
		this.mTans.Clear();
		this.mUvs.Clear();
		this.mCols.Clear();
	}

	// Token: 0x06001238 RID: 4664 RVA: 0x00056DDC File Offset: 0x00054FDC
	private void LateUpdate()
	{
		this.UpdateTransformMatrix();
		this.UpdateTransforms();
		if (this.mLayer != base.gameObject.layer)
		{
			this.mLayer = base.gameObject.layer;
			UICamera uicamera = UICamera.FindCameraForLayer(this.mLayer);
			this.mCam = ((!(uicamera != null)) ? NGUITools.FindCameraForLayer(this.mLayer) : uicamera.cachedCamera);
			UIPanel.SetChildLayer(this.cachedTransform, this.mLayer);
			int i = 0;
			int size = this.drawCalls.size;
			while (i < size)
			{
				this.mDrawCalls.buffer[i].gameObject.layer = this.mLayer;
				i++;
			}
		}
		this.UpdateWidgets();
		if (this.mDepthChanged)
		{
			this.mDepthChanged = false;
			this.mWidgets.Sort(new Comparison<UIWidget>(UIWidget.CompareFunc));
		}
		int j = 0;
		int size2 = this.mChanged.size;
		while (j < size2)
		{
			this.Fill(this.mChanged.buffer[j]);
			j++;
		}
		this.UpdateDrawcalls();
		this.mChanged.Clear();
		this.mRebuildAll = false;
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00056F18 File Offset: 0x00055118
	public void Refresh()
	{
		UIWidget[] componentsInChildren = base.GetComponentsInChildren<UIWidget>();
		int i = 0;
		int num = componentsInChildren.Length;
		while (i < num)
		{
			componentsInChildren[i].Update();
			i++;
		}
		this.LateUpdate();
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00056F50 File Offset: 0x00055150
	public Vector3 CalculateConstrainOffset(Vector2 min, Vector2 max)
	{
		float num = this.clipRange.z * 0.5f;
		float num2 = this.clipRange.w * 0.5f;
		Vector2 vector = new Vector2(min.x, min.y);
		Vector2 vector2 = new Vector2(max.x, max.y);
		Vector2 vector3 = new Vector2(this.clipRange.x - num, this.clipRange.y - num2);
		Vector2 vector4 = new Vector2(this.clipRange.x + num, this.clipRange.y + num2);
		if (this.clipping == UIDrawCall.Clipping.SoftClip)
		{
			vector3.x += this.clipSoftness.x;
			vector3.y += this.clipSoftness.y;
			vector4.x -= this.clipSoftness.x;
			vector4.y -= this.clipSoftness.y;
		}
		return NGUIMath.ConstrainRect(vector, vector2, vector3, vector4);
	}

	// Token: 0x0600123B RID: 4667 RVA: 0x00057098 File Offset: 0x00055298
	public bool ConstrainTargetToBounds(Transform target, ref Bounds targetBounds, bool immediate)
	{
		Vector3 vector = this.CalculateConstrainOffset(targetBounds.min, targetBounds.max);
		if (vector.magnitude > 0f)
		{
			if (immediate)
			{
				target.localPosition += vector;
				targetBounds.center += vector;
				SpringPosition component = target.GetComponent<SpringPosition>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
			else
			{
				SpringPosition springPosition = SpringPosition.Begin(target.gameObject, target.localPosition + vector, 13f);
				springPosition.ignoreTimeScale = true;
				springPosition.worldSpace = false;
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600123C RID: 4668 RVA: 0x0005714C File Offset: 0x0005534C
	public bool ConstrainTargetToBounds(Transform target, bool immediate)
	{
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(this.cachedTransform, target);
		return this.ConstrainTargetToBounds(target, ref bounds, immediate);
	}

	// Token: 0x0600123D RID: 4669 RVA: 0x00057170 File Offset: 0x00055370
	private static void SetChildLayer(Transform t, int layer)
	{
		for (int i = 0; i < t.childCount; i++)
		{
			Transform child = t.GetChild(i);
			if (child.GetComponent<UIPanel>() == null)
			{
				child.gameObject.layer = layer;
				UIPanel.SetChildLayer(child, layer);
			}
		}
	}

	// Token: 0x0600123E RID: 4670 RVA: 0x000571C0 File Offset: 0x000553C0
	public static UIPanel Find(Transform trans, bool createIfMissing)
	{
		Transform transform = trans;
		UIPanel uipanel = null;
		while (uipanel == null && trans != null)
		{
			uipanel = trans.GetComponent<UIPanel>();
			if (uipanel != null)
			{
				break;
			}
			if (trans.parent == null)
			{
				break;
			}
			trans = trans.parent;
		}
		if (createIfMissing && uipanel == null && trans != transform)
		{
			uipanel = trans.gameObject.AddComponent<UIPanel>();
			UIPanel.SetChildLayer(uipanel.cachedTransform, uipanel.gameObject.layer);
		}
		return uipanel;
	}

	// Token: 0x0600123F RID: 4671 RVA: 0x00010EB9 File Offset: 0x0000F0B9
	public static UIPanel Find(Transform trans)
	{
		return UIPanel.Find(trans, true);
	}

	// Token: 0x04000CF2 RID: 3314
	public bool showInPanelTool = true;

	// Token: 0x04000CF3 RID: 3315
	public bool generateNormals;

	// Token: 0x04000CF4 RID: 3316
	public bool depthPass;

	// Token: 0x04000CF5 RID: 3317
	public bool widgetsAreStatic;

	// Token: 0x04000CF6 RID: 3318
	[HideInInspector]
	[SerializeField]
	private float mAlpha = 1f;

	// Token: 0x04000CF7 RID: 3319
	[HideInInspector]
	[SerializeField]
	private UIPanel.DebugInfo mDebugInfo = UIPanel.DebugInfo.Gizmos;

	// Token: 0x04000CF8 RID: 3320
	[HideInInspector]
	[SerializeField]
	private UIDrawCall.Clipping mClipping;

	// Token: 0x04000CF9 RID: 3321
	[HideInInspector]
	[SerializeField]
	private Vector4 mClipRange = Vector4.zero;

	// Token: 0x04000CFA RID: 3322
	[HideInInspector]
	[SerializeField]
	private Vector2 mClipSoftness = new Vector2(40f, 40f);

	// Token: 0x04000CFB RID: 3323
	private OrderedDictionary mChildren = new OrderedDictionary();

	// Token: 0x04000CFC RID: 3324
	private BetterList<UIWidget> mWidgets = new BetterList<UIWidget>();

	// Token: 0x04000CFD RID: 3325
	private BetterList<Material> mChanged = new BetterList<Material>();

	// Token: 0x04000CFE RID: 3326
	private BetterList<UIDrawCall> mDrawCalls = new BetterList<UIDrawCall>();

	// Token: 0x04000CFF RID: 3327
	private BetterList<Vector3> mVerts = new BetterList<Vector3>();

	// Token: 0x04000D00 RID: 3328
	private BetterList<Vector3> mNorms = new BetterList<Vector3>();

	// Token: 0x04000D01 RID: 3329
	private BetterList<Vector4> mTans = new BetterList<Vector4>();

	// Token: 0x04000D02 RID: 3330
	private BetterList<Vector2> mUvs = new BetterList<Vector2>();

	// Token: 0x04000D03 RID: 3331
	private BetterList<Color32> mCols = new BetterList<Color32>();

	// Token: 0x04000D04 RID: 3332
	private Transform mTrans;

	// Token: 0x04000D05 RID: 3333
	private Camera mCam;

	// Token: 0x04000D06 RID: 3334
	private int mLayer = -1;

	// Token: 0x04000D07 RID: 3335
	private bool mDepthChanged;

	// Token: 0x04000D08 RID: 3336
	private bool mRebuildAll;

	// Token: 0x04000D09 RID: 3337
	private bool mChangedLastFrame;

	// Token: 0x04000D0A RID: 3338
	private bool mWidgetsAdded;

	// Token: 0x04000D0B RID: 3339
	private float mMatrixTime;

	// Token: 0x04000D0C RID: 3340
	private Matrix4x4 mWorldToLocal = Matrix4x4.identity;

	// Token: 0x04000D0D RID: 3341
	private static float[] mTemp = new float[4];

	// Token: 0x04000D0E RID: 3342
	private Vector2 mMin = Vector2.zero;

	// Token: 0x04000D0F RID: 3343
	private Vector2 mMax = Vector2.zero;

	// Token: 0x04000D10 RID: 3344
	private List<Transform> mRemoved = new List<Transform>();

	// Token: 0x04000D11 RID: 3345
	private bool mCheckVisibility;

	// Token: 0x04000D12 RID: 3346
	private float mCullTime;

	// Token: 0x04000D13 RID: 3347
	private bool mCulled;

	// Token: 0x04000D14 RID: 3348
	private static BetterList<UINode> mHierarchy = new BetterList<UINode>();

	// Token: 0x020002C1 RID: 705
	public enum DebugInfo
	{
		// Token: 0x04000D16 RID: 3350
		None,
		// Token: 0x04000D17 RID: 3351
		Gizmos,
		// Token: 0x04000D18 RID: 3352
		Geometry
	}
}
