using System;

// Token: 0x02000009 RID: 9
public class EZLinkedListNode<T> : IEZLinkedListItem<EZLinkedListNode<T>>
{
	// Token: 0x06000033 RID: 51 RVA: 0x0000536D File Offset: 0x0000356D
	public EZLinkedListNode(T v)
	{
		this.val = v;
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000034 RID: 52 RVA: 0x0000537C File Offset: 0x0000357C
	// (set) Token: 0x06000035 RID: 53 RVA: 0x00005384 File Offset: 0x00003584
	public EZLinkedListNode<T> prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000036 RID: 54 RVA: 0x0000538D File Offset: 0x0000358D
	// (set) Token: 0x06000037 RID: 55 RVA: 0x00005395 File Offset: 0x00003595
	public EZLinkedListNode<T> next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x0400001A RID: 26
	public T val;

	// Token: 0x0400001B RID: 27
	private EZLinkedListNode<T> m_prev;

	// Token: 0x0400001C RID: 28
	private EZLinkedListNode<T> m_next;
}
