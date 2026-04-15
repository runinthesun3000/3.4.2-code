using System;
using System.Collections;

namespace EB.Collections
{
	// Token: 0x02000063 RID: 99
	public class CircularBuffer : IEnumerable
	{
		// Token: 0x060003AE RID: 942 RVA: 0x00007930 File Offset: 0x00005B30
		public CircularBuffer(int size)
		{
			this._buffer = new object[size];
		}

		// Token: 0x060003AF RID: 943 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
		public void Clear()
		{
			this._head = (this._tail = 0);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00007944 File Offset: 0x00005B44
		public int Count
		{
			get
			{
				return (this._tail + this._buffer.Length - this._head) % this._buffer.Length;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x0001FD00 File Offset: 0x0001DF00
		public object[] ToArray()
		{
			object[] array = new object[this.Count];
			for (int i = 0; i < array.Length; i++)
			{
				int num = (this._head + i) % this._buffer.Length;
				array[i] = this._buffer[num];
			}
			return array;
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x0001FD4C File Offset: 0x0001DF4C
		public void Push(object obj)
		{
			this._buffer[this._tail] = obj;
			this._tail = (this._tail + 1) % this._buffer.Length;
			if (this._tail == this._head)
			{
				this._head = (this._head + 1) % this._buffer.Length;
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0001FDA8 File Offset: 0x0001DFA8
		public IEnumerator GetEnumerator()
		{
			for (int i = this._head; i != this._tail; i = (i + 1) % this._buffer.Length)
			{
				yield return this._buffer[i];
			}
			yield break;
		}

		// Token: 0x04000283 RID: 643
		private object[] _buffer;

		// Token: 0x04000284 RID: 644
		private int _head;

		// Token: 0x04000285 RID: 645
		private int _tail;
	}
}
