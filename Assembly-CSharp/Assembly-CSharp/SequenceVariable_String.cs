using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014F RID: 335
[MenuItem(Path = "Variables/String", VariableType = typeof(string))]
public class SequenceVariable_String : Variable
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x06000672 RID: 1650 RVA: 0x0000733C File Offset: 0x0000553C
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000673 RID: 1651 RVA: 0x0000734C File Offset: 0x0000554C
	// (set) Token: 0x06000674 RID: 1652 RVA: 0x00007376 File Offset: 0x00005576
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return VariableManager.Instance.GetString(this.Name, this.IntialValue);
			}
			return this._value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (string)value);
			}
			else
			{
				this._value = (string)value;
				base.ValueChanged();
			}
		}
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x000307A4 File Offset: 0x0002E9A4
	public override void Init()
	{
		this._value = this.IntialValue;
		base.Init();
		if (this.IsGlobal)
		{
			Debug.Log(base.Parent.name, new object[0]);
			Debug.Log("Name: " + this.Name, new object[0]);
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x000073B0 File Offset: 0x000055B0
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x040006D0 RID: 1744
	[Property]
	public string IntialValue = string.Empty;

	// Token: 0x040006D1 RID: 1745
	[Property]
	public string Name = string.Empty;

	// Token: 0x040006D2 RID: 1746
	private string _value;
}
