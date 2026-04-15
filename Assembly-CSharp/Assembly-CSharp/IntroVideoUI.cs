using System;
using EB.Sequence;
using EB.Sparx;
using UnityEngine;

// Token: 0x020002B8 RID: 696
public class IntroVideoUI : MonoBehaviour
{
	// Token: 0x060011AA RID: 4522 RVA: 0x00070538 File Offset: 0x0006E738
	public void PlayVideo()
	{
		if (Hub.Instance.State == HubState.Connected && Setup.Instance.IntroVideoStatus == IntroVideoUI.INTRO_VIDEO_STATUS.NOT_PLAYED && (ScreenManager.Instance.GetActiveScreen() == null || !ScreenManager.Instance.GetActiveScreen().ToString().StartsWith("LoadingUI")))
		{
			Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYING;
			MoviePlayer.Instance.Play("FTE_video", delegate
			{
				Setup.Instance.IntroVideoStatus = IntroVideoUI.INTRO_VIDEO_STATUS.PLAYED;
				EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
				AudioControl.EnableJukebox(true);
			});
		}
		else
		{
			EB.Sequence.Component.Activate(base.gameObject, "OnTapToSkip", typeof(SequenceEvent_GameEvent));
		}
	}

	// Token: 0x020002B9 RID: 697
	public enum INTRO_VIDEO_STATUS
	{
		// Token: 0x040012A3 RID: 4771
		NOT_PLAYED,
		// Token: 0x040012A4 RID: 4772
		PLAYING,
		// Token: 0x040012A5 RID: 4773
		PLAYED
	}
}
