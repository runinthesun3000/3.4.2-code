using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000005 RID: 5
public class AmazonItem
{
	// Token: 0x06000021 RID: 33 RVA: 0x00012CE4 File Offset: 0x00010EE4
	public AmazonItem(Hashtable ht)
	{
		this.description = ht["description"].ToString();
		this.type = ht["type"].ToString();
		this.price = ht["price"].ToString();
		this.sku = ht["sku"].ToString();
		this.smallIconUrl = ht["smallIconUrl"].ToString();
		this.title = ht["title"].ToString();
	}

	// Token: 0x06000022 RID: 34 RVA: 0x00012D7C File Offset: 0x00010F7C
	public static List<AmazonItem> fromArrayList(ArrayList array)
	{
		List<AmazonItem> list = new List<AmazonItem>();
		foreach (object obj in array)
		{
			Hashtable hashtable = (Hashtable)obj;
			list.Add(new AmazonItem(hashtable));
		}
		return list;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x00005284 File Offset: 0x00003484
	public override string ToString()
	{
		return string.Format("<AmazonItem> type: {0}, sku: {1}, price: {2}, title: {3}, description: {4}", new object[] { this.type, this.sku, this.price, this.title, this.description });
	}

	// Token: 0x0400000D RID: 13
	public string description;

	// Token: 0x0400000E RID: 14
	public string type;

	// Token: 0x0400000F RID: 15
	public string price;

	// Token: 0x04000010 RID: 16
	public string sku;

	// Token: 0x04000011 RID: 17
	public string smallIconUrl;

	// Token: 0x04000012 RID: 18
	public string title;
}
