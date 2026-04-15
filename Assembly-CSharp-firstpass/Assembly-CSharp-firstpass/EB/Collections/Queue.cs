using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000061 RID: 97
	public class Queue<T> : List<T>
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x000078FD File Offset: 0x00005AFD
		public Queue()
		{
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00007905 File Offset: 0x00005B05
		public Queue(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000790E File Offset: 0x00005B0E
		public void Enqueue(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00007917 File Offset: 0x00005B17
		public T Peek()
		{
			return this[0];
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0001FC94 File Offset: 0x0001DE94
		public T Dequeue()
		{
			T t = this[0];
			this.RemoveAt(0);
			return t;
		}
	}
}
