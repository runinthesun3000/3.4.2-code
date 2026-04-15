using System;
using UnityEngine;

// Token: 0x02000231 RID: 561
[AddComponentMenu("NGUI/Examples/Load Level On Click")]
public class LoadLevelOnClick : MonoBehaviour
{
	// Token: 0x06000E86 RID: 3718 RVA: 0x0000E0B6 File Offset: 0x0000C2B6
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.levelName))
		{
			Application.LoadLevel(this.levelName);
		}
	}

	// Token: 0x040009C6 RID: 2502
	public string levelName;
}
