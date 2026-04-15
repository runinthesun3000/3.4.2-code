using System;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000EF RID: 239
[MenuItem(Path = "Actions/Toggle Game To FE Screen")]
public class SequenceAction_ToggleGameToFEScreen : EB.Sequence.Runtime.Action
{
	// Token: 0x06000579 RID: 1401 RVA: 0x0002D744 File Offset: 0x0002B944
	[Entry]
	public void Open()
	{
		bool flag = false;
		if (Profile.Instance.LastCompletedTutorialId < 16)
		{
			int lastCompletedTutorialId = Profile.Instance.LastCompletedTutorialId;
			if (lastCompletedTutorialId == 6)
			{
				ScreenManager.Instance.OpenScreen("MyCarsUI", this.ShowPreviousScreen);
				flag = true;
			}
		}
		else if (UserGuideManager.Instance.MustLoadPerformanceUpgrade())
		{
			ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
			ScreenManager.Instance.OpenScreen("PerformanceUpgradeUI", this.ShowPreviousScreen);
			UICameraController.Instance.SelectionMade("PERFORMANCE");
			flag = true;
		}
		if (!flag)
		{
			ScreenManager.Instance.OpenScreen("GarageUI", this.ShowPreviousScreen);
		}
		this.Out.Invoke();
	}

	// Token: 0x04000591 RID: 1425
	[Property]
	public bool ShowPreviousScreen;

	// Token: 0x04000592 RID: 1426
	[Trigger(EditorName = "Out")]
	public Trigger Out = new Trigger();
}
