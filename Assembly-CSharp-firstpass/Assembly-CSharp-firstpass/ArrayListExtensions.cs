using System;
using System.Collections;
using System.Collections.Generic;

// Token: 0x02000004 RID: 4
public static class ArrayListExtensions
{
	// Token: 0x06000020 RID: 32 RVA: 0x00012C78 File Offset: 0x00010E78
	public static List<T> ToList<T>(this ArrayList arrayList)
	{
		List<T> list = new List<T>(arrayList.Count);
		foreach (object obj in arrayList)
		{
			T t = (T)((object)obj);
			list.Add(t);
		}
		return list;
	}
}
