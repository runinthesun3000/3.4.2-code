using System;
using EB;
using UnityEngine;

// Token: 0x0200039C RID: 924
public class VisualUpgradeRimPaintItem : MonoBehaviour
{
	// Token: 0x060018A8 RID: 6312 RVA: 0x000A72E8 File Offset: 0x000A54E8
	private void Awake()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Icon");
		this._iconTexture = Util.FindComponent<UITexture>(objectExactMatch);
		this._defaultIconTexturePosition = this._iconTexture.transform.localPosition;
		this._boxCollider = base.gameObject.GetComponent<BoxCollider>();
		this._ownedGameObj = Util.GetObjectExactMatch(base.gameObject, "OwnedIcon");
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "Container");
		objectExactMatch2.transform.localScale = new Vector3(-objectExactMatch2.transform.localScale.x, objectExactMatch2.transform.localScale.y, objectExactMatch2.transform.localScale.z);
		this.ToggleOwned(false);
	}

	// Token: 0x170003E1 RID: 993
	// (get) Token: 0x060018A9 RID: 6313 RVA: 0x00010706 File Offset: 0x0000E906
	public CarDB.VisualUpgradeMetaData VisualUpgradeMetadata
	{
		get
		{
			return this._vuMetaData;
		}
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x0001070E File Offset: 0x0000E90E
	public void SetParameters(GameObject callbackGameObject, string callbackFunctionName, CarDB.VisualUpgradeMetaData metaData)
	{
		this._texutrePath = "ui_visualupgrade/" + metaData.visualUpgradeUIIconName;
		this._callbackGameObject = callbackGameObject;
		this._callbackFunctionName = callbackFunctionName;
		this._vuMetaData = metaData;
		this.LoadTexture();
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x00010741 File Offset: 0x0000E941
	public void SelectItemWithNoCallback()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x000A73B4 File Offset: 0x000A55B4
	public virtual void OnScrollItemClicked()
	{
		base.gameObject.transform.parent.BroadcastMessage("ToggleItemSelected", false, SendMessageOptions.DontRequireReceiver);
		this.ToggleItemSelected(true);
		this._callbackGameObject.SendMessage(this._callbackFunctionName, this._vuMetaData);
	}

	// Token: 0x060018AD RID: 6317 RVA: 0x000A7400 File Offset: 0x000A5600
	public void ToggleItemSelected(bool selected)
	{
		if (selected)
		{
			this._iconTexture.transform.localPosition = new Vector3(this._defaultIconTexturePosition.x, this._defaultIconTexturePosition.y + 20f, this._defaultIconTexturePosition.z);
		}
		else
		{
			this._iconTexture.transform.localPosition = this._defaultIconTexturePosition;
		}
	}

	// Token: 0x060018AE RID: 6318 RVA: 0x0001076B File Offset: 0x0000E96B
	public void ToggleOwned(bool visible)
	{
		NGUITools.SetActive(this._ownedGameObj, visible);
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00010779 File Offset: 0x0000E979
	public Vector3 GetSize()
	{
		return this._boxCollider.size;
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00010786 File Offset: 0x0000E986
	private void LoadTexture()
	{
		TexturePoolManager.Instance.LoadTexture(this._texutrePath, this, new global::EB.Action<Texture2D>(this.OnTextureLoaded));
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x000107A5 File Offset: 0x0000E9A5
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._texutrePath);
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x000107B7 File Offset: 0x0000E9B7
	private void OnTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._iconTexture.mainTexture = texture;
			this._iconTexture.MakePixelPerfect();
		}
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x000107DC File Offset: 0x0000E9DC
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x04001AE1 RID: 6881
	private UITexture _iconTexture;

	// Token: 0x04001AE2 RID: 6882
	private Vector3 _defaultIconTexturePosition;

	// Token: 0x04001AE3 RID: 6883
	private string _callbackFunctionName;

	// Token: 0x04001AE4 RID: 6884
	private CarDB.VisualUpgradeMetaData _vuMetaData;

	// Token: 0x04001AE5 RID: 6885
	private BoxCollider _boxCollider;

	// Token: 0x04001AE6 RID: 6886
	private GameObject _callbackGameObject;

	// Token: 0x04001AE7 RID: 6887
	private GameObject _ownedGameObj;

	// Token: 0x04001AE8 RID: 6888
	private string _texutrePath;
}
