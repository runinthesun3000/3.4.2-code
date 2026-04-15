using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200010A RID: 266
[MenuItem(Path = "Conditions/Gate")]
public class SequenceCondition_Gate : Condition
{
	// Token: 0x060005C9 RID: 1481 RVA: 0x0000684E File Offset: 0x00004A4E
	[Entry]
	public void Open()
	{
		this._isOpen = true;
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00006857 File Offset: 0x00004A57
	[Entry]
	public void Close()
	{
		this._isOpen = false;
	}

	// Token: 0x060005CB RID: 1483 RVA: 0x00006860 File Offset: 0x00004A60
	public override void Init()
	{
		if (this.StartOpen)
		{
			this._isOpen = true;
		}
		base.Init();
	}

	// Token: 0x060005CC RID: 1484 RVA: 0x0000687A File Offset: 0x00004A7A
	public override bool Update()
	{
		if (this._isOpen)
		{
			this.Out.Invoke();
			if (this.CloseImmediate)
			{
				this._isOpen = false;
			}
		}
		return false;
	}

	// Token: 0x040005F9 RID: 1529
	[Property]
	public bool StartOpen;

	// Token: 0x040005FA RID: 1530
	[Property]
	public bool CloseImmediate;

	// Token: 0x040005FB RID: 1531
	private bool _isOpen;

	// Token: 0x040005FC RID: 1532
	[Trigger]
	public Trigger Out = new Trigger();
}
