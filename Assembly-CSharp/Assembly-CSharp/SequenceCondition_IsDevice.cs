using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200010F RID: 271
[MenuItem(Path = "Conditions/Is Device")]
public class SequenceCondition_IsDevice : Condition
{
	// Token: 0x060005D6 RID: 1494 RVA: 0x0002EC64 File Offset: 0x0002CE64
	public override bool Update()
	{
		switch (this._device)
		{
		case 0:
			this.IsDevice.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
			break;
		case 1:
			if (SystemInfo.deviceModel.ToUpper().Contains(Tuning.Instance.SamsungDeviceKeyName.ToUpper()))
			{
				this.IsDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			else
			{
				this.IsNotDevice.Invoke();
				if (this.OnlyCheckOnce)
				{
					return false;
				}
			}
			break;
		case 2:
			this.IsDevice.Invoke();
			return !this.OnlyCheckOnce;
		default:
			this.IsNotDevice.Invoke();
			if (this.OnlyCheckOnce)
			{
				return false;
			}
			break;
		}
		return true;
	}

	// Token: 0x0400060A RID: 1546
	[Property(MapTo = typeof(CarDB.VISUAL_UPGRADE_DEVICE_TYPE))]
	public int _device;

	// Token: 0x0400060B RID: 1547
	[Property]
	public bool OnlyCheckOnce;

	// Token: 0x0400060C RID: 1548
	[Trigger]
	public Trigger IsDevice = new Trigger();

	// Token: 0x0400060D RID: 1549
	[Trigger]
	public Trigger IsNotDevice = new Trigger();
}
