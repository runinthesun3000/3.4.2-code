using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021B RID: 539
[AddComponentMenu("NGUI/Examples/UI Item Storage")]
public class UIItemStorage : MonoBehaviour
{
	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0000DDC1 File Offset: 0x0000BFC1
	public List<InvGameItem> items
	{
		get
		{
			while (this.mItems.Count < this.maxItemCount)
			{
				this.mItems.Add(null);
			}
			return this.mItems;
		}
	}

	// Token: 0x06000E3D RID: 3645 RVA: 0x0000DDF0 File Offset: 0x0000BFF0
	public InvGameItem GetItem(int slot)
	{
		return (slot >= this.items.Count) ? null : this.mItems[slot];
	}

	// Token: 0x06000E3E RID: 3646 RVA: 0x0004187C File Offset: 0x0003FA7C
	public InvGameItem Replace(int slot, InvGameItem item)
	{
		if (slot < this.maxItemCount)
		{
			InvGameItem invGameItem = this.items[slot];
			this.mItems[slot] = item;
			return invGameItem;
		}
		return item;
	}

	// Token: 0x06000E3F RID: 3647 RVA: 0x000418B4 File Offset: 0x0003FAB4
	private void Start()
	{
		if (this.template != null)
		{
			int num = 0;
			Bounds bounds = default(Bounds);
			for (int i = 0; i < this.maxRows; i++)
			{
				for (int j = 0; j < this.maxColumns; j++)
				{
					GameObject gameObject = NGUITools.AddChild(base.gameObject, this.template);
					Transform transform = gameObject.transform;
					transform.localPosition = new Vector3((float)this.padding + ((float)j + 0.5f) * (float)this.spacing, (float)(-(float)this.padding) - ((float)i + 0.5f) * (float)this.spacing, 0f);
					UIStorageSlot component = gameObject.GetComponent<UIStorageSlot>();
					if (component != null)
					{
						component.storage = this;
						component.slot = num;
					}
					bounds.Encapsulate(new Vector3((float)this.padding * 2f + (float)((j + 1) * this.spacing), (float)(-(float)this.padding) * 2f - (float)((i + 1) * this.spacing), 0f));
					if (++num >= this.maxItemCount)
					{
						if (this.background != null)
						{
							this.background.transform.localScale = bounds.size;
						}
						return;
					}
				}
			}
			if (this.background != null)
			{
				this.background.transform.localScale = bounds.size;
			}
		}
	}

	// Token: 0x0400095C RID: 2396
	public int maxItemCount = 8;

	// Token: 0x0400095D RID: 2397
	public int maxRows = 4;

	// Token: 0x0400095E RID: 2398
	public int maxColumns = 4;

	// Token: 0x0400095F RID: 2399
	public GameObject template;

	// Token: 0x04000960 RID: 2400
	public UIWidget background;

	// Token: 0x04000961 RID: 2401
	public int spacing = 128;

	// Token: 0x04000962 RID: 2402
	public int padding = 10;

	// Token: 0x04000963 RID: 2403
	private List<InvGameItem> mItems = new List<InvGameItem>();
}
