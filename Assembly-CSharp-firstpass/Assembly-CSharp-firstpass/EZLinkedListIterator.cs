using System;

// Token: 0x02000008 RID: 8
public class EZLinkedListIterator<T> where T : IEZLinkedListItem<T>
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600002C RID: 44 RVA: 0x000052E1 File Offset: 0x000034E1
	// (set) Token: 0x0600002D RID: 45 RVA: 0x000052E9 File Offset: 0x000034E9
	public T Current
	{
		get
		{
			return this.cur;
		}
		set
		{
			this.cur = value;
		}
	}

	// Token: 0x0600002E RID: 46 RVA: 0x000052F2 File Offset: 0x000034F2
	public bool Begin(EZLinkedList<T> l)
	{
		this.list = l;
		this.cur = l.Head;
		return this.cur == null;
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00005315 File Offset: 0x00003515
	public void End()
	{
		this.list.End(this);
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000030 RID: 48 RVA: 0x00005323 File Offset: 0x00003523
	public bool Done
	{
		get
		{
			return this.cur == null;
		}
	}

	// Token: 0x06000031 RID: 49 RVA: 0x00012EF8 File Offset: 0x000110F8
	public bool Next()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		if (this.cur == null)
		{
			this.list.End(this);
			return false;
		}
		return true;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00005333 File Offset: 0x00003533
	public bool NextNoRemove()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		return this.cur != null;
	}

	// Token: 0x04000018 RID: 24
	protected T cur;

	// Token: 0x04000019 RID: 25
	protected EZLinkedList<T> list;
}
