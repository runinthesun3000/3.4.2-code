using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000220 RID: 544
public class MoviePlayer : MonoBehaviour
{
	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0000AD69 File Offset: 0x00008F69
	public static MoviePlayer Instance
	{
		get
		{
			return MoviePlayer._this;
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0000AD78 File Offset: 0x00008F78
	// (set) Token: 0x06000D70 RID: 3440 RVA: 0x0000AD70 File Offset: 0x00008F70
	public static bool IsPlaying { get; set; }

	// Token: 0x06000D72 RID: 3442 RVA: 0x0000AD7F File Offset: 0x00008F7F
	private void Awake()
	{
		MoviePlayer._this = this;
		base.useGUILayout = false;
		if (base.audio == null)
		{
			base.gameObject.AddComponent<AudioSource>();
		}
	}

	// Token: 0x06000D73 RID: 3443 RVA: 0x00058674 File Offset: 0x00056874
	public void Play(string name, global::EB.Action onComplete)
	{
		base.enabled = true;
		base.StartCoroutine(this.DoPlay(name, delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		}));
		MoviePlayer.IsPlaying = true;
	}

	// Token: 0x06000D74 RID: 3444 RVA: 0x000586B8 File Offset: 0x000568B8
	private IEnumerator DoPlay(string name, global::EB.Action onComplete)
	{
		MoviePlayer.IsPlaying = false;
		onComplete();
		yield break;
	}

	// Token: 0x04000D59 RID: 3417
	private static MoviePlayer _this;
}
