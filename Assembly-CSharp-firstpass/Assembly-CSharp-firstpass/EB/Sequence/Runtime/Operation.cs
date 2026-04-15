using System;

namespace EB.Sequence.Runtime
{
	// Token: 0x02000123 RID: 291
	public abstract class Operation : Node
	{
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0000A3A7 File Offset: 0x000085A7
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x0000A3AF File Offset: 0x000085AF
		public bool IsActive { get; set; }

		// Token: 0x060007E8 RID: 2024 RVA: 0x0000A3B8 File Offset: 0x000085B8
		public virtual bool Activate()
		{
			if (!this.IsActive)
			{
				this.IsActive = true;
				base.Parent.AddToUpdate(this);
				return true;
			}
			return false;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00008FA5 File Offset: 0x000071A5
		public virtual bool Update()
		{
			return false;
		}
	}
}
