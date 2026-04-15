using System;

// Token: 0x02000007 RID: 7
public interface IEZLinkedListItem<T>
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000027 RID: 39
	// (set) Token: 0x06000028 RID: 40
	T prev { get; set; }

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000029 RID: 41
	// (set) Token: 0x0600002A RID: 42
	T next { get; set; }
}
