using System;
using UnityEngine;

// Token: 0x02000068 RID: 104
public class CarVisualUpgrade : MonoBehaviour
{
	// Token: 0x1700006B RID: 107
	// (get) Token: 0x06000298 RID: 664 RVA: 0x00003C39 File Offset: 0x00001E39
	// (set) Token: 0x06000297 RID: 663 RVA: 0x00003C30 File Offset: 0x00001E30
	public string UiName
	{
		get
		{
			return this._uiName;
		}
		set
		{
			this._uiName = value;
		}
	}

	// Token: 0x1700006C RID: 108
	// (get) Token: 0x0600029A RID: 666 RVA: 0x00003C4A File Offset: 0x00001E4A
	// (set) Token: 0x06000299 RID: 665 RVA: 0x00003C41 File Offset: 0x00001E41
	public float HardCurrency
	{
		get
		{
			return this._hardCurrency;
		}
		set
		{
			this._hardCurrency = value;
		}
	}

	// Token: 0x1700006D RID: 109
	// (get) Token: 0x0600029C RID: 668 RVA: 0x00003C5B File Offset: 0x00001E5B
	// (set) Token: 0x0600029B RID: 667 RVA: 0x00003C52 File Offset: 0x00001E52
	public float HardCurrencySale
	{
		get
		{
			return this._hardCurrencySale;
		}
		set
		{
			this._hardCurrencySale = value;
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600029E RID: 670 RVA: 0x00003C6C File Offset: 0x00001E6C
	// (set) Token: 0x0600029D RID: 669 RVA: 0x00003C63 File Offset: 0x00001E63
	public float SoftCurrency
	{
		get
		{
			return this._softCurrency;
		}
		set
		{
			this._softCurrency = value;
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060002A0 RID: 672 RVA: 0x00003C7D File Offset: 0x00001E7D
	// (set) Token: 0x0600029F RID: 671 RVA: 0x00003C74 File Offset: 0x00001E74
	public float SoftCurrencySale
	{
		get
		{
			return this._softCurrencySale;
		}
		set
		{
			this._softCurrencySale = value;
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060002A2 RID: 674 RVA: 0x00003C8E File Offset: 0x00001E8E
	// (set) Token: 0x060002A1 RID: 673 RVA: 0x00003C85 File Offset: 0x00001E85
	public string UiIconName
	{
		get
		{
			return this._uiIconName;
		}
		set
		{
			this._uiIconName = value;
		}
	}

	// Token: 0x17000071 RID: 113
	// (get) Token: 0x060002A4 RID: 676 RVA: 0x00003C9F File Offset: 0x00001E9F
	// (set) Token: 0x060002A3 RID: 675 RVA: 0x00003C96 File Offset: 0x00001E96
	public string UiIconNameLarge
	{
		get
		{
			return this._uiIconNameLarge;
		}
		set
		{
			this._uiIconNameLarge = value;
		}
	}

	// Token: 0x17000072 RID: 114
	// (get) Token: 0x060002A6 RID: 678 RVA: 0x00003CB0 File Offset: 0x00001EB0
	// (set) Token: 0x060002A5 RID: 677 RVA: 0x00003CA7 File Offset: 0x00001EA7
	public bool Locked
	{
		get
		{
			return this._locked;
		}
		set
		{
			this._locked = value;
		}
	}

	// Token: 0x17000073 RID: 115
	// (get) Token: 0x060002A8 RID: 680 RVA: 0x00003CC1 File Offset: 0x00001EC1
	// (set) Token: 0x060002A7 RID: 679 RVA: 0x00003CB8 File Offset: 0x00001EB8
	public float SoftCurrencyStyleBonus
	{
		get
		{
			return this._softCurrencyStyleBonus;
		}
		set
		{
			this._softCurrencyStyleBonus = value;
		}
	}

	// Token: 0x17000074 RID: 116
	// (get) Token: 0x060002AA RID: 682 RVA: 0x00003CD2 File Offset: 0x00001ED2
	// (set) Token: 0x060002A9 RID: 681 RVA: 0x00003CC9 File Offset: 0x00001EC9
	public int UiScreenOrder
	{
		get
		{
			return this._uiScreenOrder;
		}
		set
		{
			this._uiScreenOrder = value;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x060002AC RID: 684 RVA: 0x00003CE3 File Offset: 0x00001EE3
	// (set) Token: 0x060002AB RID: 683 RVA: 0x00003CDA File Offset: 0x00001EDA
	public CarDB.VISUAL_UPGRADE_DEVICE_TYPE VisualUpgradeDeviceType
	{
		get
		{
			return this._visualUpgradeDeviceType;
		}
		set
		{
			this._visualUpgradeDeviceType = value;
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x060002AE RID: 686 RVA: 0x00003CF4 File Offset: 0x00001EF4
	// (set) Token: 0x060002AD RID: 685 RVA: 0x00003CEB File Offset: 0x00001EEB
	public bool Hidden
	{
		get
		{
			return this._hidden;
		}
		set
		{
			this._hidden = value;
		}
	}

	// Token: 0x17000077 RID: 119
	// (get) Token: 0x060002B0 RID: 688 RVA: 0x00003D05 File Offset: 0x00001F05
	// (set) Token: 0x060002AF RID: 687 RVA: 0x00003CFC File Offset: 0x00001EFC
	public bool Customizable
	{
		get
		{
			return this._customizable;
		}
		set
		{
			this._customizable = value;
		}
	}

	// Token: 0x17000078 RID: 120
	// (get) Token: 0x060002B2 RID: 690 RVA: 0x00003D16 File Offset: 0x00001F16
	// (set) Token: 0x060002B1 RID: 689 RVA: 0x00003D0D File Offset: 0x00001F0D
	public bool New
	{
		get
		{
			return this._new;
		}
		set
		{
			this._new = value;
		}
	}

	// Token: 0x17000079 RID: 121
	// (get) Token: 0x060002B4 RID: 692 RVA: 0x00003D27 File Offset: 0x00001F27
	// (set) Token: 0x060002B3 RID: 691 RVA: 0x00003D1E File Offset: 0x00001F1E
	public int DeafaultMaterialHash
	{
		get
		{
			return this._defaultMaterialHash;
		}
		set
		{
			this._defaultMaterialHash = value;
		}
	}

	// Token: 0x040002B5 RID: 693
	public string _uiName;

	// Token: 0x040002B6 RID: 694
	public float _hardCurrency;

	// Token: 0x040002B7 RID: 695
	public float _softCurrency;

	// Token: 0x040002B8 RID: 696
	public float _hardCurrencySale;

	// Token: 0x040002B9 RID: 697
	public float _softCurrencySale;

	// Token: 0x040002BA RID: 698
	public string _uiIconName;

	// Token: 0x040002BB RID: 699
	public string _uiIconNameLarge;

	// Token: 0x040002BC RID: 700
	public bool _locked;

	// Token: 0x040002BD RID: 701
	public float _softCurrencyStyleBonus;

	// Token: 0x040002BE RID: 702
	public int _uiScreenOrder;

	// Token: 0x040002BF RID: 703
	public CarDB.VISUAL_UPGRADE_DEVICE_TYPE _visualUpgradeDeviceType;

	// Token: 0x040002C0 RID: 704
	public bool _hidden;

	// Token: 0x040002C1 RID: 705
	public bool _customizable = true;

	// Token: 0x040002C2 RID: 706
	public bool _new;

	// Token: 0x040002C3 RID: 707
	public int _defaultMaterialHash;
}
