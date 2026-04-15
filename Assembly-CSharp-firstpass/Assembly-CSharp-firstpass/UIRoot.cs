using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002C2 RID: 706
[AddComponentMenu("NGUI/UI/Root")]
[ExecuteInEditMode]
public class UIRoot : MonoBehaviour
{
	// Token: 0x1700028F RID: 655
	// (get) Token: 0x06001242 RID: 4674 RVA: 0x00010EFE File Offset: 0x0000F0FE
	public static List<UIRoot> list
	{
		get
		{
			return UIRoot.mRoots;
		}
	}

	// Token: 0x17000290 RID: 656
	// (get) Token: 0x06001243 RID: 4675 RVA: 0x00057268 File Offset: 0x00055468
	public int activeHeight
	{
		get
		{
			int num = Mathf.Max(2, Screen.height);
			if (this.scalingStyle == UIRoot.Scaling.FixedSize)
			{
				return this.manualHeight;
			}
			if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
			{
				return this.manualHeight;
			}
			if (num < this.minimumHeight)
			{
				return this.minimumHeight;
			}
			if (num > this.maximumHeight)
			{
				return this.maximumHeight;
			}
			return num;
		}
	}

	// Token: 0x17000291 RID: 657
	// (get) Token: 0x06001244 RID: 4676 RVA: 0x00010F05 File Offset: 0x0000F105
	public float pixelSizeAdjustment
	{
		get
		{
			return this.GetPixelSizeAdjustment(Screen.height);
		}
	}

	// Token: 0x06001245 RID: 4677 RVA: 0x000572D0 File Offset: 0x000554D0
	public static float GetPixelSizeAdjustment(GameObject go)
	{
		UIRoot uiroot = NGUITools.FindInParents<UIRoot>(go);
		return (!(uiroot != null)) ? 1f : uiroot.pixelSizeAdjustment;
	}

	// Token: 0x06001246 RID: 4678 RVA: 0x00057300 File Offset: 0x00055500
	public float GetPixelSizeAdjustment(int height)
	{
		height = Mathf.Max(2, height);
		if (this.scalingStyle == UIRoot.Scaling.FixedSize)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (this.scalingStyle == UIRoot.Scaling.FixedSizeOnMobiles)
		{
			return (float)this.manualHeight / (float)height;
		}
		if (height < this.minimumHeight)
		{
			return (float)this.minimumHeight / (float)height;
		}
		if (height > this.maximumHeight)
		{
			return (float)this.maximumHeight / (float)height;
		}
		return 1f;
	}

	// Token: 0x06001247 RID: 4679 RVA: 0x00010F12 File Offset: 0x0000F112
	private void Awake()
	{
		this.mTrans = base.transform;
		UIRoot.mRoots.Add(this);
		if (this.automatic)
		{
			this.scalingStyle = UIRoot.Scaling.PixelPerfect;
			this.automatic = false;
		}
	}

	// Token: 0x06001248 RID: 4680 RVA: 0x00010F44 File Offset: 0x0000F144
	private void OnDestroy()
	{
		UIRoot.mRoots.Remove(this);
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x00057378 File Offset: 0x00055578
	private void Start()
	{
		UIOrthoCamera componentInChildren = base.GetComponentInChildren<UIOrthoCamera>();
		if (componentInChildren != null)
		{
			Debug.LogWarning("UIRoot should not be active at the same time as UIOrthoCamera. Disabling UIOrthoCamera.", componentInChildren);
			Camera component = componentInChildren.gameObject.GetComponent<Camera>();
			componentInChildren.enabled = false;
			if (component != null)
			{
				component.orthographicSize = 1f;
			}
		}
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x000573D0 File Offset: 0x000555D0
	private void Update()
	{
		if (this.mTrans != null)
		{
			float num = (float)this.activeHeight;
			if (num > 0f)
			{
				float num2 = 2f / num;
				Vector3 localScale = this.mTrans.localScale;
				if (Mathf.Abs(localScale.x - num2) > 1.401298E-45f || Mathf.Abs(localScale.y - num2) > 1.401298E-45f || Mathf.Abs(localScale.z - num2) > 1.401298E-45f)
				{
					this.mTrans.localScale = new Vector3(num2, num2, num2);
				}
			}
		}
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x00057470 File Offset: 0x00055670
	public static void Broadcast(string funcName)
	{
		int i = 0;
		int count = UIRoot.mRoots.Count;
		while (i < count)
		{
			UIRoot uiroot = UIRoot.mRoots[i];
			if (uiroot != null)
			{
				uiroot.BroadcastMessage(funcName, SendMessageOptions.DontRequireReceiver);
			}
			i++;
		}
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x000574BC File Offset: 0x000556BC
	public static void Broadcast(string funcName, object param)
	{
		if (param == null)
		{
			Debug.LogError("SendMessage is bugged when you try to pass 'null' in the parameter field. It behaves as if no parameter was specified.");
		}
		else
		{
			int i = 0;
			int count = UIRoot.mRoots.Count;
			while (i < count)
			{
				UIRoot uiroot = UIRoot.mRoots[i];
				if (uiroot != null)
				{
					uiroot.BroadcastMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
				}
				i++;
			}
		}
	}

	// Token: 0x04000D19 RID: 3353
	private static List<UIRoot> mRoots = new List<UIRoot>();

	// Token: 0x04000D1A RID: 3354
	public UIRoot.Scaling scalingStyle = UIRoot.Scaling.FixedSize;

	// Token: 0x04000D1B RID: 3355
	[HideInInspector]
	public bool automatic;

	// Token: 0x04000D1C RID: 3356
	public int manualHeight = 720;

	// Token: 0x04000D1D RID: 3357
	public int minimumHeight = 320;

	// Token: 0x04000D1E RID: 3358
	public int maximumHeight = 1536;

	// Token: 0x04000D1F RID: 3359
	private Transform mTrans;

	// Token: 0x020002C3 RID: 707
	public enum Scaling
	{
		// Token: 0x04000D21 RID: 3361
		PixelPerfect,
		// Token: 0x04000D22 RID: 3362
		FixedSize,
		// Token: 0x04000D23 RID: 3363
		FixedSizeOnMobiles
	}
}
