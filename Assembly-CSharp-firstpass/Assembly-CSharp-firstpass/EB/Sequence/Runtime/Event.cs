using System;
using System.Collections;
using UnityEngine;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000126 RID: 294
	public abstract class Event : Operation
	{
		// Token: 0x060007F3 RID: 2035 RVA: 0x000071A6 File Offset: 0x000053A6
		public virtual bool CheckActivate(GameObject instigator, object target)
		{
			return true;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0000A467 File Offset: 0x00008667
		public override bool Update()
		{
			this.Out.Invoke();
			return false;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002FCC8 File Offset: 0x0002DEC8
		public override void Init()
		{
			base.Init();
			EventList eventList = (EventList)Event._active[base.GetType()];
			if (eventList == null)
			{
				eventList = new EventList();
				Event._active[base.GetType()] = eventList;
			}
			eventList.Add(this);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002FD18 File Offset: 0x0002DF18
		public override void Dispose()
		{
			EventList eventList = (EventList)Event._active[base.GetType()];
			eventList.Remove(this);
			base.Dispose();
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002FD48 File Offset: 0x0002DF48
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EventList eventList = (EventList)Event._active[eventType];
			if (eventList == null)
			{
				return;
			}
			eventList.Check();
			foreach (object obj in eventList)
			{
				Event @event = (Event)obj;
				if (@event.CheckActivate(instigator, target))
				{
					@event.Activate();
					if (!@event.AllowPropagation)
					{
						break;
					}
				}
			}
		}

		// Token: 0x04000579 RID: 1401
		private static Hashtable _active = new Hashtable();

		// Token: 0x0400057A RID: 1402
		[Property]
		public int Priority;

		// Token: 0x0400057B RID: 1403
		[Property]
		public bool AllowPropagation = true;

		// Token: 0x0400057C RID: 1404
		[Trigger]
		public Trigger Out = new Trigger();
	}
}
