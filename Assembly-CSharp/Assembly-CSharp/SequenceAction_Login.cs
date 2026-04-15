using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x020000C0 RID: 192
[MenuItem(Path = "Actions/Login")]
public class SequenceAction_Login : EB.Sequence.Runtime.Action
{
	// Token: 0x060004F8 RID: 1272 RVA: 0x0000590C File Offset: 0x00003B0C
	[Entry]
	public void Login()
	{
		this.Activate();
		if (Hub.Instance.State == HubState.Idle)
		{
			Setup.Instance.Login(false);
		}
	}

	// Token: 0x060004F9 RID: 1273 RVA: 0x0000592F File Offset: 0x00003B2F
	public override bool Update()
	{
		if (Hub.Instance.State == HubState.Connected)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x040004F5 RID: 1269
	[Property]
	public bool Silent = true;

	// Token: 0x040004F6 RID: 1270
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
