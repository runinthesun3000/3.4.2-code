using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000006 RID: 6
public class AmazonReceipt
{
	// Token: 0x06000024 RID: 36 RVA: 0x00012DE8 File Offset: 0x00010FE8
	public AmazonReceipt(Hashtable ht)
	{
		this.type = ht["type"].ToString();
		this.token = ht["token"].ToString();
		this.sku = ht["sku"].ToString();
		if (ht.ContainsKey("subscriptionStartDate"))
		{
			this.subscriptionStartDate = ht["subscriptionStartDate"].ToString();
		}
		if (ht.ContainsKey("subscriptionEndDate"))
		{
			this.subscriptionStartDate = ht["subscriptionEndDate"].ToString();
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00012E8C File Offset: 0x0001108C
	public static List<AmazonReceipt> fromArrayList(ArrayList array)
	{
		List<AmazonReceipt> list = new List<AmazonReceipt>();
		foreach (object obj in array)
		{
			Hashtable hashtable = (Hashtable)obj;
			list.Add(new AmazonReceipt(hashtable));
		}
		return list;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x000052C3 File Offset: 0x000034C3
	public override string ToString()
	{
		return string.Format("<AmazonReceipt> type: {0}, token: {1}, sku: {2}", this.type, this.token, this.sku);
	}

	// Token: 0x04000013 RID: 19
	public string type;

	// Token: 0x04000014 RID: 20
	public string token;

	// Token: 0x04000015 RID: 21
	public string sku;

	// Token: 0x04000016 RID: 22
	public string subscriptionStartDate;

	// Token: 0x04000017 RID: 23
	public string subscriptionEndDate;
}
