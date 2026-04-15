using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000135 RID: 309
[MenuItem(Path = "Events/Drift Lights Message")]
public class SequenceEvent_DriftLightsMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000636 RID: 1590 RVA: 0x000304A4 File Offset: 0x0002E6A4
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget driftLightsMessageTarget = new SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget(target as string);
		if (driftLightsMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftLightsMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x040006B0 RID: 1712
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x040006B1 RID: 1713
	[Variable(ExpectedType = typeof(SequenceEvent_DriftLightsMessage.DriftLightsMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x02000136 RID: 310
	public class DriftLightsMessageTarget
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x000070DC File Offset: 0x000052DC
		public DriftLightsMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00007101 File Offset: 0x00005301
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x040006B2 RID: 1714
		public string _message = string.Empty;

		// Token: 0x040006B3 RID: 1715
		private string _eventName = "OnMessage";
	}
}
