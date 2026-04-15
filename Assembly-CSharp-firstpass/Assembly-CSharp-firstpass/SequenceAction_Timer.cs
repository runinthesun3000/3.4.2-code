using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010D RID: 269
[MenuItem(Path = "Actions/Timer")]
public class SequenceAction_Timer : EB.Sequence.Runtime.Action
{
	// Token: 0x06000794 RID: 1940 RVA: 0x00009EB8 File Offset: 0x000080B8
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
		this._pause = false;
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x00009EE0 File Offset: 0x000080E0
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x00009EE9 File Offset: 0x000080E9
	[Entry]
	public void Pause()
	{
		this._pause = true;
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x00009EF2 File Offset: 0x000080F2
	[Entry]
	public void Continue()
	{
		this._running = true;
		this._pause = false;
		this.Activate();
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x00009F09 File Offset: 0x00008109
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0002F51C File Offset: 0x0002D71C
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		if (this._pause)
		{
			return true;
		}
		this._remaining -= Time.deltaTime;
		this.RemainingTime.Value = this._remaining;
		if (this._remaining > 0f)
		{
			return true;
		}
		this.OnTimer.Invoke();
		if (this.OneShot)
		{
			return false;
		}
		this.Start();
		return true;
	}

	// Token: 0x04000536 RID: 1334
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x04000537 RID: 1335
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x04000538 RID: 1336
	[Property]
	public bool OneShot;

	// Token: 0x04000539 RID: 1337
	private float _remaining;

	// Token: 0x0400053A RID: 1338
	private bool _running;

	// Token: 0x0400053B RID: 1339
	private bool _pause;

	// Token: 0x0400053C RID: 1340
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
