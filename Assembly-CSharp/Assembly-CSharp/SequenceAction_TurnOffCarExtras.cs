using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000F8 RID: 248
[MenuItem(Path = "Actions/Turn Off Car Extras")]
public class SequenceAction_TurnOffCarExtras : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600059B RID: 1435 RVA: 0x0002E590 File Offset: 0x0002C790
	[Entry]
	public void TurnOff()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			if (this._disableHeadlights)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Headlight");
				if (objectExactMatch != null)
				{
					objectExactMatch.SetActive(false);
				}
			}
			if (this._disableShadow)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Shadow");
				if (objectExactMatch2 != null)
				{
					objectExactMatch2.SetActive(false);
				}
			}
			if (this._disableUnderglow)
			{
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Underglow");
				if (objectExactMatch3 != null)
				{
					objectExactMatch3.SetActive(false);
				}
			}
		}
	}

	// Token: 0x040005C8 RID: 1480
	[Property]
	public bool _disableHeadlights;

	// Token: 0x040005C9 RID: 1481
	[Property]
	public bool _disableShadow;

	// Token: 0x040005CA RID: 1482
	[Property]
	public bool _disableUnderglow;
}
