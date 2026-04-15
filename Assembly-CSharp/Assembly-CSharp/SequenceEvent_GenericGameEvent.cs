using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000139 RID: 313
[MenuItem(Path = "Events/Generic Game Event")]
public class SequenceEvent_GenericGameEvent : EB.Sequence.Runtime.Event
{
	// Token: 0x0600063E RID: 1598 RVA: 0x00030524 File Offset: 0x0002E724
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_GenericGameEvent.GenericGameEventTarget genericGameEventTarget = (SequenceEvent_GenericGameEvent.GenericGameEventTarget)target;
		if (genericGameEventTarget._eventName == this.eventName)
		{
			this.eventObject.Value = genericGameEventTarget;
			return true;
		}
		return false;
	}

	// Token: 0x040006B8 RID: 1720
	[Property]
	public string eventName = string.Empty;

	// Token: 0x040006B9 RID: 1721
	[Variable(ExpectedType = typeof(SequenceEvent_GenericGameEvent.GenericGameEventTarget), Direction = Direction.Out)]
	public Variable eventObject = Variable.Null;

	// Token: 0x0200013A RID: 314
	public class GenericGameEventTarget
	{
		// Token: 0x0600063F RID: 1599 RVA: 0x00007167 File Offset: 0x00005367
		public GenericGameEventTarget(string eventName, object eventObject)
		{
			this._eventName = eventName;
			this._eventObject = eventObject;
		}

		// Token: 0x040006BA RID: 1722
		public string _eventName = string.Empty;

		// Token: 0x040006BB RID: 1723
		public object _eventObject;
	}
}
