using System;
using UnityEngine;

// Token: 0x02000228 RID: 552
[RequireComponent(typeof(UIInput))]
[AddComponentMenu("NGUI/Examples/Chat Input")]
public class ChatInput : MonoBehaviour
{
	// Token: 0x06000E67 RID: 3687 RVA: 0x00042480 File Offset: 0x00040680
	private void Start()
	{
		this.mInput = base.GetComponent<UIInput>();
		if (this.fillWithDummyData && this.textList != null)
		{
			for (int i = 0; i < 30; i++)
			{
				this.textList.Add(string.Concat(new object[]
				{
					(i % 2 != 0) ? "[AAAAAA]" : "[FFFFFF]",
					"This is an example paragraph for the text list, testing line ",
					i,
					"[-]"
				}));
			}
		}
	}

	// Token: 0x06000E68 RID: 3688 RVA: 0x0000DFAD File Offset: 0x0000C1AD
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Return))
		{
			if (!this.mIgnoreNextEnter && !this.mInput.selected)
			{
				this.mInput.selected = true;
			}
			this.mIgnoreNextEnter = false;
		}
	}

	// Token: 0x06000E69 RID: 3689 RVA: 0x00042514 File Offset: 0x00040714
	private void OnSubmit()
	{
		if (this.textList != null)
		{
			string text = NGUITools.StripSymbols(this.mInput.text);
			if (!string.IsNullOrEmpty(text))
			{
				this.textList.Add(text);
				this.mInput.text = string.Empty;
				this.mInput.selected = false;
			}
		}
		this.mIgnoreNextEnter = true;
	}

	// Token: 0x040009A8 RID: 2472
	public UITextList textList;

	// Token: 0x040009A9 RID: 2473
	public bool fillWithDummyData;

	// Token: 0x040009AA RID: 2474
	private UIInput mInput;

	// Token: 0x040009AB RID: 2475
	private bool mIgnoreNextEnter;
}
