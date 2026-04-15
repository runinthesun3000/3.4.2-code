using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using EB.Sparx;

// Token: 0x0200009A RID: 154
[MenuItem(Path = "Actions/Change Name")]
public class SequenceAction_ChangeName : EB.Sequence.Runtime.Action
{
	// Token: 0x06000456 RID: 1110 RVA: 0x00028550 File Offset: 0x00026750
	[Entry]
	public void Login()
	{
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
		}
		else
		{
			if (Profile.Instance.NumOfLevelUpPopups == 0)
			{
				this._isReady = true;
			}
			this.Activate();
		}
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x000285A4 File Offset: 0x000267A4
	public override bool Update()
	{
		if (!this._isReady && Profile.Instance.NumOfLevelUpPopups == 0)
		{
			this._isReady = true;
		}
		if (this._isReady && !this._inProgress)
		{
			this._inProgress = true;
			Hub.Instance.LoginManager.ChangeName();
		}
		if (Hub.Instance.LoginManager.LocalUser.HasName)
		{
			this.Out.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x04000470 RID: 1136
	private bool _isReady;

	// Token: 0x04000471 RID: 1137
	private bool _inProgress;

	// Token: 0x04000472 RID: 1138
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
