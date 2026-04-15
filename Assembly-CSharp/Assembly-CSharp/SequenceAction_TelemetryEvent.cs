using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EB RID: 235
[MenuItem(Path = "Actions/Telemetry Event")]
public class SequenceAction_TelemetryEvent : EB.Sequence.Runtime.Action
{
	// Token: 0x06000569 RID: 1385 RVA: 0x0002D5CC File Offset: 0x0002B7CC
	[Entry]
	public void Record()
	{
		string text = this.name;
		if (!string.IsNullOrEmpty(this.category))
		{
			text = this.category + "/" + this.name;
		}
		Telemetry.Event(text, this.value, null);
		if (this.flush)
		{
			Telemetry.Flush();
		}
	}

	// Token: 0x04000582 RID: 1410
	[Property]
	public string name = string.Empty;

	// Token: 0x04000583 RID: 1411
	[Property]
	public string category = "tut";

	// Token: 0x04000584 RID: 1412
	[Property]
	public int value = 1;

	// Token: 0x04000585 RID: 1413
	[Property]
	public bool flush = true;
}
