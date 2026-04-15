using System;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C7 RID: 199
	public abstract class ComponentTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005EE RID: 1518 RVA: 0x00028FDC File Offset: 0x000271DC
		public override void SaveState()
		{
			if (this._target != null)
			{
				string targetName = this._group.targetName;
				this._component = (Behaviour)this._target.GetComponent(targetName);
				if (this._component == null)
				{
					this._component = (Behaviour)this._target.AddComponent(targetName);
					this._component.enabled = false;
					this._added = true;
				}
			}
			else
			{
				Debug.LogError("Failed to get target for component enable", new object[0]);
			}
			base.SaveState();
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00008A23 File Offset: 0x00006C23
		public override void RestoreState()
		{
			base.RestoreState();
			if (this._component != null && this._added)
			{
				global::UnityEngine.Object.Destroy(this._component);
			}
		}

		// Token: 0x040003F9 RID: 1017
		protected Behaviour _component;

		// Token: 0x040003FA RID: 1018
		private bool _added;
	}
}
