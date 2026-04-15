using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace EB
{
	// Token: 0x0200004C RID: 76
	public static class ArrayUtils
	{
		// Token: 0x060002AA RID: 682 RVA: 0x0001BE30 File Offset: 0x0001A030
		public static string Join(object list, char separator)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			IEnumerator enumerator = AOT.GetEnumerator(list);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					if (obj != null)
					{
						if (flag)
						{
							stringBuilder.Append(separator);
						}
						stringBuilder.Append(obj.ToString());
						flag = true;
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0001BE94 File Offset: 0x0001A094
		public static List<T> Map<O, T>(List<O> list, Function<T, O> pred) where T : class
		{
			List<T> list2 = new List<T>(list.Count);
			foreach (O o in list)
			{
				T t = pred(o);
				if (t != null)
				{
					list2.Add(t);
				}
			}
			return list2;
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0001BF0C File Offset: 0x0001A10C
		public static List<T> ToList<T>(object array)
		{
			List<T> list = new List<T>();
			IEnumerator enumerator = AOT.GetEnumerator(array);
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					list.Add((T)((object)obj));
				}
			}
			return list;
		}
	}
}
