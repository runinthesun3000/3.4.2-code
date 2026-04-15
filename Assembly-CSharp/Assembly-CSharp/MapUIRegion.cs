using System;
using EB;
using UnityEngine;

// Token: 0x020001A9 RID: 425
public class MapUIRegion : MonoBehaviour
{
	// Token: 0x060009AB RID: 2475 RVA: 0x00048450 File Offset: 0x00046650
	private void Start()
	{
		this._focusTarget = new Vector3(this.FocusTarget.x, 106f, this.FocusTarget.y);
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Lock");
		bool flag = MapManager.Instance.IsUnlocked(this.Class);
		if (flag)
		{
			NGUITools.SetActive(objectExactMatch, false);
			Color colorFromClass = MapManager.Instance.GetColorFromClass(this.Class);
			UIUtils.SetWidgetColor(base.gameObject, "bg", new Color(colorFromClass.r, colorFromClass.g, colorFromClass.b, 0.3764706f));
			UIUtils.SetWidgetColor(base.gameObject, "bg_class", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelClass", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelName", colorFromClass);
			UIUtils.SetWidgetColor(base.gameObject, "LabelProgress", colorFromClass);
			GameObject gameObject = base.gameObject;
			string text = "LabelClassNumber";
			int @class = (int)this.Class;
			UIUtils.SetLabelContents(gameObject, text, @class.ToString());
			float num = this.CalculateProgress();
			string text2 = Localizer.Format("ID_UI_MAP_REGION_PROGRESS", new object[] { Mathf.RoundToInt(num * 100f) });
			UIUtils.SetLabelContents(base.gameObject, "LabelProgress", text2);
			GameObject objectExactMatch2 = Util.GetObjectExactMatch(base.gameObject, "progress_fill");
			GameObject objectExactMatch3 = Util.GetObjectExactMatch(base.gameObject, "progress_bg");
			if (objectExactMatch2 != null)
			{
				if (num == 0f)
				{
					NGUITools.SetActive(objectExactMatch2, false);
				}
				else
				{
					NGUITools.SetActive(objectExactMatch2, true);
					UISlicedSprite component = objectExactMatch2.GetComponent<UISlicedSprite>();
					Vector3 localScale = component.transform.localScale;
					component.transform.localScale = new Vector3(localScale.x * num, localScale.y, localScale.z);
				}
			}
		}
		else
		{
			GameObject objectExactMatch4 = Util.GetObjectExactMatch(base.gameObject, "Info");
			NGUITools.SetActive(objectExactMatch4, false);
			NGUITools.SetActive(objectExactMatch, true);
		}
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0004864C File Offset: 0x0004684C
	private float CalculateProgress()
	{
		float num = 0f;
		float num2 = 0f;
		MapElement[] componentsInChildren = MapManager.Instance.transform.GetComponentsInChildren<MapElement>();
		foreach (MapElement mapElement in componentsInChildren)
		{
			if (mapElement.CountsForProgress)
			{
				string mapId = mapElement._mapId;
				if (mapId.StartsWith(MapManager.GetClassPrefix(this.Class)))
				{
					foreach (string text in MapManager.Instance.MapDB.GetMapInfo(mapId).raceIDList)
					{
						if (Profile.Instance.IsRaceWon(text))
						{
							num2 += 1f;
						}
						num += 1f;
					}
				}
			}
		}
		if (num == 0f)
		{
			return 0f;
		}
		return num2 / num;
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x00008DCF File Offset: 0x00006FCF
	private void OnClick(GameObject caller)
	{
		if (MapManager.Instance.IsUnlocked(this.Class))
		{
			base.SendMessageUpwards("ZoomIn", this.Class);
		}
	}

	// Token: 0x04000A6A RID: 2666
	public MapManager.Class Class;

	// Token: 0x04000A6B RID: 2667
	public Color NameColor = Color.white;

	// Token: 0x04000A6C RID: 2668
	public Vector2 FocusTarget;

	// Token: 0x04000A6D RID: 2669
	private Vector3 _focusTarget;
}
