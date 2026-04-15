using System;
using UnityEngine;

// Token: 0x02000297 RID: 663
[RequireComponent(typeof(UIWidget))]
[ExecuteInEditMode]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x06001100 RID: 4352 RVA: 0x0000FFC7 File Offset: 0x0000E1C7
	private void Awake()
	{
		this.mLabel = base.GetComponent<UILabel>();
	}

	// Token: 0x06001101 RID: 4353 RVA: 0x0000FFD5 File Offset: 0x0000E1D5
	private void Update()
	{
		this.mLabel.color = this.color;
	}

	// Token: 0x04000BDE RID: 3038
	public Color color = Color.white;

	// Token: 0x04000BDF RID: 3039
	private UILabel mLabel;
}
