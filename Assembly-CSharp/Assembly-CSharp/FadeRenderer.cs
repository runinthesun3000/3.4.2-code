using System;
using System.Collections;
using UnityEngine;

// Token: 0x020003AD RID: 941
public class FadeRenderer : MonoBehaviour
{
	// Token: 0x06001900 RID: 6400 RVA: 0x000A91DC File Offset: 0x000A73DC
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x06001901 RID: 6401 RVA: 0x000A9260 File Offset: 0x000A7460
	public static FadeRenderer.FadeRendererColor Do(GameObject go, Color startValue, Color endValue, float duration, float delay, bool useRealTime)
	{
		if (FadeRenderer._fadeRendererGameObject == null)
		{
			FadeRenderer._fadeRendererGameObject = new GameObject("FadeRenderer");
			FadeRenderer._fadeRendererGameObject.AddComponent<FadeRenderer>();
		}
		FadeRenderer.FadeRendererColor fadeRendererColor = new FadeRenderer.FadeRendererColor();
		fadeRendererColor.go = go;
		fadeRendererColor.startValue = startValue;
		fadeRendererColor.currentValue = startValue;
		fadeRendererColor.endValue = endValue;
		fadeRendererColor.startTime = Time.time + delay;
		fadeRendererColor.realStartTime = Time.realtimeSinceStartup + delay;
		fadeRendererColor.endTime = fadeRendererColor.startTime + duration;
		fadeRendererColor.realEndTime = fadeRendererColor.realStartTime + duration;
		fadeRendererColor.useRealTime = useRealTime;
		FadeRenderer.animationList.Add(fadeRendererColor);
		return fadeRendererColor;
	}

	// Token: 0x06001902 RID: 6402 RVA: 0x000A9308 File Offset: 0x000A7508
	private void Update()
	{
		foreach (object obj in FadeRenderer.animationList)
		{
			FadeRenderer.FadeRendererColor fadeRendererColor = (FadeRenderer.FadeRendererColor)obj;
			if (fadeRendererColor != null)
			{
				if (fadeRendererColor.go == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.go.renderer.material == null)
				{
					FadeRenderer.animationList.Remove(fadeRendererColor);
					break;
				}
				if (fadeRendererColor.useRealTime)
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.realtimeSinceStartup > fadeRendererColor.realStartTime)
					{
						float num = (Time.realtimeSinceStartup - fadeRendererColor.realStartTime) / (fadeRendererColor.realEndTime - fadeRendererColor.realStartTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
				else
				{
					if (Time.time > fadeRendererColor.endTime)
					{
						fadeRendererColor.currentValue = fadeRendererColor.endValue;
						FadeRenderer.UpdateRenderer(fadeRendererColor);
						FadeRenderer.animationList.Remove(fadeRendererColor);
						break;
					}
					if (Time.time > fadeRendererColor.startTime)
					{
						float num2 = (Time.time - fadeRendererColor.startTime) / (fadeRendererColor.endTime - fadeRendererColor.startTime);
						fadeRendererColor.currentValue = Color.Lerp(fadeRendererColor.startValue, fadeRendererColor.endValue, num2);
						FadeRenderer.UpdateRenderer(fadeRendererColor);
					}
				}
			}
		}
	}

	// Token: 0x06001903 RID: 6403 RVA: 0x000A9500 File Offset: 0x000A7700
	private static void UpdateRenderer(FadeRenderer.FadeRendererColor theAnim)
	{
		if (theAnim.go.renderer.material.HasProperty("_Color"))
		{
			theAnim.go.renderer.material.SetColor("_Color", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_TintColor"))
		{
			theAnim.go.renderer.material.SetColor("_TintColor", theAnim.currentValue);
		}
		else if (theAnim.go.renderer.material.HasProperty("_MainColor"))
		{
			theAnim.go.renderer.material.SetColor("_MainColor", theAnim.currentValue);
		}
	}

	// Token: 0x04001B51 RID: 6993
	public static ArrayList animationList = new ArrayList();

	// Token: 0x04001B52 RID: 6994
	private static GameObject _fadeRendererGameObject;

	// Token: 0x020003AE RID: 942
	public class FadeRendererColor
	{
		// Token: 0x06001905 RID: 6405 RVA: 0x00010B10 File Offset: 0x0000ED10
		public void End()
		{
			this.currentValue = this.endValue;
			FadeRenderer.UpdateRenderer(this);
			FadeRenderer.animationList.Remove(this);
		}

		// Token: 0x04001B53 RID: 6995
		public GameObject go;

		// Token: 0x04001B54 RID: 6996
		public Color startValue;

		// Token: 0x04001B55 RID: 6997
		public Color currentValue;

		// Token: 0x04001B56 RID: 6998
		public Color endValue;

		// Token: 0x04001B57 RID: 6999
		public float startTime;

		// Token: 0x04001B58 RID: 7000
		public float realStartTime;

		// Token: 0x04001B59 RID: 7001
		public float currentTime;

		// Token: 0x04001B5A RID: 7002
		public float endTime;

		// Token: 0x04001B5B RID: 7003
		public float realEndTime;

		// Token: 0x04001B5C RID: 7004
		public EZAnimation.EASING_TYPE easing;

		// Token: 0x04001B5D RID: 7005
		public bool useRealTime;
	}
}
