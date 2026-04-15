using System;
using EB;
using UnityEngine;

// Token: 0x02000320 RID: 800
public class RaceWarsFinalStreakPopupUI : PopupScript
{
	// Token: 0x060014DA RID: 5338 RVA: 0x0000EBE7 File Offset: 0x0000CDE7
	private void Awake()
	{
		base.OnAwake();
		this._eliteBadgeTexture = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Texture"));
	}

	// Token: 0x060014DB RID: 5339 RVA: 0x0008A808 File Offset: 0x00088A08
	private void Start()
	{
		base.OnStart();
		string text = "ui_portraits/story_actorpopup_small_elite_car";
		TexturePoolManager.Instance.LoadTexture(text, this, new global::EB.Action<Texture2D>(this.OnEliteBadgeTextureLoaded));
	}

	// Token: 0x060014DC RID: 5340 RVA: 0x0000EC0A File Offset: 0x0000CE0A
	private void OnContinueClicked()
	{
		base.OnClose();
	}

	// Token: 0x060014DD RID: 5341 RVA: 0x0000EC12 File Offset: 0x0000CE12
	private void OnEliteBadgeTextureLoaded(Texture2D texture)
	{
		if (texture != null)
		{
			this._eliteBadgeTexture.mainTexture = texture;
			this._eliteBadgeTexture.MakePixelPerfect();
		}
	}

	// Token: 0x04001632 RID: 5682
	private UITexture _eliteBadgeTexture;
}
