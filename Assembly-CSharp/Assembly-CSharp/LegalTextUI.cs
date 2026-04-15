using System;
using EB;
using UnityEngine;

// Token: 0x020002BC RID: 700
public class LegalTextUI : MonoBehaviour
{
	// Token: 0x060011B7 RID: 4535 RVA: 0x00070770 File Offset: 0x0006E970
	private void Start()
	{
		Vector3 vector = this.labelReciever.transform.localPosition - new Vector3(0f, 50f, 0f);
		foreach (object obj in Enum.GetValues(typeof(LegalTextUI.LEGAL_TYPE)))
		{
			LegalTextUI.LEGAL_TYPE legal_TYPE = (LegalTextUI.LEGAL_TYPE)((int)obj);
			GameObject gameObject = (GameObject)global::UnityEngine.Object.Instantiate(this.labelReciever);
			gameObject.transform.parent = this.labelReciever.transform.parent;
			gameObject.transform.localScale = this.labelReciever.transform.localScale;
			UILabel uilabel = Util.FindComponent<UILabel>(gameObject);
			uilabel.text = ((!global::EB.Version.IsCountryUS()) ? ("ID_UI_LEGAL_" + legal_TYPE) : ("ID_UI_LEGAL_US_" + legal_TYPE));
			switch (legal_TYPE)
			{
			case LegalTextUI.LEGAL_TYPE.BMW:
				gameObject.transform.localPosition = vector;
				this.BMW.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.BMW.transform.localScale.y * 0.5f + 30f - 20f, 0f);
				vector = this.BMW.transform.localPosition - new Vector3(0f, this.BMW.transform.localScale.y + 35f - 30f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.FORD:
				gameObject.transform.localPosition = vector;
				this.ford.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.ford.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.ford.transform.localPosition - new Vector3(0f, this.ford.transform.localScale.y + 35f, 0f);
				break;
			case LegalTextUI.LEGAL_TYPE.DODGE:
			{
				float num = this.innerBG.transform.localScale.x / 4f;
				gameObject.transform.localPosition = vector;
				this.Dodge.transform.localPosition = vector - new Vector3(-num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				this.Srt_Dodge.transform.localPosition = vector - new Vector3(num, uilabel.relativeSize.y + this.Dodge.transform.localScale.y * 0.5f + 30f, 0f);
				vector = this.Dodge.transform.localPosition - new Vector3(num, this.Dodge.transform.localScale.y + 35f, 0f);
				break;
			}
			case LegalTextUI.LEGAL_TYPE.HONDA:
				gameObject.transform.localPosition = vector;
				this.Honda.transform.localPosition = vector - new Vector3(0f, uilabel.relativeSize.y + this.Honda.transform.localScale.y * 0.5f + 30f + 40f, 0f);
				vector = this.Honda.transform.localPosition - new Vector3(0f, this.Honda.transform.localScale.y + 35f, 0f);
				break;
			default:
				gameObject.transform.localPosition = vector;
				vector -= new Vector3(0f, uilabel.relativeSize.y + 35f + 30f + 20f, 0f);
				break;
			}
			this.SetBounds(gameObject);
		}
		this.ShowOptionsUI(false);
	}

	// Token: 0x060011B8 RID: 4536 RVA: 0x00070C50 File Offset: 0x0006EE50
	private void ShowOptionsUI(bool active)
	{
		if (this.Options == null)
		{
			this.Options = Util.GetObjectExactMatch(base.transform.parent.gameObject, "OptionsUI");
			this.children = this.Options.GetComponentsInChildren<Transform>();
		}
		foreach (Transform transform in this.children)
		{
			if (!transform.name.Contains("Clone") && transform.name != "OptionsUI" && !transform.name.Contains("BG"))
			{
				transform.gameObject.SetActive(active);
			}
		}
	}

	// Token: 0x060011B9 RID: 4537 RVA: 0x00070D0C File Offset: 0x0006EF0C
	private void SetBounds(GameObject obj)
	{
		BoxCollider component = obj.GetComponent<BoxCollider>();
		Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(obj.transform);
		component.center = new Vector3(bounds.center.x, bounds.center.y, 0f);
		component.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
	}

	// Token: 0x060011BA RID: 4538 RVA: 0x0000D325 File Offset: 0x0000B525
	private void OnBackClicked()
	{
		this.ShowOptionsUI(true);
		ScreenManager.Instance.CloseScreen();
	}

	// Token: 0x040012AA RID: 4778
	private const float LEGAL_ITEM_SPACING = 35f;

	// Token: 0x040012AB RID: 4779
	private const float TEXT_ICON_SPACING = 30f;

	// Token: 0x040012AC RID: 4780
	public GameObject labelReciever;

	// Token: 0x040012AD RID: 4781
	public UITexture ford;

	// Token: 0x040012AE RID: 4782
	public UITexture BMW;

	// Token: 0x040012AF RID: 4783
	public UITexture Honda;

	// Token: 0x040012B0 RID: 4784
	public UITexture Dodge;

	// Token: 0x040012B1 RID: 4785
	public UITexture Srt_Dodge;

	// Token: 0x040012B2 RID: 4786
	public GameObject innerBG;

	// Token: 0x040012B3 RID: 4787
	private GameObject Options;

	// Token: 0x040012B4 RID: 4788
	private Transform[] children;

	// Token: 0x020002BD RID: 701
	private enum LEGAL_TYPE
	{
		// Token: 0x040012B6 RID: 4790
		BMW,
		// Token: 0x040012B7 RID: 4791
		FORD,
		// Token: 0x040012B8 RID: 4792
		DODGE,
		// Token: 0x040012B9 RID: 4793
		HONDA,
		// Token: 0x040012BA RID: 4794
		FF6,
		// Token: 0x040012BB RID: 4795
		REV
	}
}
