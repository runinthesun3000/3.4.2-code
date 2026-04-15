using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000260 RID: 608
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Popup List")]
public class UIPopupList : MonoBehaviour
{
	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000F64 RID: 3940 RVA: 0x0000EF01 File Offset: 0x0000D101
	public bool isOpen
	{
		get
		{
			return this.mChild != null;
		}
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0000EF0F File Offset: 0x0000D10F
	// (set) Token: 0x06000F66 RID: 3942 RVA: 0x00047284 File Offset: 0x00045484
	public string selection
	{
		get
		{
			return this.mSelectedItem;
		}
		set
		{
			if (this.mSelectedItem != value)
			{
				this.mSelectedItem = value;
				if (this.textLabel != null)
				{
					this.textLabel.text = ((!this.isLocalized) ? value : Localization.Localize(value));
				}
				UIPopupList.current = this;
				if (this.onSelectionChange != null)
				{
					this.onSelectionChange(this.mSelectedItem);
				}
				if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName) && Application.isPlaying)
				{
					this.eventReceiver.SendMessage(this.functionName, this.mSelectedItem, SendMessageOptions.DontRequireReceiver);
				}
				UIPopupList.current = null;
			}
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00047348 File Offset: 0x00045548
	// (set) Token: 0x06000F68 RID: 3944 RVA: 0x00047374 File Offset: 0x00045574
	private bool handleEvents
	{
		get
		{
			UIButtonKeys component = base.GetComponent<UIButtonKeys>();
			return component == null || !component.enabled;
		}
		set
		{
			UIButtonKeys component = base.GetComponent<UIButtonKeys>();
			if (component != null)
			{
				component.enabled = !value;
			}
		}
	}

	// Token: 0x06000F69 RID: 3945 RVA: 0x000473A0 File Offset: 0x000455A0
	private void Start()
	{
		if (string.IsNullOrEmpty(this.mSelectedItem))
		{
			if (this.items.Count > 0)
			{
				this.selection = this.items[0];
			}
		}
		else
		{
			string text = this.mSelectedItem;
			this.mSelectedItem = null;
			this.selection = text;
		}
	}

	// Token: 0x06000F6A RID: 3946 RVA: 0x0000EF17 File Offset: 0x0000D117
	private void OnLocalize(Localization loc)
	{
		if (this.isLocalized && this.textLabel != null)
		{
			this.textLabel.text = loc.Get(this.mSelectedItem);
		}
	}

	// Token: 0x06000F6B RID: 3947 RVA: 0x000473FC File Offset: 0x000455FC
	private void Highlight(UILabel lbl, bool instant)
	{
		if (this.mHighlight != null)
		{
			TweenPosition component = lbl.GetComponent<TweenPosition>();
			if (component != null && component.enabled)
			{
				return;
			}
			this.mHighlightedLabel = lbl;
			UIAtlas.Sprite atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float num = atlasSprite.inner.xMin - atlasSprite.outer.xMin;
			float num2 = atlasSprite.inner.yMin - atlasSprite.outer.yMin;
			Vector3 vector = lbl.cachedTransform.localPosition + new Vector3(-num, num2, 0f);
			if (instant || !this.isAnimated)
			{
				this.mHighlight.cachedTransform.localPosition = vector;
			}
			else
			{
				TweenPosition.Begin(this.mHighlight.gameObject, 0.1f, vector).method = UITweener.Method.EaseOut;
			}
		}
	}

	// Token: 0x06000F6C RID: 3948 RVA: 0x000474E8 File Offset: 0x000456E8
	private void OnItemHover(GameObject go, bool isOver)
	{
		if (isOver)
		{
			UILabel component = go.GetComponent<UILabel>();
			this.Highlight(component, false);
		}
	}

	// Token: 0x06000F6D RID: 3949 RVA: 0x0004750C File Offset: 0x0004570C
	private void Select(UILabel lbl, bool instant)
	{
		this.Highlight(lbl, instant);
		UIEventListener component = lbl.gameObject.GetComponent<UIEventListener>();
		this.selection = component.parameter as string;
		UIButtonSound[] components = base.GetComponents<UIButtonSound>();
		int i = 0;
		int num = components.Length;
		while (i < num)
		{
			UIButtonSound uibuttonSound = components[i];
			if (uibuttonSound.trigger == UIButtonSound.Trigger.OnClick)
			{
				NGUITools.PlaySound(uibuttonSound.audioClip, uibuttonSound.volume, 1f);
			}
			i++;
		}
	}

	// Token: 0x06000F6E RID: 3950 RVA: 0x0000EF4C File Offset: 0x0000D14C
	private void OnItemPress(GameObject go, bool isPressed)
	{
		if (isPressed)
		{
			this.Select(go.GetComponent<UILabel>(), true);
		}
	}

	// Token: 0x06000F6F RID: 3951 RVA: 0x00047588 File Offset: 0x00045788
	private void OnKey(KeyCode key)
	{
		if (base.enabled && NGUITools.GetActive(base.gameObject) && this.handleEvents)
		{
			int num = this.mLabelList.IndexOf(this.mHighlightedLabel);
			if (key == KeyCode.UpArrow)
			{
				if (num > 0)
				{
					this.Select(this.mLabelList[num - 1], false);
				}
			}
			else if (key == KeyCode.DownArrow)
			{
				if (num + 1 < this.mLabelList.Count)
				{
					this.Select(this.mLabelList[num + 1], false);
				}
			}
			else if (key == KeyCode.Escape)
			{
				this.OnSelect(false);
			}
		}
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x00047644 File Offset: 0x00045844
	private void OnSelect(bool isSelected)
	{
		if (!isSelected && this.mChild != null)
		{
			this.mLabelList.Clear();
			this.handleEvents = false;
			if (this.isAnimated)
			{
				UIWidget[] componentsInChildren = this.mChild.GetComponentsInChildren<UIWidget>();
				int i = 0;
				int num = componentsInChildren.Length;
				while (i < num)
				{
					UIWidget uiwidget = componentsInChildren[i];
					Color color = uiwidget.color;
					color.a = 0f;
					TweenColor.Begin(uiwidget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
					i++;
				}
				Collider[] componentsInChildren2 = this.mChild.GetComponentsInChildren<Collider>();
				int j = 0;
				int num2 = componentsInChildren2.Length;
				while (j < num2)
				{
					componentsInChildren2[j].enabled = false;
					j++;
				}
				UpdateManager.AddDestroy(this.mChild, 0.15f);
			}
			else
			{
				global::UnityEngine.Object.Destroy(this.mChild);
			}
			this.mBackground = null;
			this.mHighlight = null;
			this.mChild = null;
		}
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x00047744 File Offset: 0x00045944
	private void AnimateColor(UIWidget widget)
	{
		Color color = widget.color;
		widget.color = new Color(color.r, color.g, color.b, 0f);
		TweenColor.Begin(widget.gameObject, 0.15f, color).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06000F72 RID: 3954 RVA: 0x00047794 File Offset: 0x00045994
	private void AnimatePosition(UIWidget widget, bool placeAbove, float bottom)
	{
		Vector3 localPosition = widget.cachedTransform.localPosition;
		Vector3 vector = ((!placeAbove) ? new Vector3(localPosition.x, 0f, localPosition.z) : new Vector3(localPosition.x, bottom, localPosition.z));
		widget.cachedTransform.localPosition = vector;
		GameObject gameObject = widget.gameObject;
		TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
	}

	// Token: 0x06000F73 RID: 3955 RVA: 0x0004780C File Offset: 0x00045A0C
	private void AnimateScale(UIWidget widget, bool placeAbove, float bottom)
	{
		GameObject gameObject = widget.gameObject;
		Transform cachedTransform = widget.cachedTransform;
		float num = (float)this.font.size * this.textScale + this.mBgBorder * 2f;
		Vector3 localScale = cachedTransform.localScale;
		cachedTransform.localScale = new Vector3(localScale.x, num, localScale.z);
		TweenScale.Begin(gameObject, 0.15f, localScale).method = UITweener.Method.EaseOut;
		if (placeAbove)
		{
			Vector3 localPosition = cachedTransform.localPosition;
			cachedTransform.localPosition = new Vector3(localPosition.x, localPosition.y - localScale.y + num, localPosition.z);
			TweenPosition.Begin(gameObject, 0.15f, localPosition).method = UITweener.Method.EaseOut;
		}
	}

	// Token: 0x06000F74 RID: 3956 RVA: 0x0000EF61 File Offset: 0x0000D161
	private void Animate(UIWidget widget, bool placeAbove, float bottom)
	{
		this.AnimateColor(widget);
		this.AnimatePosition(widget, placeAbove, bottom);
	}

	// Token: 0x06000F75 RID: 3957 RVA: 0x000478C8 File Offset: 0x00045AC8
	private void OnClick()
	{
		if (this.mChild == null && this.atlas != null && this.font != null && this.items.Count > 0)
		{
			this.mLabelList.Clear();
			this.handleEvents = true;
			if (this.mPanel == null)
			{
				this.mPanel = UIPanel.Find(base.transform, true);
			}
			Transform transform = base.transform;
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(transform.parent, transform);
			this.mChild = new GameObject("Drop-down List");
			this.mChild.layer = base.gameObject.layer;
			Transform transform2 = this.mChild.transform;
			transform2.parent = transform.parent;
			transform2.localPosition = bounds.min;
			transform2.localRotation = Quaternion.identity;
			transform2.localScale = Vector3.one;
			this.mBackground = NGUITools.AddSprite(this.mChild, this.atlas, this.backgroundSprite);
			this.mBackground.pivot = UIWidget.Pivot.TopLeft;
			this.mBackground.depth = NGUITools.CalculateNextDepth(this.mPanel.gameObject);
			this.mBackground.color = this.backgroundColor;
			Vector4 border = this.mBackground.border;
			this.mBgBorder = border.y;
			this.mBackground.cachedTransform.localPosition = new Vector3(0f, border.y, 0f);
			this.mHighlight = NGUITools.AddSprite(this.mChild, this.atlas, this.highlightSprite);
			this.mHighlight.pivot = UIWidget.Pivot.TopLeft;
			this.mHighlight.color = this.highlightColor;
			UIAtlas.Sprite atlasSprite = this.mHighlight.GetAtlasSprite();
			if (atlasSprite == null)
			{
				return;
			}
			float num = atlasSprite.inner.yMin - atlasSprite.outer.yMin;
			float num2 = (float)this.font.size * this.font.pixelSize * this.textScale;
			float num3 = 0f;
			float num4 = -this.padding.y;
			List<UILabel> list = new List<UILabel>();
			int i = 0;
			int count = this.items.Count;
			while (i < count)
			{
				string text = this.items[i];
				UILabel uilabel = NGUITools.AddWidget<UILabel>(this.mChild);
				uilabel.pivot = UIWidget.Pivot.TopLeft;
				uilabel.font = this.font;
				uilabel.text = ((!this.isLocalized || !(Localization.instance != null)) ? text : Localization.instance.Get(text));
				uilabel.color = this.textColor;
				uilabel.cachedTransform.localPosition = new Vector3(border.x + this.padding.x, num4, -0.01f);
				uilabel.MakePixelPerfect();
				if (this.textScale != 1f)
				{
					Vector3 localScale = uilabel.cachedTransform.localScale;
					uilabel.cachedTransform.localScale = localScale * this.textScale;
				}
				list.Add(uilabel);
				num4 -= num2;
				num4 -= this.padding.y;
				num3 = Mathf.Max(num3, uilabel.relativeSize.x * num2);
				UIEventListener uieventListener = UIEventListener.Get(uilabel.gameObject);
				uieventListener.onHover = new UIEventListener.BoolDelegate(this.OnItemHover);
				uieventListener.onPress = new UIEventListener.BoolDelegate(this.OnItemPress);
				uieventListener.parameter = text;
				if (this.mSelectedItem == text)
				{
					this.Highlight(uilabel, true);
				}
				this.mLabelList.Add(uilabel);
				i++;
			}
			num3 = Mathf.Max(num3, bounds.size.x - (border.x + this.padding.x) * 2f);
			Vector3 vector = new Vector3(num3 * 0.5f / num2, -0.5f, 0f);
			Vector3 vector2 = new Vector3(num3 / num2, (num2 + this.padding.y) / num2, 1f);
			int j = 0;
			int count2 = list.Count;
			while (j < count2)
			{
				UILabel uilabel2 = list[j];
				BoxCollider boxCollider = NGUITools.AddWidgetCollider(uilabel2.gameObject);
				vector.z = boxCollider.center.z;
				boxCollider.center = vector;
				boxCollider.size = vector2;
				j++;
			}
			num3 += (border.x + this.padding.x) * 2f;
			num4 -= border.y;
			this.mBackground.cachedTransform.localScale = new Vector3(num3, -num4 + border.y, 1f);
			this.mHighlight.cachedTransform.localScale = new Vector3(num3 - (border.x + this.padding.x) * 2f + (atlasSprite.inner.xMin - atlasSprite.outer.xMin) * 2f, num2 + num * 2f, 1f);
			bool flag = this.position == UIPopupList.Position.Above;
			if (this.position == UIPopupList.Position.Auto)
			{
				UICamera uicamera = UICamera.FindCameraForLayer(base.gameObject.layer);
				if (uicamera != null)
				{
					flag = uicamera.cachedCamera.WorldToViewportPoint(transform.position).y < 0.5f;
				}
			}
			if (this.isAnimated)
			{
				float num5 = num4 + num2;
				this.Animate(this.mHighlight, flag, num5);
				int k = 0;
				int count3 = list.Count;
				while (k < count3)
				{
					this.Animate(list[k], flag, num5);
					k++;
				}
				this.AnimateColor(this.mBackground);
				this.AnimateScale(this.mBackground, flag, num5);
			}
			if (flag)
			{
				transform2.localPosition = new Vector3(bounds.min.x, bounds.max.y - num4 - border.y, bounds.min.z);
			}
		}
		else
		{
			this.OnSelect(false);
		}
	}

	// Token: 0x04000ACB RID: 2763
	private const float animSpeed = 0.15f;

	// Token: 0x04000ACC RID: 2764
	public static UIPopupList current;

	// Token: 0x04000ACD RID: 2765
	public UIAtlas atlas;

	// Token: 0x04000ACE RID: 2766
	public UIFont font;

	// Token: 0x04000ACF RID: 2767
	public UILabel textLabel;

	// Token: 0x04000AD0 RID: 2768
	public string backgroundSprite;

	// Token: 0x04000AD1 RID: 2769
	public string highlightSprite;

	// Token: 0x04000AD2 RID: 2770
	public UIPopupList.Position position;

	// Token: 0x04000AD3 RID: 2771
	public List<string> items = new List<string>();

	// Token: 0x04000AD4 RID: 2772
	public Vector2 padding = new Vector3(4f, 4f);

	// Token: 0x04000AD5 RID: 2773
	public float textScale = 1f;

	// Token: 0x04000AD6 RID: 2774
	public Color textColor = Color.white;

	// Token: 0x04000AD7 RID: 2775
	public Color backgroundColor = Color.white;

	// Token: 0x04000AD8 RID: 2776
	public Color highlightColor = new Color(0.596078455f, 1f, 0.2f, 1f);

	// Token: 0x04000AD9 RID: 2777
	public bool isAnimated = true;

	// Token: 0x04000ADA RID: 2778
	public bool isLocalized;

	// Token: 0x04000ADB RID: 2779
	public GameObject eventReceiver;

	// Token: 0x04000ADC RID: 2780
	public string functionName = "OnSelectionChange";

	// Token: 0x04000ADD RID: 2781
	public UIPopupList.OnSelectionChange onSelectionChange;

	// Token: 0x04000ADE RID: 2782
	[HideInInspector]
	[SerializeField]
	private string mSelectedItem;

	// Token: 0x04000ADF RID: 2783
	private UIPanel mPanel;

	// Token: 0x04000AE0 RID: 2784
	private GameObject mChild;

	// Token: 0x04000AE1 RID: 2785
	private UISprite mBackground;

	// Token: 0x04000AE2 RID: 2786
	private UISprite mHighlight;

	// Token: 0x04000AE3 RID: 2787
	private UILabel mHighlightedLabel;

	// Token: 0x04000AE4 RID: 2788
	private List<UILabel> mLabelList = new List<UILabel>();

	// Token: 0x04000AE5 RID: 2789
	private float mBgBorder;

	// Token: 0x02000261 RID: 609
	public enum Position
	{
		// Token: 0x04000AE7 RID: 2791
		Auto,
		// Token: 0x04000AE8 RID: 2792
		Above,
		// Token: 0x04000AE9 RID: 2793
		Below
	}

	// Token: 0x02000262 RID: 610
	// (Invoke) Token: 0x06000F77 RID: 3959
	public delegate void OnSelectionChange(string item);
}
