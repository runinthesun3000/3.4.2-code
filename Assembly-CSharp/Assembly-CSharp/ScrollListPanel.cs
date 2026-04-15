using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x020003CB RID: 971
public class ScrollListPanel : MonoBehaviour
{
	// Token: 0x060019C6 RID: 6598 RVA: 0x000ABCA8 File Offset: 0x000A9EA8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "contents");
		this._grid = Util.FindComponent<UIGrid>(objectExactMatch);
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x000114FC File Offset: 0x0000F6FC
	public void Reposition(Vector3 newPosition, float strength)
	{
		SpringPanel.Begin(this._grid.gameObject, newPosition, strength, true);
	}

	// Token: 0x170003FA RID: 1018
	// (get) Token: 0x060019C9 RID: 6601 RVA: 0x0001151B File Offset: 0x0000F71B
	// (set) Token: 0x060019C8 RID: 6600 RVA: 0x00011512 File Offset: 0x0000F712
	public GameObject GridItemPrefab
	{
		get
		{
			return this._gridItemPrefab;
		}
		set
		{
			this._gridItemPrefab = value;
		}
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x000ABCD4 File Offset: 0x000A9ED4
	public void OnNewItemSelected(ScrollListItem selectedItem)
	{
		if (!this._animateToMiddleOnSelection)
		{
			return;
		}
		Vector3 vector = UICamera.mainCamera.ScreenToWorldPoint(new Vector3(Util.ScreenSize.x * 0.5f, 0f, 0f));
		float num = selectedItem.gameObject.transform.position.x - vector.x;
		if (!(this._selectedItem == null))
		{
			this.Reposition(new Vector3(this._grid.gameObject.transform.position.x - num, this._grid.gameObject.transform.position.y, this._grid.gameObject.transform.position.z), 8f);
		}
		this._selectedItem = selectedItem;
		foreach (GameObject gameObject in this._panelItems)
		{
			ScrollListItem component = gameObject.GetComponent<ScrollListItem>();
			if (component != this._selectedItem)
			{
				component.ToggleItemSelected(false);
			}
		}
	}

	// Token: 0x060019CB RID: 6603 RVA: 0x000ABE34 File Offset: 0x000AA034
	public ScrollListItemPerformanceUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.ENGINE_UPGRADE_CATEGORY engineUpgradeCategory, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemPerformanceUpgrade scrollListItemPerformanceUpgrade = Util.FindComponent<ScrollListItemPerformanceUpgrade>(gameObject);
		scrollListItemPerformanceUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemPerformanceUpgrade.Size.x + padding;
		scrollListItemPerformanceUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, engineUpgradeCategory, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemPerformanceUpgrade;
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x000ABEA8 File Offset: 0x000AA0A8
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VISUAL_UPGRADE_CATEGORY visualUpgradeCategory, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeCategory);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x000ABF1C File Offset: 0x000AA11C
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, string spriteName, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, spriteName, visualUpgradeMetadata);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x000ABF90 File Offset: 0x000AA190
	public ScrollListItemVisualUpgrade AddItemToPanel(GameObject callbackGameObject, string callBackFunctionName, string label, CarDB.VisualUpgradeMetaData visualUpgradeMetadata, bool owned, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemVisualUpgrade scrollListItemVisualUpgrade = Util.FindComponent<ScrollListItemVisualUpgrade>(gameObject);
		scrollListItemVisualUpgrade.ParentPanel = this;
		this._grid.cellWidth = scrollListItemVisualUpgrade.Size.x + padding;
		scrollListItemVisualUpgrade.SetParameters(callbackGameObject, callBackFunctionName, label, visualUpgradeMetadata.visualUpgradeUIIconName, visualUpgradeMetadata);
		scrollListItemVisualUpgrade.ToggleOwned(owned);
		this._panelItems.Add(gameObject);
		return scrollListItemVisualUpgrade;
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x000AC010 File Offset: 0x000AA210
	public ScrollListItemOnline AddItemToPanel(float won, float lost, float currencyReward, float respect, string userTexturePath, string userOldTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemOnline scrollListItemOnline = Util.FindComponent<ScrollListItemOnline>(gameObject);
		this._grid.cellWidth = scrollListItemOnline.Size.x + padding;
		scrollListItemOnline.SetParameters(won, lost, currencyReward, respect, userTexturePath, userOldTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemOnline;
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x000AC080 File Offset: 0x000AA280
	public ScrollListItemRaceWars AddItemToPanel(ScrollListItemRaceWars.ITEM_TYPE carType, string userTexturePath, string textureName, float padding = 0f)
	{
		GameObject gameObject = NGUITools.AddChild(this._grid.gameObject, this._gridItemPrefab);
		gameObject.name = "ScrollListItem";
		ScrollListItemRaceWars scrollListItemRaceWars = Util.FindComponent<ScrollListItemRaceWars>(gameObject);
		this._grid.cellWidth = scrollListItemRaceWars.Size.x + padding;
		scrollListItemRaceWars.SetParameters(carType, userTexturePath, textureName);
		this._panelItems.Add(gameObject);
		return scrollListItemRaceWars;
	}

	// Token: 0x04001C39 RID: 7225
	public GameObject _emptyItemPrefab;

	// Token: 0x04001C3A RID: 7226
	public bool _animateToMiddleOnSelection;

	// Token: 0x04001C3B RID: 7227
	private GameObject _gridItemPrefab;

	// Token: 0x04001C3C RID: 7228
	private ScrollListItem _selectedItem;

	// Token: 0x04001C3D RID: 7229
	private UIGrid _grid;

	// Token: 0x04001C3E RID: 7230
	private List<GameObject> _panelItems = new List<GameObject>();

	// Token: 0x04001C3F RID: 7231
	public UIPanel contents;
}
