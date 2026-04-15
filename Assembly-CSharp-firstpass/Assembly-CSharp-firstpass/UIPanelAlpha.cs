using System;
using UnityEngine;

// Token: 0x0200025F RID: 607
[AddComponentMenu("NGUI/Interaction/Panel Alpha")]
public class UIPanelAlpha : MonoBehaviour
{
	// Token: 0x06000F60 RID: 3936 RVA: 0x00046F18 File Offset: 0x00045118
	private void Start()
	{
		this.mColliders = base.GetComponentsInChildren<Collider>(true);
		this.mWidgets = base.GetComponentsInChildren<UIWidget>(true);
		if (this.mWidgets.Length == 0)
		{
			Debug.LogError("Expected to find widgets to work with", this);
			base.enabled = false;
			return;
		}
		this.mAlpha = new float[this.mWidgets.Length];
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			this.mAlpha[i] = this.mWidgets[i].alpha;
			i++;
		}
		this.mLastAlpha = Mathf.Clamp01(this.alpha);
		this.mLevel = ((this.mLastAlpha <= 0.99f) ? ((this.mLastAlpha >= 0.01f) ? 1 : 0) : 2);
		this.UpdateAlpha();
	}

	// Token: 0x06000F61 RID: 3937 RVA: 0x0000EECB File Offset: 0x0000D0CB
	private void Update()
	{
		this.alpha = Mathf.Clamp01(this.alpha);
		if (this.mLastAlpha != this.alpha)
		{
			this.mLastAlpha = this.alpha;
			this.UpdateAlpha();
		}
	}

	// Token: 0x06000F62 RID: 3938 RVA: 0x00046FEC File Offset: 0x000451EC
	private void UpdateAlpha()
	{
		int i = 0;
		int num = this.mWidgets.Length;
		while (i < num)
		{
			UIWidget uiwidget = this.mWidgets[i];
			if (uiwidget != null)
			{
				uiwidget.alpha = this.mAlpha[i] * this.alpha;
			}
			i++;
		}
		if (this.mLevel == 0)
		{
			Transform transform = base.transform;
			int j = 0;
			int childCount = transform.childCount;
			while (j < childCount)
			{
				NGUITools.SetActive(transform.GetChild(j).gameObject, true);
				j++;
			}
			int k = 0;
			int num2 = this.mColliders.Length;
			while (k < num2)
			{
				this.mColliders[k].enabled = false;
				k++;
			}
			this.mLevel = 1;
		}
		else if (this.mLevel == 2 && this.alpha < 0.99f)
		{
			TweenColor[] componentsInChildren = base.GetComponentsInChildren<TweenColor>();
			int l = 0;
			int num3 = componentsInChildren.Length;
			while (l < num3)
			{
				componentsInChildren[l].enabled = false;
				l++;
			}
			int m = 0;
			int num4 = this.mColliders.Length;
			while (m < num4)
			{
				this.mColliders[m].enabled = false;
				m++;
			}
			this.mLevel = 1;
		}
		if (this.mLevel == 1)
		{
			if (this.alpha < 0.01f)
			{
				Transform transform2 = base.transform;
				int n = 0;
				int childCount2 = transform2.childCount;
				while (n < childCount2)
				{
					NGUITools.SetActive(transform2.GetChild(n).gameObject, false);
					n++;
				}
				this.mLevel = 0;
			}
			else if (this.alpha > 0.99f)
			{
				int num5 = 0;
				int num6 = this.mColliders.Length;
				while (num5 < num6)
				{
					this.mColliders[num5].enabled = true;
					num5++;
				}
				this.mLevel = 2;
			}
		}
	}

	// Token: 0x04000AC5 RID: 2757
	public float alpha = 1f;

	// Token: 0x04000AC6 RID: 2758
	private Collider[] mColliders;

	// Token: 0x04000AC7 RID: 2759
	private UIWidget[] mWidgets;

	// Token: 0x04000AC8 RID: 2760
	private float[] mAlpha;

	// Token: 0x04000AC9 RID: 2761
	private float mLastAlpha = 1f;

	// Token: 0x04000ACA RID: 2762
	private int mLevel = 2;
}
