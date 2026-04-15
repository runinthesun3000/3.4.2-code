using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000279 RID: 633
public class BetterList<T>
{
	// Token: 0x06000FF0 RID: 4080 RVA: 0x0004A0E4 File Offset: 0x000482E4
	public IEnumerator<T> GetEnumerator()
	{
		if (this.buffer != null)
		{
			for (int i = 0; i < this.size; i++)
			{
				yield return this.buffer[i];
			}
		}
		yield break;
	}

	// Token: 0x1700021B RID: 539
	public T this[int i]
	{
		get
		{
			return this.buffer[i];
		}
		set
		{
			this.buffer[i] = value;
		}
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0004A100 File Offset: 0x00048300
	private void AllocateMore()
	{
		T[] array = ((this.buffer == null) ? new T[32] : new T[Mathf.Max(this.buffer.Length << 1, 32)]);
		if (this.buffer != null && this.size > 0)
		{
			this.buffer.CopyTo(array, 0);
		}
		this.buffer = array;
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x0004A168 File Offset: 0x00048368
	private void Trim()
	{
		if (this.size > 0)
		{
			if (this.size < this.buffer.Length)
			{
				T[] array = new T[this.size];
				for (int i = 0; i < this.size; i++)
				{
					array[i] = this.buffer[i];
				}
				this.buffer = array;
			}
		}
		else
		{
			this.buffer = null;
		}
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x0000F431 File Offset: 0x0000D631
	public void Clear()
	{
		this.size = 0;
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x0004A1E0 File Offset: 0x000483E0
	public void Add(T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		this.buffer[this.size++] = item;
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x0000F43A File Offset: 0x0000D63A
	public void Copy(BetterList<T> list)
	{
		this.Copy(list.buffer, list.size);
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x0004A230 File Offset: 0x00048430
	public void Copy(T[] items, int count)
	{
		if (items == null)
		{
			return;
		}
		if (this.buffer == null || this.buffer.Length < this.size + count)
		{
			int num = Mathf.NextPowerOfTwo(this.size + count);
			T[] array = new T[num];
			if (this.buffer != null)
			{
				Array.Copy(this.buffer, array, this.size);
			}
			this.buffer = array;
		}
		Array.Copy(items, 0, this.buffer, this.size, count);
		this.size += count;
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0004A2C0 File Offset: 0x000484C0
	public void Insert(int index, T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		if (index < this.size)
		{
			for (int i = this.size; i > index; i--)
			{
				this.buffer[i] = this.buffer[i - 1];
			}
			this.buffer[index] = item;
			this.size++;
		}
		else
		{
			this.Add(item);
		}
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x0004A358 File Offset: 0x00048558
	public bool Contains(T item)
	{
		if (this.buffer == null)
		{
			return false;
		}
		for (int i = 0; i < this.size; i++)
		{
			if (this.buffer[i].Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x0004A3B0 File Offset: 0x000485B0
	public bool Remove(T item)
	{
		if (this.buffer != null)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.size; i++)
			{
				if (@default.Equals(this.buffer[i], item))
				{
					this.size--;
					this.buffer[i] = default(T);
					for (int j = i; j < this.size; j++)
					{
						this.buffer[j] = this.buffer[j + 1];
					}
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x0004A454 File Offset: 0x00048654
	public void RemoveAt(int index)
	{
		if (this.buffer != null && index < this.size)
		{
			this.size--;
			this.buffer[index] = default(T);
			for (int i = index; i < this.size; i++)
			{
				this.buffer[i] = this.buffer[i + 1];
			}
		}
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x0000F44E File Offset: 0x0000D64E
	public T[] ToArray()
	{
		this.Trim();
		return this.buffer;
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x0004A4CC File Offset: 0x000486CC
	public void Sort(Comparison<T> comparer)
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 1; i < this.size; i++)
			{
				if (comparer(this.buffer[i - 1], this.buffer[i]) > 0)
				{
					T t = this.buffer[i];
					this.buffer[i] = this.buffer[i - 1];
					this.buffer[i - 1] = t;
					flag = true;
				}
			}
		}
	}

	// Token: 0x04000B5D RID: 2909
	public T[] buffer;

	// Token: 0x04000B5E RID: 2910
	public int size;
}
