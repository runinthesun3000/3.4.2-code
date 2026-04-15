using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200011B RID: 283
[MenuItem(Path = "Variables/Number", VariableType = typeof(float))]
public class SequenceVariable_Number : Variable
{
	// Token: 0x170000CB RID: 203
	// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000A1E5 File Offset: 0x000083E5
	public bool IsGlobal
	{
		get
		{
			return !string.IsNullOrEmpty(this.Name);
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060007BE RID: 1982 RVA: 0x0002FB7C File Offset: 0x0002DD7C
	// (set) Token: 0x060007BF RID: 1983 RVA: 0x0002FBDC File Offset: 0x0002DDDC
	public override object Value
	{
		get
		{
			if (this.IsGlobal)
			{
				return (float)VariableManager.Instance.GetNumber(this.Name, (double)this.IntialValue);
			}
			float? value = this._value;
			return (value == null) ? this.IntialValue : value.Value;
		}
		set
		{
			if (this.IsGlobal)
			{
				VariableManager.Instance.SetVariable(this.Name, (float)value);
			}
			else
			{
				this._value = new float?((float)value);
				base.ValueChanged();
			}
		}
	}

	// Token: 0x060007C0 RID: 1984 RVA: 0x0000A1F5 File Offset: 0x000083F5
	public override void Init()
	{
		base.Init();
		if (this.IsGlobal)
		{
			Debug.Log(base.Parent.name, new object[0]);
			VariableManager.Instance.AddNode(this, this.Name);
		}
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x0000A22F File Offset: 0x0000842F
	public override void Dispose()
	{
		if (this.IsGlobal)
		{
			VariableManager.Instance.RmvNode(this, this.Name);
		}
		base.Dispose();
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x0000A253 File Offset: 0x00008453
	[Entry]
	public void Inc()
	{
		this.Value = (float)this.Value + 1f;
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x0000A271 File Offset: 0x00008471
	[Entry]
	public void Dec()
	{
		this.Value = (float)this.Value - 1f;
	}

	// Token: 0x04000567 RID: 1383
	[Property]
	public float IntialValue;

	// Token: 0x04000568 RID: 1384
	[Property]
	public string Name = string.Empty;

	// Token: 0x04000569 RID: 1385
	private float? _value;
}
