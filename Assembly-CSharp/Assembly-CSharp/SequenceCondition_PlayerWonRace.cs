using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200012B RID: 299
[MenuItem(Path = "Conditions/Player Won Race")]
public class SequenceCondition_PlayerWonRace : Condition
{
	// Token: 0x06000615 RID: 1557 RVA: 0x0002FB8C File Offset: 0x0002DD8C
	public override bool Update()
	{
		if (RaceManager.Instance.HasPlayerWon())
		{
			this.PlayerWon.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		else
		{
			this.PlayerLost.Invoke();
			if (this._onlyTriggerOnce)
			{
				this.AutoCheck = false;
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000674 RID: 1652
	[Property]
	public bool _onlyTriggerOnce;

	// Token: 0x04000675 RID: 1653
	[Trigger(EditorName = "Player Won")]
	public Trigger PlayerWon = new Trigger();

	// Token: 0x04000676 RID: 1654
	[Trigger(EditorName = "Player Lost")]
	public Trigger PlayerLost = new Trigger();
}
