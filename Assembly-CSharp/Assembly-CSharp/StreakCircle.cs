using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x020002ED RID: 749
public class StreakCircle : MonoBehaviour
{
	// Token: 0x0600135A RID: 4954 RVA: 0x0007E8B8 File Offset: 0x0007CAB8
	public void Init(StreakCircle.State state, Color col, bool showGlow)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "arrow");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "flag_lost");
		if (objectExactMatch2 != null)
		{
			NGUITools.SetActive(objectExactMatch2, state == StreakCircle.State.Loss);
		}
		GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "flag_won");
		if (objectExactMatch3 != null)
		{
			NGUITools.SetActive(objectExactMatch3, state == StreakCircle.State.Win);
		}
		GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Glows");
		if (objectExactMatch4 != null)
		{
			NGUITools.SetActive(objectExactMatch4, showGlow);
		}
		GameObject objectExactMatch5 = Util.GetObjectExactMatch(base.gameObject, "front");
		if (objectExactMatch5 != null)
		{
			UIUtils.SetWidgetColor(objectExactMatch5, col);
		}
		foreach (UISprite uisprite in this._radarCircles)
		{
			if (uisprite != null)
			{
				float alpha = uisprite.alpha;
				uisprite.color = col;
				uisprite.alpha = alpha;
			}
		}
		this.initialScale = new float[this._radarCircles.Length];
		for (int j = 0; j < this._radarCircles.Length; j++)
		{
			if (this._radarCircles[j] != null)
			{
				this.initialScale[j] = this._radarCircles[j].transform.localScale.x;
				this._radarCircles[j].transform.localScale = new Vector3(0f, 0f, 1f);
			}
		}
		this.ShowPersonalBest(false, col);
		if (showGlow)
		{
			base.StartCoroutine("UpdateOuterPulse");
			base.StartCoroutine("UpdateInnerPulse");
		}
	}

	// Token: 0x0600135B RID: 4955 RVA: 0x0007EA8C File Offset: 0x0007CC8C
	public void ShowPersonalBest(bool show, Color col)
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "best");
		if (objectExactMatch != null)
		{
			NGUITools.SetActive(objectExactMatch, show);
			if (show)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "front");
				UIUtils.SetWidgetColor(objectExactMatch2, col);
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(objectExactMatch, "back");
				UIUtils.SetWidgetColor(objectExactMatch3, col);
			}
		}
	}

	// Token: 0x0600135C RID: 4956 RVA: 0x0007EAF0 File Offset: 0x0007CCF0
	private void UpdatePulse(ref float timer, UISprite pulseSprite, float initialScale)
	{
		timer += global::UnityEngine.Time.fixedDeltaTime;
		float num = timer % this._pulseTime;
		timer %= this._pulseTime + this._pulseDelay;
		if (pulseSprite != null)
		{
			if (timer / this._pulseTime > 1f)
			{
				pulseSprite.transform.localScale = new Vector3(0f, 0f, 1f);
			}
			else
			{
				pulseSprite.color = new Color(pulseSprite.color.r, pulseSprite.color.g, pulseSprite.color.b, 1f - num);
				float num2 = initialScale * num;
				pulseSprite.transform.localScale = new Vector3(num2, num2, 1f);
			}
		}
	}

	// Token: 0x0600135D RID: 4957 RVA: 0x0007EBC0 File Offset: 0x0007CDC0
	private IEnumerator UpdateOuterPulse()
	{
		yield return new WaitForSeconds(this._pulseDelay);
		if (this._radarCircles.Length <= 1 || !(this._radarCircles[1] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer1, this._radarCircles[1], this.initialScale[1]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x0600135E RID: 4958 RVA: 0x0007EBDC File Offset: 0x0007CDDC
	private IEnumerator UpdateInnerPulse()
	{
		if (this._radarCircles.Length <= 0 || !(this._radarCircles[0] != null))
		{
			yield break;
		}
		for (;;)
		{
			this.UpdatePulse(ref this._timer0, this._radarCircles[0], this.initialScale[0]);
			yield return new WaitForFixedUpdate();
		}
	}

	// Token: 0x040014AA RID: 5290
	public UISprite[] _radarCircles;

	// Token: 0x040014AB RID: 5291
	public float _pulseTime = 2f;

	// Token: 0x040014AC RID: 5292
	public float _pulseDelay = 0.25f;

	// Token: 0x040014AD RID: 5293
	private float _timer0;

	// Token: 0x040014AE RID: 5294
	private float _timer1;

	// Token: 0x040014AF RID: 5295
	private float[] initialScale;

	// Token: 0x020002EE RID: 750
	public enum State
	{
		// Token: 0x040014B1 RID: 5297
		Win,
		// Token: 0x040014B2 RID: 5298
		Loss,
		// Token: 0x040014B3 RID: 5299
		Neutral
	}
}
