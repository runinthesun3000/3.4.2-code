using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000112 RID: 274
[MenuItem(Path = "Conditions/Switch")]
public class SequenceCondition_Switch : Condition
{
	// Token: 0x060007A5 RID: 1957 RVA: 0x0002F988 File Offset: 0x0002DB88
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.TestValues.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x060007A6 RID: 1958 RVA: 0x0002F9D4 File Offset: 0x0002DBD4
	public override bool Update()
	{
		string text = this.Value.Value.ToString();
		for (int i = 0; i < this.TestValues.Length; i++)
		{
			if (this.TestValues[i] == text)
			{
				this.Triggers[i].Invoke();
				return false;
			}
		}
		this.Default.Invoke();
		return false;
	}

	// Token: 0x04000553 RID: 1363
	[Variable(ExpectedType = typeof(object))]
	public Variable Value = Variable.Null;

	// Token: 0x04000554 RID: 1364
	[Property]
	public string[] TestValues = new string[0];

	// Token: 0x04000555 RID: 1365
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];

	// Token: 0x04000556 RID: 1366
	[Trigger(EditorName = "Default")]
	public Trigger Default = new Trigger();
}
