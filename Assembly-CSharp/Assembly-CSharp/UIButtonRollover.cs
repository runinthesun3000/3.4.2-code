using System;
using UnityEngine;

// Token: 0x0200038B RID: 907
public class UIButtonRollover : MonoBehaviour
{
	// Token: 0x06001824 RID: 6180 RVA: 0x00010399 File Offset: 0x0000E599
	private void Start()
	{
		this._defaultSpriteName = this.Sprite.spriteName;
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x000103AC File Offset: 0x0000E5AC
	private void OnPress(bool isPressed)
	{
		if (isPressed)
		{
			this.Sprite.spriteName = this._rolloverSpriteName;
		}
		else
		{
			this.Sprite.spriteName = this._defaultSpriteName;
		}
	}

	// Token: 0x04001A60 RID: 6752
	private string _defaultSpriteName;

	// Token: 0x04001A61 RID: 6753
	public string _rolloverSpriteName;

	// Token: 0x04001A62 RID: 6754
	public UISprite Sprite;
}
