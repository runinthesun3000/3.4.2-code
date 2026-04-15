using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010E RID: 270
[MenuItem(Path = "Conditions/Boolean Evaluation")]
public class SequenceCondition_BooleanEvaluation : Condition
{
	// Token: 0x0600079B RID: 1947 RVA: 0x0002F59C File Offset: 0x0002D79C
	public override void Init()
	{
		base.Init();
		this.Triggers = new Trigger[this.Input.Length];
		for (int i = 0; i < this.Triggers.Length; i++)
		{
			this.Triggers[i] = new Trigger();
		}
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x0002F5E8 File Offset: 0x0002D7E8
	public void EvaluationExpression(string eval, Trigger trigger)
	{
		if (eval.Length == 0)
		{
			return;
		}
		string text = eval;
		for (int i = 0; i < this.Input.Length; i++)
		{
			Variable variable = this.Input[i] ?? Variable.Null;
			object value = variable.Value;
			if (value != null)
			{
				text = text.Replace(Node.kAlphabet.Substring(i, 1), value.ToString());
			}
		}
		bool flag = BooleanEvaluator.Evaluate(text);
		Debug.Log("SequenceCondition_BooleanEvaluation Result:" + flag, new object[0]);
		Debug.Log("SequenceCondition_BooleanEvaluation Evaluation:" + text, new object[0]);
		if (flag && trigger != null)
		{
			trigger.Invoke();
		}
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x0002F6A4 File Offset: 0x0002D8A4
	public override bool Update()
	{
		for (int i = 0; i < this.Evaluations.Length; i++)
		{
			this.EvaluationExpression(this.Evaluations[i], this.Triggers[i]);
		}
		return false;
	}

	// Token: 0x0400053D RID: 1341
	[Property]
	public int Inputs;

	// Token: 0x0400053E RID: 1342
	[Property]
	public string[] Evaluations = new string[0];

	// Token: 0x0400053F RID: 1343
	[Variable(ExpectedType = typeof(float), Show = false)]
	public Variable[] Input = new Variable[0];

	// Token: 0x04000540 RID: 1344
	[Trigger(Show = false)]
	public Trigger[] Triggers = new Trigger[0];
}
