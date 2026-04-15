using System;
using UnityEngine;

// Token: 0x02000281 RID: 641
[RequireComponent(typeof(UIPanel))]
[AddComponentMenu("NGUI/Internal/Spring Panel")]
public class SpringPanel : IgnoreTimeScale
{
	// Token: 0x0600106A RID: 4202 RVA: 0x0000F872 File Offset: 0x0000DA72
	private void Start()
	{
		this.mPanel = base.GetComponent<UIPanel>();
		this.mDrag = base.GetComponent<UIDraggablePanel>();
		this.mTrans = base.transform;
	}

	// Token: 0x0600106B RID: 4203 RVA: 0x0004C68C File Offset: 0x0004A88C
	private void Update()
	{
		float num = base.UpdateRealTimeDelta();
		if (this._useWorldSpace)
		{
			if (this.mThreshold == 0f)
			{
				this.mThreshold = (this.target - this.mTrans.position).magnitude * 0.005f;
			}
		}
		else if (this.mThreshold == 0f)
		{
			this.mThreshold = (this.target - this.mTrans.localPosition).magnitude * 0.005f;
		}
		bool flag = false;
		Vector3 vector = ((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position);
		Vector3 vector2 = NGUIMath.SpringLerp((!this._useWorldSpace) ? this.mTrans.localPosition : this.mTrans.position, this.target, this.strength, num);
		if (this.mThreshold >= Vector3.Magnitude(vector2 - this.target))
		{
			vector2 = this.target;
			base.enabled = false;
			flag = true;
		}
		if (this._useWorldSpace)
		{
			this.mTrans.position = vector2;
		}
		else
		{
			this.mTrans.localPosition = vector2;
		}
		Vector3 vector3 = vector2 - vector;
		Vector4 clipRange = this.mPanel.clipRange;
		clipRange.x -= vector3.x;
		clipRange.y -= vector3.y;
		this.mPanel.clipRange = clipRange;
		if (this.mDrag != null)
		{
			this.mDrag.UpdateScrollbars(false);
		}
		if (flag && this.onFinished != null)
		{
			this.onFinished();
		}
	}

	// Token: 0x0600106C RID: 4204 RVA: 0x0004C864 File Offset: 0x0004AA64
	public static SpringPanel Begin(GameObject go, Vector3 pos, float strength, bool useWorldSpace = false)
	{
		SpringPanel springPanel = go.GetComponent<SpringPanel>();
		if (springPanel == null)
		{
			springPanel = go.AddComponent<SpringPanel>();
		}
		springPanel.target = pos;
		springPanel.strength = strength;
		springPanel.onFinished = null;
		springPanel._useWorldSpace = useWorldSpace;
		if (!springPanel.enabled)
		{
			springPanel.mThreshold = 0f;
			springPanel.enabled = true;
		}
		return springPanel;
	}

	// Token: 0x04000B74 RID: 2932
	public Vector3 target = Vector3.zero;

	// Token: 0x04000B75 RID: 2933
	public float strength = 10f;

	// Token: 0x04000B76 RID: 2934
	public SpringPanel.OnFinished onFinished;

	// Token: 0x04000B77 RID: 2935
	public bool _useWorldSpace;

	// Token: 0x04000B78 RID: 2936
	private UIPanel mPanel;

	// Token: 0x04000B79 RID: 2937
	private Transform mTrans;

	// Token: 0x04000B7A RID: 2938
	private float mThreshold;

	// Token: 0x04000B7B RID: 2939
	private UIDraggablePanel mDrag;

	// Token: 0x02000282 RID: 642
	// (Invoke) Token: 0x0600106E RID: 4206
	public delegate void OnFinished();
}
