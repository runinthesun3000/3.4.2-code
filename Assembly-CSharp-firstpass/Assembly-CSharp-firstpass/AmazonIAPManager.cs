using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class AmazonIAPManager : MonoBehaviour
{
	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000007 RID: 7 RVA: 0x00005004 File Offset: 0x00003204
	// (remove) Token: 0x06000008 RID: 8 RVA: 0x0000501B File Offset: 0x0000321B
	public static event Action itemDataRequestFailedEvent;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000009 RID: 9 RVA: 0x00005032 File Offset: 0x00003232
	// (remove) Token: 0x0600000A RID: 10 RVA: 0x00005049 File Offset: 0x00003249
	public static event Action<List<string>, List<AmazonItem>> itemDataRequestFinishedEvent;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x0600000B RID: 11 RVA: 0x00005060 File Offset: 0x00003260
	// (remove) Token: 0x0600000C RID: 12 RVA: 0x00005077 File Offset: 0x00003277
	public static event Action<string> purchaseFailedEvent;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600000D RID: 13 RVA: 0x0000508E File Offset: 0x0000328E
	// (remove) Token: 0x0600000E RID: 14 RVA: 0x000050A5 File Offset: 0x000032A5
	public static event Action<AmazonReceipt> purchaseSuccessfulEvent;

	// Token: 0x14000005 RID: 5
	// (add) Token: 0x0600000F RID: 15 RVA: 0x000050BC File Offset: 0x000032BC
	// (remove) Token: 0x06000010 RID: 16 RVA: 0x000050D3 File Offset: 0x000032D3
	public static event Action purchaseUpdatesRequestFailedEvent;

	// Token: 0x14000006 RID: 6
	// (add) Token: 0x06000011 RID: 17 RVA: 0x000050EA File Offset: 0x000032EA
	// (remove) Token: 0x06000012 RID: 18 RVA: 0x00005101 File Offset: 0x00003301
	public static event Action<List<string>, List<AmazonReceipt>> purchaseUpdatesRequestSuccessfulEvent;

	// Token: 0x14000007 RID: 7
	// (add) Token: 0x06000013 RID: 19 RVA: 0x00005118 File Offset: 0x00003318
	// (remove) Token: 0x06000014 RID: 20 RVA: 0x0000512F File Offset: 0x0000332F
	public static event Action<bool> onSdkAvailableEvent;

	// Token: 0x14000008 RID: 8
	// (add) Token: 0x06000015 RID: 21 RVA: 0x00005146 File Offset: 0x00003346
	// (remove) Token: 0x06000016 RID: 22 RVA: 0x0000515D File Offset: 0x0000335D
	public static event Action<string> onGetUserIdResponseEvent;

	// Token: 0x06000017 RID: 23 RVA: 0x00005174 File Offset: 0x00003374
	private void Awake()
	{
		base.gameObject.name = base.GetType().ToString();
		Debug.Log("AmazonIAPManager.Awake called. " + base.gameObject.name);
		global::UnityEngine.Object.DontDestroyOnLoad(this);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000051AC File Offset: 0x000033AC
	public void itemDataRequestFailed(string empty)
	{
		if (AmazonIAPManager.itemDataRequestFailedEvent != null)
		{
			AmazonIAPManager.itemDataRequestFailedEvent();
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00012BC0 File Offset: 0x00010DC0
	public void itemDataRequestFinished(string json)
	{
		if (AmazonIAPManager.itemDataRequestFinishedEvent != null)
		{
			Hashtable hashtable = json.hashtableFromJson();
			ArrayList arrayList = hashtable["unavailableSkus"] as ArrayList;
			ArrayList arrayList2 = hashtable["availableSkus"] as ArrayList;
			AmazonIAPManager.itemDataRequestFinishedEvent(arrayList.ToList<string>(), AmazonItem.fromArrayList(arrayList2));
		}
	}

	// Token: 0x0600001A RID: 26 RVA: 0x000051C2 File Offset: 0x000033C2
	public void purchaseFailed(string reason)
	{
		Debug.Log("IAPManager.purchaseFailed");
		if (AmazonIAPManager.purchaseFailedEvent != null)
		{
			Debug.Log("IAPManager.purchaseFailed2");
			AmazonIAPManager.purchaseFailedEvent(reason);
		}
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000051ED File Offset: 0x000033ED
	public void purchaseSuccessful(string json)
	{
		Debug.Log("IAPManager.purchaseSuccessful");
		if (AmazonIAPManager.purchaseSuccessfulEvent != null)
		{
			Debug.Log("IAPManager.purchaseSuccessful2");
			AmazonIAPManager.purchaseSuccessfulEvent(new AmazonReceipt(json.hashtableFromJson()));
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00005222 File Offset: 0x00003422
	public void purchaseUpdatesRequestFailed(string empty)
	{
		Debug.Log("IAPManager.purchaseUpdatesRequestFailed");
		if (AmazonIAPManager.purchaseUpdatesRequestFailedEvent != null)
		{
			Debug.Log("IAPManager.purchaseUpdatesRequestFailed2");
			AmazonIAPManager.purchaseUpdatesRequestFailedEvent();
		}
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00012C18 File Offset: 0x00010E18
	public void purchaseUpdatesRequestSuccessful(string json)
	{
		Debug.Log("IAPManager.purchaseUpdatesRequestSuccessful");
		if (AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent != null)
		{
			Hashtable hashtable = json.hashtableFromJson();
			ArrayList arrayList = hashtable["revokedSkus"] as ArrayList;
			ArrayList arrayList2 = hashtable["receipts"] as ArrayList;
			AmazonIAPManager.purchaseUpdatesRequestSuccessfulEvent(arrayList.ToList<string>(), AmazonReceipt.fromArrayList(arrayList2));
		}
	}

	// Token: 0x0600001E RID: 30 RVA: 0x0000524C File Offset: 0x0000344C
	public void onSdkAvailable(string param)
	{
		if (AmazonIAPManager.onSdkAvailableEvent != null)
		{
			AmazonIAPManager.onSdkAvailableEvent(param == "1");
		}
	}

	// Token: 0x0600001F RID: 31 RVA: 0x0000526D File Offset: 0x0000346D
	public void onGetUserIdResponse(string param)
	{
		if (AmazonIAPManager.onGetUserIdResponseEvent != null)
		{
			AmazonIAPManager.onGetUserIdResponseEvent(param);
		}
	}
}
