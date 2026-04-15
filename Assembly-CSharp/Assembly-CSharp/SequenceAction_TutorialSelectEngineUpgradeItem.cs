using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000FF RID: 255
[MenuItem(Path = "Actions/Tutorial Select Engine Upgrade Item")]
public class SequenceAction_TutorialSelectEngineUpgradeItem : EB.Sequence.Runtime.Action
{
	// Token: 0x060005B3 RID: 1459 RVA: 0x0002E910 File Offset: 0x0002CB10
	[Entry]
	public void Select()
	{
		if (ScreenManager.Instance.IsScreenOpen("PerformanceUpgradeUI"))
		{
			PerformanceUpgradeUI component = ScreenManager.Instance.GetScreen("PerformanceUpgradeUI").GetComponent<PerformanceUpgradeUI>();
			component.SelectPerformanceUpgradeItem((CarDB.ENGINE_UPGRADE_CATEGORY)this._engineUpgradeToSelect);
		}
		this.Out.Invoke();
	}

	// Token: 0x040005DC RID: 1500
	[Property(MapTo = typeof(CarDB.ENGINE_UPGRADE_CATEGORY))]
	public int _engineUpgradeToSelect;

	// Token: 0x040005DD RID: 1501
	private PerformanceUpgradeUI _performanceUpgradeUI;

	// Token: 0x040005DE RID: 1502
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
