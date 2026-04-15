using System;
using System.Collections.Generic;

// Token: 0x02000163 RID: 355
public class PauseManager
{
	// Token: 0x060006F3 RID: 1779 RVA: 0x000076A2 File Offset: 0x000058A2
	public static void Register(IPausable pausableObject)
	{
		if (!PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Add(pausableObject);
		}
	}

	// Token: 0x060006F4 RID: 1780 RVA: 0x000076BF File Offset: 0x000058BF
	public static void Unregister(IPausable pausableObject)
	{
		if (PauseManager._pausableObjects.Contains(pausableObject))
		{
			PauseManager._pausableObjects.Remove(pausableObject);
		}
	}

	// Token: 0x060006F5 RID: 1781 RVA: 0x000343D4 File Offset: 0x000325D4
	public static void PauseAll()
	{
		DirectorInformation.Paused = true;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Pause();
		}
	}

	// Token: 0x060006F6 RID: 1782 RVA: 0x00034434 File Offset: 0x00032634
	public static void ResumeAll()
	{
		DirectorInformation.Paused = false;
		foreach (IPausable pausable in PauseManager._pausableObjects)
		{
			pausable.Resume();
		}
	}

	// Token: 0x04000748 RID: 1864
	public static List<IPausable> _pausableObjects = new List<IPausable>();
}
