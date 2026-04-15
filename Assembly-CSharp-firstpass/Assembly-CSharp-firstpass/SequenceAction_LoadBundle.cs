using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x02000101 RID: 257
[MenuItem(Path = "Actions/Load Bundle")]
public class SequenceAction_LoadBundle : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000772 RID: 1906 RVA: 0x00009BE7 File Offset: 0x00007DE7
	[Entry]
	public void Load()
	{
		Assets.LoadBundle(this.BundleName);
		this.Activate();
	}

	// Token: 0x06000773 RID: 1907 RVA: 0x00009BFC File Offset: 0x00007DFC
	public override bool Update()
	{
		if (!Assets.IsBundleLoaded(this.BundleName))
		{
			return true;
		}
		this.Finished.Invoke();
		return false;
	}

	// Token: 0x040004FF RID: 1279
	[Property]
	public string BundleName = string.Empty;

	// Token: 0x04000500 RID: 1280
	[Trigger]
	public Trigger Finished = new Trigger();
}
