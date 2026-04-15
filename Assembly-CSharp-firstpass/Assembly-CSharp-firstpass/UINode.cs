using System;
using UnityEngine;

// Token: 0x0200028E RID: 654
public class UINode
{
	// Token: 0x060010B3 RID: 4275 RVA: 0x0000FB79 File Offset: 0x0000DD79
	public UINode(Transform t)
	{
		this.trans = t;
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x060010B4 RID: 4276 RVA: 0x0000FB96 File Offset: 0x0000DD96
	// (set) Token: 0x060010B5 RID: 4277 RVA: 0x0000FBBF File Offset: 0x0000DDBF
	public int visibleFlag
	{
		get
		{
			return (!(this.widget != null)) ? this.mVisibleFlag : this.widget.visibleFlag;
		}
		set
		{
			if (this.widget != null)
			{
				this.widget.visibleFlag = value;
			}
			else
			{
				this.mVisibleFlag = value;
			}
		}
	}

	// Token: 0x060010B6 RID: 4278 RVA: 0x0004D484 File Offset: 0x0004B684
	public bool HasChanged()
	{
		if (this.widget != null && this.widget.finalAlpha != this.mLastAlpha)
		{
			this.mLastAlpha = this.widget.finalAlpha;
			this.trans.hasChanged = false;
			return true;
		}
		if (this.trans.hasChanged)
		{
			this.trans.hasChanged = false;
			return true;
		}
		return false;
	}

	// Token: 0x04000BA7 RID: 2983
	private int mVisibleFlag = -1;

	// Token: 0x04000BA8 RID: 2984
	public Transform trans;

	// Token: 0x04000BA9 RID: 2985
	public UIWidget widget;

	// Token: 0x04000BAA RID: 2986
	private float mLastAlpha;

	// Token: 0x04000BAB RID: 2987
	public int changeFlag = -1;
}
