using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003A RID: 58
public class AudioMixer : MonoBehaviour
{
	// Token: 0x06000207 RID: 519 RVA: 0x0001A63C File Offset: 0x0001883C
	public static void SetUpAudioMixerGameObject()
	{
		if (null == AudioMixer.s_AudioMixerGameObject)
		{
			AudioMixer.s_AudioMixerGameObject = new GameObject("AudioMixer");
			AudioMixer.s_AudioMixerGameObject.AddComponent<Persistent>();
			AudioMixer audioMixer = AudioMixer.s_AudioMixerGameObject.AddComponent<AudioMixer>();
			audioMixer.RegisterMessageHandlers();
		}
	}

	// Token: 0x06000208 RID: 520 RVA: 0x000065C1 File Offset: 0x000047C1
	public static GameObject GetAudioMixerGameObject()
	{
		if (null == AudioMixer.s_AudioMixerGameObject)
		{
			AudioMixer.SetUpAudioMixerGameObject();
		}
		return AudioMixer.s_AudioMixerGameObject;
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000065DD File Offset: 0x000047DD
	public static bool Exists()
	{
		return null != AudioMixer.s_AudioMixerGameObject;
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0001A684 File Offset: 0x00018884
	public void OnDestroy()
	{
		List<AudioMix> list = new List<AudioMix>(this.m_AudioMixes.Count);
		foreach (AudioMix audioMix in this.m_AudioMixes)
		{
			list.Add(audioMix);
		}
		foreach (AudioMix audioMix2 in list)
		{
			this.DeactivateAudioMix(audioMix2, true, false);
		}
		this.UnregisterMessageHandlers();
	}

	// Token: 0x0600020B RID: 523 RVA: 0x000065EA File Offset: 0x000047EA
	public void Update()
	{
		this.UpdateAudioCategories();
	}

	// Token: 0x0600020C RID: 524 RVA: 0x000065F2 File Offset: 0x000047F2
	public void ReapplyAudioMix(AudioMix AudioMixToReapply)
	{
		if (null != AudioMixToReapply)
		{
			this.DeactivateAudioMix(AudioMixToReapply, true, false);
			this.ActivateAudioMix(AudioMixToReapply, false);
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00006611 File Offset: 0x00004811
	private void RegisterMessageHandlers()
	{
		Messenger<AudioMix>.AddListener(base.gameObject, "ActivateAudioMix", new Callback<AudioMix>(this.OnActivateAudioMix));
		Messenger<AudioMix, bool>.AddListener(base.gameObject, "DeactivateAudioMix", new Callback<AudioMix, bool>(this.OnDeactivateAudioMix));
	}

	// Token: 0x0600020E RID: 526 RVA: 0x0000664B File Offset: 0x0000484B
	private void UnregisterMessageHandlers()
	{
		Messenger<AudioMix>.RemoveListener(base.gameObject, "ActivateAudioMix", new Callback<AudioMix>(this.OnActivateAudioMix));
		Messenger<AudioMix, bool>.RemoveListener(base.gameObject, "DeactivateAudioMix", new Callback<AudioMix, bool>(this.OnDeactivateAudioMix));
	}

	// Token: 0x0600020F RID: 527 RVA: 0x00006685 File Offset: 0x00004885
	private void OnActivateAudioMix(ref AudioMix AudioMixToActivate)
	{
		this.ActivateAudioMix(AudioMixToActivate, true);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x00006690 File Offset: 0x00004890
	private void OnDeactivateAudioMix(ref AudioMix AudioMixToDeactivate, ref bool Force)
	{
		this.DeactivateAudioMix(AudioMixToDeactivate, Force, true);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x0000669D File Offset: 0x0000489D
	private void RegisterAudioCategory(AudioCategory AudioCategoryToRegister)
	{
		if (!this.m_AudioCategoryTrackers.ContainsKey(AudioCategoryToRegister))
		{
			this.m_AudioCategoryTrackers.Add(AudioCategoryToRegister, null);
		}
	}

	// Token: 0x06000212 RID: 530 RVA: 0x0001A740 File Offset: 0x00018940
	private void RegisterAudioMix(AudioMix AudioMixToRegister)
	{
		if (null != AudioMixToRegister && !this.m_AudioMixes.Contains(AudioMixToRegister))
		{
			this.m_AudioMixes.Add(AudioMixToRegister);
			foreach (AudioCategory audioCategory in AudioMixToRegister.m_AudioCategories)
			{
				this.RegisterAudioCategory(audioCategory);
			}
		}
	}

	// Token: 0x06000213 RID: 531 RVA: 0x000066BD File Offset: 0x000048BD
	private void UnregisterAudioMix(AudioMix AudioMixToUnregister)
	{
		if (null != AudioMixToUnregister)
		{
			this.m_AudioMixes.Remove(AudioMixToUnregister);
		}
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0001A79C File Offset: 0x0001899C
	private void ActivateAudioMix(AudioMix AudioMixToActivate, bool UseTransitionTime)
	{
		this.RegisterAudioMix(AudioMixToActivate);
		if (null != AudioMixToActivate)
		{
			bool isActive = AudioMixToActivate.GetIsActive();
			AudioMixToActivate.Activate();
			if (!isActive && AudioMixToActivate.GetIsActive())
			{
				float num = ((!UseTransitionTime) ? 0f : AudioMixToActivate.m_FadeInTime);
				foreach (AudioCategory audioCategory in AudioMixToActivate.m_AudioCategories)
				{
					AudioMix audioMix = this.m_AudioCategoryTrackers[audioCategory];
					if (null == audioMix || AudioMixToActivate.m_Priority < audioMix.m_Priority)
					{
						audioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(AudioMixToActivate.m_VolumeDB), num);
						this.m_AudioCategoryTrackers[audioCategory] = AudioMixToActivate;
					}
				}
			}
		}
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0001A864 File Offset: 0x00018A64
	private void DeactivateAudioMix(AudioMix AudioMixToDeactivate, bool Force, bool UseTransitionTime)
	{
		if (null != AudioMixToDeactivate)
		{
			bool isActive = AudioMixToDeactivate.GetIsActive();
			AudioMixToDeactivate.Deactivate(Force);
			if (isActive && !AudioMixToDeactivate.GetIsActive())
			{
				float num = ((!UseTransitionTime) ? 0f : AudioMixToDeactivate.m_FadeOutTime);
				List<AudioCategory> list = new List<AudioCategory>();
				foreach (KeyValuePair<AudioCategory, AudioMix> keyValuePair in this.m_AudioCategoryTrackers)
				{
					if (keyValuePair.Value == AudioMixToDeactivate)
					{
						list.Add(keyValuePair.Key);
					}
				}
				foreach (AudioCategory audioCategory in list)
				{
					this.RemoveAudioMixForAudioCategory(audioCategory, num);
				}
				this.UnregisterAudioMix(AudioMixToDeactivate);
			}
		}
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0001A970 File Offset: 0x00018B70
	private void RemoveAudioMixForAudioCategory(AudioCategory TargetAudioCategory, float TransitionTime)
	{
		AudioMix highestPriorityActiveAudioMixForAudioCategory = this.GetHighestPriorityActiveAudioMixForAudioCategory(TargetAudioCategory);
		if (null != highestPriorityActiveAudioMixForAudioCategory)
		{
			TargetAudioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(highestPriorityActiveAudioMixForAudioCategory.m_VolumeDB), TransitionTime);
		}
		else
		{
			TargetAudioCategory.SetVolumeScalar(Utilities.VolumeDecibelsToScalar(TargetAudioCategory.m_VolumeDB), TransitionTime);
		}
		this.m_AudioCategoryTrackers[TargetAudioCategory] = highestPriorityActiveAudioMixForAudioCategory;
	}

	// Token: 0x06000217 RID: 535 RVA: 0x0001A9C8 File Offset: 0x00018BC8
	private AudioMix GetHighestPriorityActiveAudioMixForAudioCategory(AudioCategory TargetAudioCategory)
	{
		AudioMix audioMix = null;
		foreach (AudioMix audioMix2 in this.m_AudioMixes)
		{
			if (audioMix2.GetIsActive())
			{
				foreach (AudioCategory audioCategory in audioMix2.m_AudioCategories)
				{
					if (audioCategory == TargetAudioCategory)
					{
						if (null == audioMix || audioMix2.m_Priority < audioMix.m_Priority)
						{
							audioMix = audioMix2;
						}
						break;
					}
				}
			}
		}
		return audioMix;
	}

	// Token: 0x06000218 RID: 536 RVA: 0x0001AA80 File Offset: 0x00018C80
	private void UpdateAudioCategories()
	{
		foreach (KeyValuePair<AudioCategory, AudioMix> keyValuePair in this.m_AudioCategoryTrackers)
		{
			keyValuePair.Key.UpdateLerpers(Time.deltaTime);
		}
	}

	// Token: 0x040001A1 RID: 417
	private const string s_GameObjectName = "AudioMixer";

	// Token: 0x040001A2 RID: 418
	private static GameObject s_AudioMixerGameObject;

	// Token: 0x040001A3 RID: 419
	private List<AudioMix> m_AudioMixes = new List<AudioMix>();

	// Token: 0x040001A4 RID: 420
	private Dictionary<AudioCategory, AudioMix> m_AudioCategoryTrackers = new Dictionary<AudioCategory, AudioMix>();
}
