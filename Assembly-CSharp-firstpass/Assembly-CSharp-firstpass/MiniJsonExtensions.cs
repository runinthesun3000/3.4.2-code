using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000213 RID: 531
public static class MiniJsonExtensions
{
	// Token: 0x06000E17 RID: 3607 RVA: 0x0000DC16 File Offset: 0x0000BE16
	public static string toJson(this Hashtable obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0000DC16 File Offset: 0x0000BE16
	public static string toJson(this Dictionary<string, string> obj)
	{
		return MiniJSON.jsonEncode(obj);
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0000DC1E File Offset: 0x0000BE1E
	public static ArrayList arrayListFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as ArrayList;
	}

	// Token: 0x06000E1A RID: 3610 RVA: 0x0000DC2B File Offset: 0x0000BE2B
	public static Hashtable hashtableFromJson(this string json)
	{
		return MiniJSON.jsonDecode(json) as Hashtable;
	}
}
