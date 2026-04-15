using System;
using System.Collections;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000124 RID: 292
	public class EventList : ArrayList
	{
		// Token: 0x060007EC RID: 2028 RVA: 0x0000A3EF File Offset: 0x000085EF
		public void Add(Event e)
		{
			this._dirty = true;
			base.Add(e);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0000A400 File Offset: 0x00008600
		public void Remove(Event e)
		{
			base.Remove(e);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x0000A409 File Offset: 0x00008609
		public void Check()
		{
			if (this._dirty)
			{
				this._dirty = false;
				base.Sort(EventList._compare);
			}
		}

		// Token: 0x04000577 RID: 1399
		private bool _dirty;

		// Token: 0x04000578 RID: 1400
		private static EventList.EventCompare _compare = new EventList.EventCompare();

		// Token: 0x02000125 RID: 293
		private class EventCompare : IComparer
		{
			// Token: 0x060007F0 RID: 2032 RVA: 0x0000A428 File Offset: 0x00008628
			public int Compare(object e1, object e2)
			{
				return ((Event)e2).Priority - ((Event)e1).Priority;
			}
		}
	}
}
