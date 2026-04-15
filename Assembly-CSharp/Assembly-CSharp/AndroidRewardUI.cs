using System;
using EB;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200026F RID: 623
public class AndroidRewardUI : MonoBehaviour
{
	// Token: 0x06000F82 RID: 3970 RVA: 0x00064A74 File Offset: 0x00062C74
	private void Start()
	{
		Util.GetObjectExactMatch(base.gameObject, "Description").GetComponent<UILabel>().text = "ID_UI_ANDROID_REWARD";
		Util.GetObjectExactMatch(base.gameObject, "VinylLabel").GetComponent<UILabel>().text = "ID_UI_SUMMER_VINYL";
		this._vinylTexture = Util.GetObjectExactMatch(base.gameObject, "VinylTexture").GetComponent<UITexture>();
		TexturePoolManager.Instance.LoadTexture("ui_samsungreward/android_summer", this, new global::EB.Action<Texture2D>(this.OnVinyl));
		this.Reward();
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x00064AFC File Offset: 0x00062CFC
	private void Reward()
	{
		if (!UnlocksManager.Instance.IsUnlocked("summervinyl"))
		{
			UnlocksManager.Instance.Unlock("summervinyl");
			Profile.AddItemToInventory(Profile.Instance.Recipe.Name, CarDB.GetVisualUpgradeMetaData(-172002896));
			Profile.Instance.Save();
		}
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0000BDC4 File Offset: 0x00009FC4
	private void OnOk()
	{
		global::EB.Sequence.Runtime.Event.Activate(null, "OnCloseRewardUI", typeof(SequenceEvent_GameEvent));
		ScreenManager.Instance.ClosePopup("AndroidRewardUI");
	}

	// Token: 0x06000F85 RID: 3973 RVA: 0x0000BDEA File Offset: 0x00009FEA
	private void OnVinyl(Texture2D texture)
	{
		if (texture != null)
		{
			this._vinylTexture.mainTexture = texture;
			this._vinylTexture.MakePixelPerfect();
		}
	}

	// Token: 0x06000F86 RID: 3974 RVA: 0x0000BE0F File Offset: 0x0000A00F
	private void OnDestroy()
	{
		this.ReleaseTexture();
	}

	// Token: 0x06000F87 RID: 3975 RVA: 0x0000BE17 File Offset: 0x0000A017
	private void ReleaseTexture()
	{
		TexturePoolManager.Instance.ReleaseTexture("ui_samsungreward/android_summer");
	}

	// Token: 0x040010B4 RID: 4276
	private const int ANDROID_VINYL_VISUAL_UPGRADE_HASH = -172002896;

	// Token: 0x040010B5 RID: 4277
	private UITexture _vinylTexture;
}
