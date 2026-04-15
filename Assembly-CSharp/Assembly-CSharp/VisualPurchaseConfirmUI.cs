using System;
using EB;
using UnityEngine;

// Token: 0x0200038E RID: 910
public class VisualPurchaseConfirmUI : PopupScript
{
	// Token: 0x06001841 RID: 6209 RVA: 0x000A3970 File Offset: 0x000A1B70
	private void Start()
	{
		base.OnStart();
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.transform.parent.gameObject, "VisualUpgradeUI");
		this.vui = Util.FindComponent<VisualUpgradeUI>(objectExactMatch);
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(objectExactMatch, "HardCur_btn");
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch2, "Amount");
		UILabel uilabel = Util.FindComponent<UILabel>(objectExactMatch3);
		this._HardCurrency.text = uilabel.text;
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(objectExactMatch2, "XPLabel");
		UILabel uilabel2 = Util.FindComponent<UILabel>(objectExactMatch4);
		this._hardXPRewardLbl.text = uilabel2.text;
		NGUITools.SetActive(this._HardCurrency.transform.parent.gameObject, objectExactMatch2.activeSelf);
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(objectExactMatch, "SoftCur_btn");
		GameObject objectExactMatch6 = Util.GetObjectExactMatch(objectExactMatch5, "Amount");
		UILabel uilabel3 = Util.FindComponent<UILabel>(objectExactMatch6);
		this._SoftCurrency.text = uilabel3.text;
		GameObject objectExactMatch7 = Util.GetObjectExactMatch(objectExactMatch5, "XPLabel");
		UILabel uilabel4 = Util.FindComponent<UILabel>(objectExactMatch7);
		this._softXPRewardLbl.text = uilabel4.text;
		NGUITools.SetActive(this._SoftCurrency.transform.parent.gameObject, objectExactMatch5.activeSelf);
		if (!objectExactMatch5.activeSelf)
		{
			GameObject objectExactMatch8 = Util.GetObjectExactMatch(base.gameObject, "Leave_btn");
			if (objectExactMatch8 != null)
			{
				objectExactMatch8.transform.localPosition = this._leaveBtnPosition;
			}
			this._HardCurrency.transform.parent.localPosition = this._hardBtnPosition;
		}
	}

	// Token: 0x06001842 RID: 6210 RVA: 0x00010403 File Offset: 0x0000E603
	protected override void Close(GameObject caller)
	{
		this.vui.CloseScreen();
		base.Close(caller);
	}

	// Token: 0x06001843 RID: 6211 RVA: 0x00010417 File Offset: 0x0000E617
	private void OnPurchaseWithHardCurrency()
	{
		this.vui.OnPurchaseWithHardCurrency();
	}

	// Token: 0x06001844 RID: 6212 RVA: 0x00010424 File Offset: 0x0000E624
	private void OnPurchaseWithSoftCurrency()
	{
		this.vui.OnPurchaseWithSoftCurrency();
	}

	// Token: 0x06001845 RID: 6213 RVA: 0x00010431 File Offset: 0x0000E631
	private void OnLeave()
	{
		this.Close(base.gameObject);
	}

	// Token: 0x04001A65 RID: 6757
	private VisualUpgradeUI vui;

	// Token: 0x04001A66 RID: 6758
	public UILabel _SoftCurrency;

	// Token: 0x04001A67 RID: 6759
	public UILabel _HardCurrency;

	// Token: 0x04001A68 RID: 6760
	public UILabel _softXPRewardLbl;

	// Token: 0x04001A69 RID: 6761
	public UILabel _hardXPRewardLbl;

	// Token: 0x04001A6A RID: 6762
	public Vector3 _leaveBtnPosition;

	// Token: 0x04001A6B RID: 6763
	public Vector3 _hardBtnPosition;
}
