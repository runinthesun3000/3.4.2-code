using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200021A RID: 538
public abstract class UIItemSlot : MonoBehaviour
{
	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000E33 RID: 3635
	protected abstract InvGameItem observedItem { get; }

	// Token: 0x06000E34 RID: 3636
	protected abstract InvGameItem Replace(InvGameItem item);

	// Token: 0x06000E35 RID: 3637 RVA: 0x0004148C File Offset: 0x0003F68C
	private void OnTooltip(bool show)
	{
		InvGameItem invGameItem = ((!show) ? null : this.mItem);
		if (invGameItem != null)
		{
			InvBaseItem baseItem = invGameItem.baseItem;
			if (baseItem != null)
			{
				string text = string.Concat(new string[]
				{
					"[",
					NGUITools.EncodeColor(invGameItem.color),
					"]",
					invGameItem.name,
					"[-]\n"
				});
				string text2 = text;
				text = string.Concat(new object[] { text2, "[AFAFAF]Level ", invGameItem.itemLevel, " ", baseItem.slot });
				List<InvStat> list = invGameItem.CalculateStats();
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					InvStat invStat = list[i];
					if (invStat.amount != 0)
					{
						if (invStat.amount < 0)
						{
							text = text + "\n[FF0000]" + invStat.amount;
						}
						else
						{
							text = text + "\n[00FF00]+" + invStat.amount;
						}
						if (invStat.modifier == InvStat.Modifier.Percent)
						{
							text += "%";
						}
						text = text + " " + invStat.id;
						text += "[-]";
					}
					i++;
				}
				if (!string.IsNullOrEmpty(baseItem.description))
				{
					text = text + "\n[FF9900]" + baseItem.description;
				}
				UITooltip.ShowText(text);
				return;
			}
		}
		UITooltip.ShowText(null);
	}

	// Token: 0x06000E36 RID: 3638 RVA: 0x0004162C File Offset: 0x0003F82C
	private void OnClick()
	{
		if (UIItemSlot.mDraggedItem != null)
		{
			this.OnDrop(null);
		}
		else if (this.mItem != null)
		{
			UIItemSlot.mDraggedItem = this.Replace(null);
			if (UIItemSlot.mDraggedItem != null)
			{
				NGUITools.PlaySound(this.grabSound);
			}
			this.UpdateCursor();
		}
	}

	// Token: 0x06000E37 RID: 3639 RVA: 0x0000DD46 File Offset: 0x0000BF46
	private void OnDrag(Vector2 delta)
	{
		if (UIItemSlot.mDraggedItem == null && this.mItem != null)
		{
			UICamera.currentTouch.clickNotification = UICamera.ClickNotification.BasedOnDelta;
			UIItemSlot.mDraggedItem = this.Replace(null);
			NGUITools.PlaySound(this.grabSound);
			this.UpdateCursor();
		}
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x00041684 File Offset: 0x0003F884
	private void OnDrop(GameObject go)
	{
		InvGameItem invGameItem = this.Replace(UIItemSlot.mDraggedItem);
		if (UIItemSlot.mDraggedItem == invGameItem)
		{
			NGUITools.PlaySound(this.errorSound);
		}
		else if (invGameItem != null)
		{
			NGUITools.PlaySound(this.grabSound);
		}
		else
		{
			NGUITools.PlaySound(this.placeSound);
		}
		UIItemSlot.mDraggedItem = invGameItem;
		this.UpdateCursor();
	}

	// Token: 0x06000E39 RID: 3641 RVA: 0x000416E8 File Offset: 0x0003F8E8
	private void UpdateCursor()
	{
		if (UIItemSlot.mDraggedItem != null && UIItemSlot.mDraggedItem.baseItem != null)
		{
			UICursor.Set(UIItemSlot.mDraggedItem.baseItem.iconAtlas, UIItemSlot.mDraggedItem.baseItem.iconName);
		}
		else
		{
			UICursor.Clear();
		}
	}

	// Token: 0x06000E3A RID: 3642 RVA: 0x0004173C File Offset: 0x0003F93C
	private void Update()
	{
		InvGameItem observedItem = this.observedItem;
		if (this.mItem != observedItem)
		{
			this.mItem = observedItem;
			InvBaseItem invBaseItem = ((observedItem == null) ? null : observedItem.baseItem);
			if (this.label != null)
			{
				string text = ((observedItem == null) ? null : observedItem.name);
				if (string.IsNullOrEmpty(this.mText))
				{
					this.mText = this.label.text;
				}
				this.label.text = ((text == null) ? this.mText : text);
			}
			if (this.icon != null)
			{
				if (invBaseItem == null || invBaseItem.iconAtlas == null)
				{
					this.icon.enabled = false;
				}
				else
				{
					this.icon.atlas = invBaseItem.iconAtlas;
					this.icon.spriteName = invBaseItem.iconName;
					this.icon.enabled = true;
					this.icon.MakePixelPerfect();
				}
			}
			if (this.background != null)
			{
				this.background.color = ((observedItem == null) ? Color.white : observedItem.color);
			}
		}
	}

	// Token: 0x04000953 RID: 2387
	public UISprite icon;

	// Token: 0x04000954 RID: 2388
	public UIWidget background;

	// Token: 0x04000955 RID: 2389
	public UILabel label;

	// Token: 0x04000956 RID: 2390
	public AudioClip grabSound;

	// Token: 0x04000957 RID: 2391
	public AudioClip placeSound;

	// Token: 0x04000958 RID: 2392
	public AudioClip errorSound;

	// Token: 0x04000959 RID: 2393
	private InvGameItem mItem;

	// Token: 0x0400095A RID: 2394
	private string mText = string.Empty;

	// Token: 0x0400095B RID: 2395
	private static InvGameItem mDraggedItem;
}
