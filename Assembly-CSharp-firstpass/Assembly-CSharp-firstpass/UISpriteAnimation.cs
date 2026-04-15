using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020002C6 RID: 710
[AddComponentMenu("NGUI/UI/Sprite Animation")]
[ExecuteInEditMode]
[RequireComponent(typeof(UISprite))]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x1700029D RID: 669
	// (get) Token: 0x06001268 RID: 4712 RVA: 0x00011033 File Offset: 0x0000F233
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x1700029E RID: 670
	// (get) Token: 0x06001269 RID: 4713 RVA: 0x00011040 File Offset: 0x0000F240
	// (set) Token: 0x0600126A RID: 4714 RVA: 0x00011048 File Offset: 0x0000F248
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x1700029F RID: 671
	// (get) Token: 0x0600126B RID: 4715 RVA: 0x00011051 File Offset: 0x0000F251
	// (set) Token: 0x0600126C RID: 4716 RVA: 0x00011059 File Offset: 0x0000F259
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x170002A0 RID: 672
	// (get) Token: 0x0600126D RID: 4717 RVA: 0x00011079 File Offset: 0x0000F279
	// (set) Token: 0x0600126E RID: 4718 RVA: 0x00011081 File Offset: 0x0000F281
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x170002A1 RID: 673
	// (get) Token: 0x0600126F RID: 4719 RVA: 0x0001108A File Offset: 0x0000F28A
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00011092 File Offset: 0x0000F292
	private void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x0005881C File Offset: 0x00056A1C
	private void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && (float)this.mFPS > 0f)
		{
			this.mDelta += Time.deltaTime;
			float num = 1f / (float)this.mFPS;
			if (num < this.mDelta)
			{
				this.mDelta = ((num <= 0f) ? 0f : (this.mDelta - num));
				if (++this.mIndex >= this.mSpriteNames.Count)
				{
					this.mIndex = 0;
					this.mActive = this.loop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.mIndex];
					this.mSprite.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00058918 File Offset: 0x00056B18
	private void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null && this.mSprite.atlas != null)
		{
			List<UIAtlas.Sprite> spriteList = this.mSprite.atlas.spriteList;
			int i = 0;
			int count = spriteList.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = spriteList[i];
				if (string.IsNullOrEmpty(this.mPrefix) || sprite.name.StartsWith(this.mPrefix))
				{
					this.mSpriteNames.Add(sprite.name);
				}
				i++;
			}
			this.mSpriteNames.Sort();
		}
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x0001109A File Offset: 0x0000F29A
	public void Reset()
	{
		this.mActive = true;
		this.mIndex = 0;
	}

	// Token: 0x04000D2F RID: 3375
	[HideInInspector]
	[SerializeField]
	private int mFPS = 30;

	// Token: 0x04000D30 RID: 3376
	[HideInInspector]
	[SerializeField]
	private string mPrefix = string.Empty;

	// Token: 0x04000D31 RID: 3377
	[SerializeField]
	[HideInInspector]
	private bool mLoop = true;

	// Token: 0x04000D32 RID: 3378
	private UISprite mSprite;

	// Token: 0x04000D33 RID: 3379
	private float mDelta;

	// Token: 0x04000D34 RID: 3380
	private int mIndex;

	// Token: 0x04000D35 RID: 3381
	private bool mActive = true;

	// Token: 0x04000D36 RID: 3382
	private List<string> mSpriteNames = new List<string>();
}
