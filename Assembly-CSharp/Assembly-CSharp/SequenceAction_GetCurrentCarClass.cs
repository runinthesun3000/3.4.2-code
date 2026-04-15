using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000A9 RID: 169
[MenuItem(Path = "Actions/Get Current Car Class")]
public class SequenceAction_GetCurrentCarClass : EB.Sequence.Runtime.Action
{
	// Token: 0x06000481 RID: 1153 RVA: 0x00028E34 File Offset: 0x00027034
	[Entry]
	public void In()
	{
		CarDB.Recipe recipe = Profile.Instance.Recipe;
		this.CarClass.Value = (float)recipe.CarClass;
		this.Out.Invoke();
	}

	// Token: 0x0400049F RID: 1183
	[Variable]
	public Variable CarClass = new Variable();

	// Token: 0x040004A0 RID: 1184
	[Trigger]
	public Trigger Out = new Trigger();
}
