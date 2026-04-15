using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000073 RID: 115
	public class Deferred : IDisposable
	{
		// Token: 0x06000413 RID: 1043 RVA: 0x00007BEA File Offset: 0x00005DEA
		public Deferred(int capacity)
		{
			this._list = new ArrayList(capacity);
			this._copy = new ArrayList(capacity);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00020564 File Offset: 0x0001E764
		public void Defer(Delegate callback, params object[] args)
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Add(new Deferred.Info
				{
					Callback = callback,
					Args = args
				});
			}
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x000205C4 File Offset: 0x0001E7C4
		public void Dispose()
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Clear();
			}
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00020608 File Offset: 0x0001E808
		public void Dispatch()
		{
			ArrayList list = this._list;
			lock (list)
			{
				if (this._list.Count == 0)
				{
					return;
				}
				this._copy.Clear();
				foreach (object obj in this._list)
				{
					this._copy.Add(obj);
				}
				this._list.Clear();
			}
			foreach (object obj2 in this._copy)
			{
				Deferred.Info info = (Deferred.Info)obj2;
				info.Callback.DynamicInvoke(info.Args);
			}
			this._copy.Clear();
		}

		// Token: 0x040002B0 RID: 688
		private ArrayList _list;

		// Token: 0x040002B1 RID: 689
		private ArrayList _copy;

		// Token: 0x02000074 RID: 116
		private struct Info
		{
			// Token: 0x040002B2 RID: 690
			public Delegate Callback;

			// Token: 0x040002B3 RID: 691
			public object[] Args;
		}
	}
}
