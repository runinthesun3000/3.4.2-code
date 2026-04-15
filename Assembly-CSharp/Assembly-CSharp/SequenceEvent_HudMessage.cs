using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200013B RID: 315
[MenuItem(Path = "Events/Hud Message")]
public class SequenceEvent_HudMessage : EB.Sequence.Runtime.Event
{
	// Token: 0x06000641 RID: 1601 RVA: 0x00030560 File Offset: 0x0002E760
	public override bool CheckActivate(GameObject instigator, object target)
	{
		SequenceEvent_HudMessage.HudMessageSETarget hudMessageSETarget = (SequenceEvent_HudMessage.HudMessageSETarget)target;
		if (hudMessageSETarget.EventName == "OnHudMessage")
		{
			this.Message.Value = hudMessageSETarget;
			return true;
		}
		return false;
	}

	// Token: 0x040006BC RID: 1724
	private const string EVENT_NAME = "OnHudMessage";

	// Token: 0x040006BD RID: 1725
	[Variable(ExpectedType = typeof(SequenceEvent_HudMessage.HudMessageSETarget), Direction = Direction.Out)]
	public Variable Message = Variable.Null;

	// Token: 0x0200013C RID: 316
	public class HudMessageSETarget
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x00030598 File Offset: 0x0002E798
		public HudMessageSETarget(string message, Color color, float duration)
		{
			this._message = message;
			this._color = color;
			this._duration = duration;
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000719B File Offset: 0x0000539B
		public string EventName
		{
			get
			{
				return this._eventName;
			}
		}

		// Token: 0x040006BE RID: 1726
		public string _message = string.Empty;

		// Token: 0x040006BF RID: 1727
		public Color _color = Color.white;

		// Token: 0x040006C0 RID: 1728
		public float _duration = 1f;

		// Token: 0x040006C1 RID: 1729
		private string _eventName = "OnHudMessage";
	}
}
