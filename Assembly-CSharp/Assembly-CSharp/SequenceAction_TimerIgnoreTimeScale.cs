using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000EC RID: 236
[MenuItem(Path = "Actions/Timer Ignore Time Scale")]
public class SequenceAction_TimerIgnoreTimeScale : EB.Sequence.Runtime.Action
{
	// Token: 0x0600056B RID: 1387 RVA: 0x000061A4 File Offset: 0x000043A4
	[Entry]
	public void Start()
	{
		this.Activate();
		this._remaining = this.Interval.GetValue<float>();
		this._running = true;
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x000061C5 File Offset: 0x000043C5
	[Entry]
	public void Stop()
	{
		this._running = false;
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x000061CE File Offset: 0x000043CE
	[Entry]
	public void Continue()
	{
		this._running = true;
		this.Activate();
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x000061DE File Offset: 0x000043DE
	public override void Dispose()
	{
		this.Stop();
		base.Dispose();
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x0002D624 File Offset: 0x0002B824
	public override bool Update()
	{
		if (!this._running)
		{
			return false;
		}
		this._remaining -= Time.deltaTime * (1f / Time.timeScale);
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

	// Token: 0x04000586 RID: 1414
	[Variable(ExpectedType = typeof(float))]
	public Variable Interval = Variable.Null;

	// Token: 0x04000587 RID: 1415
	[Variable(ExpectedType = typeof(float))]
	public Variable RemainingTime = Variable.Null;

	// Token: 0x04000588 RID: 1416
	[Property]
	public bool OneShot;

	// Token: 0x04000589 RID: 1417
	private float _remaining;

	// Token: 0x0400058A RID: 1418
	private bool _running;

	// Token: 0x0400058B RID: 1419
	[Trigger]
	public Trigger OnTimer = new Trigger();
}
