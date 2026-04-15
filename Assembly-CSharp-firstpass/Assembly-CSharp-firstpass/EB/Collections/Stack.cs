using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000062 RID: 98
	public class Stack<T> : List<T>
	{
		// Token: 0x060003AB RID: 939 RVA: 0x0000790E File Offset: 0x00005B0E
		public void Push(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00007920 File Offset: 0x00005B20
		public T Peek()
		{
			return this[this.Count - 1];
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001FCB4 File Offset: 0x0001DEB4
		public T Pop()
		{
			T t = this[this.Count - 1];
			this.RemoveAt(this.Count - 1);
			return t;
		}
	}
}
