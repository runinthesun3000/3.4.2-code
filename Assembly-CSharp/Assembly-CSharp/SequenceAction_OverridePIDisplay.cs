using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000C8 RID: 200
[MenuItem(Path = "Actions/Override PI Display")]
public class SequenceAction_OverridePIDisplay : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600050E RID: 1294 RVA: 0x0002AB88 File Offset: 0x00028D88
	[Entry]
	public void In()
	{
		global::UnityEngine.Debug.LogWarning("Attempting to override PI Display");
		if (this.OverridePlayerPI)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "PILabel");
				if (objectExactMatch != null)
				{
					UILabel component = objectExactMatch.GetComponent<UILabel>();
					if (component != null)
					{
						component.text = this.PI.ToString();
					}
				}
			}
		}
		if (this.OverrideAIPI)
		{
			GameObject gameObject2 = GameObject.Find("LOCATOR_AI");
			if (gameObject2 != null)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject2, "PILabel");
				if (objectExactMatch2 != null)
				{
					UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
					if (component2 != null)
					{
						component2.text = this.PI.ToString();
					}
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x040004FF RID: 1279
	[Property]
	public float PI;

	// Token: 0x04000500 RID: 1280
	[Property]
	public bool OverridePlayerPI;

	// Token: 0x04000501 RID: 1281
	[Property]
	public bool OverrideAIPI;

	// Token: 0x04000502 RID: 1282
	[Trigger]
	public Trigger Out = new Trigger();
}
