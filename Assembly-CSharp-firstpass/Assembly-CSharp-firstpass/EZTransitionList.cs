using System;

// Token: 0x0200000B RID: 11
[Serializable]
public class EZTransitionList
{
	// Token: 0x06000045 RID: 69 RVA: 0x0000540C File Offset: 0x0000360C
	public EZTransitionList(EZTransition[] l)
	{
		this.list = l;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00005427 File Offset: 0x00003627
	public EZTransitionList()
	{
		this.list = new EZTransition[0];
	}

	// Token: 0x06000047 RID: 71 RVA: 0x000133B8 File Offset: 0x000115B8
	public void Clone(int source, bool force)
	{
		if (source >= this.list.Length)
		{
			return;
		}
		EZTransition eztransition = this.list[source];
		if (!force && eztransition.animationTypes.Length < 1)
		{
			return;
		}
		for (int i = 0; i < this.list.Length; i++)
		{
			if (i != source && (force || !this.list[i].initialized))
			{
				this.list[i].Copy(eztransition);
			}
		}
	}

	// Token: 0x06000048 RID: 72 RVA: 0x00005447 File Offset: 0x00003647
	public void CloneAsNeeded(int source)
	{
		this.Clone(source, false);
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00005451 File Offset: 0x00003651
	public void CloneAll(int source)
	{
		this.Clone(source, true);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00013438 File Offset: 0x00011638
	public void MarkAllInitialized()
	{
		for (int i = 0; i < this.list.Length; i++)
		{
			this.list[i].initialized = true;
		}
	}

	// Token: 0x0600004B RID: 75 RVA: 0x0001346C File Offset: 0x0001166C
	public string[] GetTransitionNames()
	{
		if (this.list == null)
		{
			return null;
		}
		string[] array = new string[this.list.Length];
		for (int i = 0; i < this.list.Length; i++)
		{
			array[i] = this.list[i].name;
		}
		return array;
	}

	// Token: 0x0600004C RID: 76 RVA: 0x0000545B File Offset: 0x0000365B
	public void CopyTo(EZTransitionList target)
	{
		this.CopyTo(target, false);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000134C0 File Offset: 0x000116C0
	public void CopyTo(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		int num = 0;
		while (num < this.list.Length && num < target.list.Length)
		{
			if (target.list[num] != null)
			{
				target.list[num].Copy(this.list[num]);
				if (copyInit)
				{
					target.list[num].initialized = this.list[num].initialized;
				}
			}
			num++;
		}
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00005465 File Offset: 0x00003665
	public void CopyToNew(EZTransitionList target)
	{
		this.CopyToNew(target, false);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00013550 File Offset: 0x00011750
	public void CopyToNew(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		target.list = new EZTransition[this.list.Length];
		for (int i = 0; i < target.list.Length; i++)
		{
			target.list[i] = new EZTransition(this.list[i].name);
		}
		this.CopyTo(target, copyInit);
	}

	// Token: 0x04000023 RID: 35
	public EZTransition[] list = new EZTransition[0];
}
