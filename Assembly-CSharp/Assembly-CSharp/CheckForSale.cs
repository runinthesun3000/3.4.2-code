using System;
using EB;
using EB.IAP;
using EB.Sparx;
using UnityEngine;

// Token: 0x0200019D RID: 413
public class CheckForSale : MonoBehaviour
{
	// Token: 0x06000960 RID: 2400 RVA: 0x000472C8 File Offset: 0x000454C8
	public static bool SaleOn()
	{
		WalletManager walletManager = Hub.Instance.WalletManager;
		Item[] payouts = walletManager.Payouts;
		foreach (Item item in payouts)
		{
			if (Dot.Integer("visible", item.info, 0) != 0)
			{
				int num = Dot.Integer("salebonus", item.info, 0);
				if (num != 0)
				{
					return true;
				}
				int num2 = Dot.Integer("saleoff", item.info, 0);
				if (num2 != 0)
				{
					return true;
				}
			}
		}
		return false;
	}
}
