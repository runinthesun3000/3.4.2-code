using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.IAP;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x02000256 RID: 598
public class WalletListener : MonoBehaviour, global::EB.Sparx.WalletListener
{
	// Token: 0x06000ED5 RID: 3797 RVA: 0x0000B893 File Offset: 0x00009A93
	public WalletListener()
	{
		global::WalletListener.Instance = this;
	}

	// Token: 0x170002BC RID: 700
	// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0000B8AC File Offset: 0x00009AAC
	// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0000B8B3 File Offset: 0x00009AB3
	public static global::WalletListener Instance { get; set; }

	// Token: 0x06000ED8 RID: 3800 RVA: 0x0000B8BB File Offset: 0x00009ABB
	public void Debit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		value = Mathf.Max(0, value);
		if (value == 0)
		{
			cb(true);
			return;
		}
		Coroutines.Run(this.DoDebit(value, reason, xpAward, cb));
	}

	// Token: 0x06000ED9 RID: 3801 RVA: 0x0005F5DC File Offset: 0x0005D7DC
	private IEnumerator DoDebit(int value, string reason, int xpAward, global::EB.Action<bool> cb)
	{
		int id = Hub.Instance.WalletManager.Debit(value, reason);
		bool result = false;
		bool done = false;
		float wait = global::UnityEngine.Time.realtimeSinceStartup + 0.6f;
		this._callbacks[id] = delegate(bool r)
		{
			result = r;
			done = true;
			if (r)
			{
				Profile.Instance.HardCurrencySpent(value, reason, xpAward);
			}
		};
		while (!done || global::UnityEngine.Time.realtimeSinceStartup < wait)
		{
			yield return 1;
		}
		cb(result);
		yield break;
	}

	// Token: 0x06000EDA RID: 3802 RVA: 0x00002A75 File Offset: 0x00000C75
	public void OnBalanceUpdated(int balance)
	{
	}

	// Token: 0x06000EDB RID: 3803 RVA: 0x00002A75 File Offset: 0x00000C75
	public void OnCreditSuceeded(int id)
	{
	}

	// Token: 0x06000EDC RID: 3804 RVA: 0x0005F634 File Offset: 0x0005D834
	public void OnDebitFailed(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(false);
		}
	}

	// Token: 0x06000EDD RID: 3805 RVA: 0x0005F668 File Offset: 0x0005D868
	public void OnDebitSuceeded(int id)
	{
		global::EB.Action<bool> action;
		if (this._callbacks.TryGetValue(id, out action))
		{
			this._callbacks.Remove(id);
			action(true);
		}
	}

	// Token: 0x06000EDE RID: 3806 RVA: 0x0000B8E6 File Offset: 0x00009AE6
	public void OnOffersFetched()
	{
		BeginnerSaleManager.Instance.OnOffersFetched();
		ScreenManager.Instance.BroadcastMessage("OnOffersFetched", SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOffersFetched", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EDF RID: 3807 RVA: 0x0000B91C File Offset: 0x00009B1C
	public void OnOfferPurchaseFailed(string error)
	{
		PremiumAccountManager.Instance.OnPurchaseFail();
		ScreenManager.Instance.BroadcastMessage("OnOfferPurchaseFailed", error, SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseFailed", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EE0 RID: 3808 RVA: 0x0000B953 File Offset: 0x00009B53
	public void OnOfferPurchaseSuceeded(Item item)
	{
		BeginnerSaleManager.Instance.OnOfferPurchaseSuceeded();
		ScreenManager.Instance.BroadcastMessage("OnOfferPurchaseSucceeded", SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseSucceeded", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x06000EE1 RID: 3809 RVA: 0x0000B989 File Offset: 0x00009B89
	public void OnOfferPurchaseCanceled()
	{
		PremiumAccountManager.Instance.OnPurchaseFail();
		ScreenManager.Instance.BroadcastMessage("OnOfferPurchaseCanceled", SendMessageOptions.DontRequireReceiver);
		global::EB.Sequence.Component.Activate(base.gameObject, "OnOfferPurchaseCanceled", typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x04000EDF RID: 3807
	public const float minTime = 0.6f;

	// Token: 0x04000EE0 RID: 3808
	private Dictionary<int, global::EB.Action<bool>> _callbacks = new Dictionary<int, global::EB.Action<bool>>();
}
