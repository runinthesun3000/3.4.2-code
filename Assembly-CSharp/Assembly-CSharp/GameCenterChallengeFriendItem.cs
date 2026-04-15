using System;
using EB;
using UnityEngine;
using UnityEngine.SocialPlatforms;

// Token: 0x020002AB RID: 683
public class GameCenterChallengeFriendItem : MonoBehaviour
{
	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06001131 RID: 4401 RVA: 0x0000CCA1 File Offset: 0x0000AEA1
	// (set) Token: 0x06001132 RID: 4402 RVA: 0x0006DBCC File Offset: 0x0006BDCC
	public bool Selected
	{
		get
		{
			return this._isSelected;
		}
		set
		{
			this._isSelected = value;
			if (this.selectedObj != null && this.defaultObj != null)
			{
				NGUITools.SetActive(this.selectedObj, this._isSelected);
				NGUITools.SetActive(this.defaultObj, !this._isSelected);
			}
			if (this._updateCallback != null)
			{
				this._updateCallback();
			}
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06001133 RID: 4403 RVA: 0x0000CCA9 File Offset: 0x0000AEA9
	public IUserProfile UserProfile
	{
		get
		{
			return this._friendProfile;
		}
	}

	// Token: 0x06001134 RID: 4404 RVA: 0x0006DC40 File Offset: 0x0006BE40
	public void Initialize(IUserProfile profile, global::EB.Action callback)
	{
		this._updateCallback = callback;
		this._friendProfile = profile;
		if (this._friendProfile != null)
		{
			global::UnityEngine.Debug.Log("Initialize friend item");
			UITexture component = Util.GetObjectExactMatch(base.gameObject, "texture").GetComponent<UITexture>();
			component.mainTexture = this._friendProfile.image;
			if (component.mainTexture == null)
			{
				global::UnityEngine.Debug.Log("texture is null for " + this._friendProfile.userName);
			}
			this.selectedObj = Util.GetObjectExactMatch(base.gameObject, "Selected");
			this.defaultObj = Util.GetObjectExactMatch(base.gameObject, "Default");
			UIUtils.SetLabelContents(this.selectedObj, "LabelName", this._friendProfile.userName);
			UIUtils.SetLabelContents(this.defaultObj, "LabelName", this._friendProfile.userName);
			this.Selected = false;
		}
	}

	// Token: 0x06001135 RID: 4405 RVA: 0x0000CCB1 File Offset: 0x0000AEB1
	private void OnClick()
	{
		this.Selected = !this.Selected;
	}

	// Token: 0x0400123E RID: 4670
	private IUserProfile _friendProfile;

	// Token: 0x0400123F RID: 4671
	private bool _isSelected;

	// Token: 0x04001240 RID: 4672
	private GameObject selectedObj;

	// Token: 0x04001241 RID: 4673
	private GameObject defaultObj;

	// Token: 0x04001242 RID: 4674
	private global::EB.Action _updateCallback;
}
