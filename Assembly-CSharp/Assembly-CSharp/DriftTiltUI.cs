using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200017B RID: 379
public class DriftTiltUI : MonoBehaviour
{
	// Token: 0x06000817 RID: 2071 RVA: 0x000081BC File Offset: 0x000063BC
	private void Start()
	{
		this.Create();
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00037E30 File Offset: 0x00036030
	private void Create()
	{
		this.block.transform.eulerAngles = new Vector3(0f, 0f, (float)this.NumberOfBlocks * 0.5f * this.AngleBetweenBlocks);
		UISprite componentInChildren = this.block.GetComponentInChildren<UISprite>();
		componentInChildren.color = this.RedColor;
		componentInChildren.enabled = false;
		this.blocks.Add(componentInChildren);
		for (int i = 1; i < this.NumberOfBlocks; i++)
		{
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.block, this.block.transform.position, Quaternion.identity);
			gameObject.transform.parent = base.transform;
			gameObject.layer = LayerMask.NameToLayer("GUI");
			gameObject.transform.localEulerAngles = new Vector3(0f, 0f, ((float)this.NumberOfBlocks * 0.5f - (float)i) * this.AngleBetweenBlocks);
			gameObject.transform.localScale = Vector3.one;
			UISprite componentInChildren2 = gameObject.GetComponentInChildren<UISprite>();
			componentInChildren2.color = this.RedColor;
			componentInChildren2.enabled = false;
			this.blocks.Add(componentInChildren2);
		}
		this._created = true;
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x00037F6C File Offset: 0x0003616C
	public void ShowTiltUI(bool show)
	{
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			((UISprite)this.blocks[i]).enabled = show;
		}
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x000081C4 File Offset: 0x000063C4
	public void AnimateIn(float duration)
	{
		base.StartCoroutine(this.AnimateInWithDelay(duration));
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00037FA8 File Offset: 0x000361A8
	private IEnumerator AnimateInWithDelay(float duration)
	{
		int middleBlock = (int)((float)this.NumberOfBlocks * 0.5f);
		((UISprite)this.blocks[middleBlock]).enabled = true;
		float timer = 0f;
		int numIterations = (int)(((float)this.NumberOfBlocks - 1f) / 2f);
		int i = 1;
		while (i < numIterations)
		{
			timer += Time.deltaTime;
			if (timer > duration / (float)numIterations)
			{
				if (middleBlock - i >= 0)
				{
					((UISprite)this.blocks[middleBlock - i]).enabled = true;
				}
				if (middleBlock + i < this.blocks.Count)
				{
					((UISprite)this.blocks[middleBlock + i]).enabled = true;
				}
				i++;
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00037FD4 File Offset: 0x000361D4
	public void SetGreenWindow(float percent, float position, float yellowEdgePercent)
	{
		int num = (int)((float)this.NumberOfBlocks * position);
		int num2 = num - (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num3 = num + (int)((float)this.NumberOfBlocks * percent * 0.5f);
		int num4 = num2 - (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		int num5 = num3 + (int)((float)this.NumberOfBlocks * yellowEdgePercent * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num4 || i > num5)
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
			else if (i < num2 || i > num3)
			{
				((UISprite)this.blocks[i]).color = this.YellowColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
		}
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x000380D8 File Offset: 0x000362D8
	public void SetGreenEdges(float percent)
	{
		int num = Mathf.CeilToInt(percent * (float)this.NumberOfBlocks * 0.5f);
		for (int i = 0; i < this.NumberOfBlocks; i++)
		{
			if (i < num || i > this.NumberOfBlocks - num)
			{
				((UISprite)this.blocks[i]).color = this.GreenColor;
			}
			else
			{
				((UISprite)this.blocks[i]).color = this.RedColor;
			}
		}
	}

	// Token: 0x04000836 RID: 2102
	public int NumberOfBlocks = 30;

	// Token: 0x04000837 RID: 2103
	public float AngleBetweenBlocks = 2f;

	// Token: 0x04000838 RID: 2104
	public Color RedColor;

	// Token: 0x04000839 RID: 2105
	public Color GreenColor;

	// Token: 0x0400083A RID: 2106
	public Color YellowColor;

	// Token: 0x0400083B RID: 2107
	public GameObject block;

	// Token: 0x0400083C RID: 2108
	private ArrayList blocks = new ArrayList();

	// Token: 0x0400083D RID: 2109
	private bool _created;

	// Token: 0x0400083E RID: 2110
	private float tempTimer;

	// Token: 0x0400083F RID: 2111
	private float percent;
}
