using System;
using UnityEngine;

namespace EB
{
	// Token: 0x0200009A RID: 154
	public static class SafeAction
	{
		// Token: 0x060004FB RID: 1275 RVA: 0x00024B14 File Offset: 0x00022D14
		public static Action Wrap(MonoBehaviour b, Action cb)
		{
			return delegate
			{
				if (b != null)
				{
					cb();
				}
			};
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00024B44 File Offset: 0x00022D44
		public static Action<T> Wrap<T>(MonoBehaviour b, Action<T> cb)
		{
			return delegate(T obj)
			{
				if (b != null)
				{
					cb(obj);
				}
			};
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00024B74 File Offset: 0x00022D74
		public static Action<T, U> Wrap<T, U>(MonoBehaviour b, Action<T, U> cb)
		{
			return delegate(T obj1, U obj2)
			{
				if (b != null)
				{
					cb(obj1, obj2);
				}
			};
		}
	}
}
