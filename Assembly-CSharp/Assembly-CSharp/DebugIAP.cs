using System;
using System.Collections.Generic;
using EB;
using EB.IAP;
using UnityEngine;

// Token: 0x02000082 RID: 130
public class DebugIAP : MonoBehaviour
{
	// Token: 0x060003D5 RID: 981 RVA: 0x00004B92 File Offset: 0x00002D92
	private void OnEnumerate()
	{
		global::UnityEngine.Debug.Log("OnEnumerate");
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x00004B9E File Offset: 0x00002D9E
	private void OnPurchaseFailed(string obj)
	{
		global::UnityEngine.Debug.Log("OnPurchaseFailed");
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x00004BAA File Offset: 0x00002DAA
	private void OnVerify(Transaction obj)
	{
		global::UnityEngine.Debug.Log("OnVerify");
		this._manager.Complete(obj);
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0002216C File Offset: 0x0002036C
	private void Start()
	{
		Config config = new Config();
		config.PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtNxlanMbtucmtn1tkDPDbiZjMv8T0hzaoKMQ31mUFUi4FVKybl3ha6n/kycyi7dUQkZPaRzZ9PT65YB9PiscLU28pqCtY0HO95EUXWlNEkZNWH54L/38k3G8kr/C7A7VaALhzEgUn3YsjhEXBB3z2gtOauQKXs6+A7n52r1+xegkIFpfkvTN4lk4Yk1ISask9pycnTf8T62EjTyUUuYvr6pcQWH+sjJzfXCAAgOd/mOsavvm3pOVmxmaXWvQ11kG8G6YVnRZLv1KPtbmGBVEjZCB4Nm4B7atdfwfI0eljprxCiwL1bhTon5qgCVmwtnOM7Y56Xb9ogahHQxEYocRowIDAQAB";
		config.OnEnumerate = new global::EB.Action(this.OnEnumerate);
		Config config2 = config;
		config2.OnPurchaseFailed = (global::EB.Action<string>)Delegate.Combine(config2.OnPurchaseFailed, new global::EB.Action<string>(this.OnPurchaseFailed));
		Config config3 = config;
		config3.Verify = (global::EB.Action<Transaction>)Delegate.Combine(config3.Verify, new global::EB.Action<Transaction>(this.OnVerify));
		this._manager = new Manager(config);
		Item item = new Item();
		item.cost = 299f;
		item.productId = "com.kabam.fast.299";
		item.type = ItemType.Consumable;
		this._items.Add(item);
		this._manager.Enumerate(this._items);
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x0002222C File Offset: 0x0002042C
	private void OnGUI()
	{
		if (GUILayout.Button("Buy", new GUILayoutOption[]
		{
			GUILayout.Width(300f),
			GUILayout.Height(300f)
		}))
		{
			this._manager.PurchaseItem(this._items[0]);
		}
	}

	// Token: 0x040003C6 RID: 966
	private Manager _manager;

	// Token: 0x040003C7 RID: 967
	private List<Item> _items = new List<Item>();
}
