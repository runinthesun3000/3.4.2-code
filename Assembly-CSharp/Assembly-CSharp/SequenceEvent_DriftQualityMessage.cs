using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000137 RID: 311
[MenuItem(Path = "Events/Drift Quality Message")]
public class SequenceEvent_DriftQualityMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x0600063A RID: 1594 RVA: 0x000304E4 File Offset: 0x0002E6E4
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget driftQualityMessageTarget = new SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget(target as string);
		if (driftQualityMessageTarget.EventName == "OnMessage")
		{
			this.Message.Value = driftQualityMessageTarget;
			return true;
		}
		return false;
	}

	// Token: 0x040006B4 RID: 1716
	private const string EVENT_NAME = "OnMessage";

	// Token: 0x040006B5 RID: 1717
	[Variable(ExpectedType = typeof(SequenceEvent_DriftQualityMessage.DriftQualityMessageTarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x02000138 RID: 312
	public class DriftQualityMessageTarget
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0000711C File Offset: 0x0000531C
		public DriftQualityMessageTarget(string message)
		{
			this._message = message;
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00007141 File Offset: 0x00005341
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x040006B6 RID: 1718
		public string _message = string.Empty;

		// Token: 0x040006B7 RID: 1719
		private string _eventName = "OnMessage";
	}
}
