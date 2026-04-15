using System;
using UnityEngine;

// Token: 0x02000268 RID: 616
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Interaction/Slider")]
public class UISlider : IgnoreTimeScale
{
	// Token: 0x1700020F RID: 527
	// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0000F183 File Offset: 0x0000D383
	// (set) Token: 0x06000FA6 RID: 4006 RVA: 0x0000F18B File Offset: 0x0000D38B
	public float sliderValue
	{
		get
		{
			return this.mStepValue;
		}
		set
		{
			this.Set(value, false);
		}
	}

	// Token: 0x06000FA7 RID: 4007 RVA: 0x00048A40 File Offset: 0x00046C40
	private void Init()
	{
		this.mInitDone = true;
		if (this.foreground != null)
		{
			this.mFGWidget = this.foreground.GetComponent<UIWidget>();
			this.mFGFilled = ((!(this.mFGWidget != null)) ? null : (this.mFGWidget as UIFilledSprite));
			this.mFGTrans = this.foreground.transform;
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.foreground.localScale;
			}
		}
		else if (this.mCol != null)
		{
			if (this.fullSize == Vector2.zero)
			{
				this.fullSize = this.mCol.size;
			}
		}
		else
		{
			Debug.LogWarning("UISlider expected to find a foreground object or a box collider to work with", this);
		}
	}

	// Token: 0x06000FA8 RID: 4008 RVA: 0x0000F195 File Offset: 0x0000D395
	private void Awake()
	{
		this.mTrans = base.transform;
		this.mCol = base.collider as BoxCollider;
	}

	// Token: 0x06000FA9 RID: 4009 RVA: 0x00048B2C File Offset: 0x00046D2C
	private void Start()
	{
		this.Init();
		if (Application.isPlaying && this.thumb != null && this.thumb.collider != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.thumb.gameObject);
			UIEventListener uieventListener2 = uieventListener;
			uieventListener2.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener2.onPress, new UIEventListener.BoolDelegate(this.OnPressThumb));
			UIEventListener uieventListener3 = uieventListener;
			uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDragThumb));
		}
		this.Set(this.rawValue, true);
	}

	// Token: 0x06000FAA RID: 4010 RVA: 0x0000F1B4 File Offset: 0x0000D3B4
	private void OnPress(bool pressed)
	{
		if (pressed && UICamera.currentTouchID != -100)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06000FAB RID: 4011 RVA: 0x0000F1CE File Offset: 0x0000D3CE
	private void OnDrag(Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06000FAC RID: 4012 RVA: 0x0000F1D6 File Offset: 0x0000D3D6
	private void OnPressThumb(GameObject go, bool pressed)
	{
		if (pressed)
		{
			this.UpdateDrag();
		}
	}

	// Token: 0x06000FAD RID: 4013 RVA: 0x0000F1CE File Offset: 0x0000D3CE
	private void OnDragThumb(GameObject go, Vector2 delta)
	{
		this.UpdateDrag();
	}

	// Token: 0x06000FAE RID: 4014 RVA: 0x00048BD4 File Offset: 0x00046DD4
	private void OnKey(KeyCode key)
	{
		float num = (((float)this.numberOfSteps <= 1f) ? 0.125f : (1f / (float)(this.numberOfSteps - 1)));
		if (this.direction == UISlider.Direction.Horizontal)
		{
			if (key == KeyCode.LeftArrow)
			{
				this.Set(this.rawValue - num, false);
			}
			else if (key == KeyCode.RightArrow)
			{
				this.Set(this.rawValue + num, false);
			}
		}
		else if (key == KeyCode.DownArrow)
		{
			this.Set(this.rawValue - num, false);
		}
		else if (key == KeyCode.UpArrow)
		{
			this.Set(this.rawValue + num, false);
		}
	}

	// Token: 0x06000FAF RID: 4015 RVA: 0x00048C90 File Offset: 0x00046E90
	private void UpdateDrag()
	{
		if (this.mCol == null || UICamera.currentCamera == null || UICamera.currentTouch == null)
		{
			return;
		}
		UICamera.currentTouch.clickNotification = UICamera.ClickNotification.None;
		Ray ray = UICamera.currentCamera.ScreenPointToRay(UICamera.currentTouch.pos);
		Plane plane = new Plane(this.mTrans.rotation * Vector3.back, this.mTrans.position);
		float num;
		if (!plane.Raycast(ray, out num))
		{
			return;
		}
		Vector3 vector = this.mTrans.localPosition + this.mCol.center - this.mCol.extents;
		Vector3 vector2 = this.mTrans.localPosition - vector;
		Vector3 vector3 = this.mTrans.InverseTransformPoint(ray.GetPoint(num));
		Vector3 vector4 = vector3 + vector2;
		this.Set((this.direction != UISlider.Direction.Horizontal) ? (vector4.y / this.mCol.size.y) : (vector4.x / this.mCol.size.x), false);
	}

	// Token: 0x06000FB0 RID: 4016 RVA: 0x00048DD4 File Offset: 0x00046FD4
	private void Set(float input, bool force)
	{
		if (!this.mInitDone)
		{
			this.Init();
		}
		float num = Mathf.Clamp01(input);
		if (num < 0.001f)
		{
			num = 0f;
		}
		this.rawValue = num;
		if (this.numberOfSteps > 1)
		{
			num = Mathf.Round(num * (float)(this.numberOfSteps - 1)) / (float)(this.numberOfSteps - 1);
		}
		if (force || this.mStepValue != num)
		{
			this.mStepValue = num;
			Vector3 vector = this.fullSize;
			if (this.direction == UISlider.Direction.Horizontal)
			{
				vector.x *= this.mStepValue;
			}
			else
			{
				vector.y *= this.mStepValue;
			}
			if (this.mFGFilled != null)
			{
				this.mFGFilled.fillAmount = this.mStepValue;
			}
			else if (this.foreground != null)
			{
				this.mFGTrans.localScale = vector;
				if (this.mFGWidget != null)
				{
					if (num > 0.001f)
					{
						this.mFGWidget.enabled = true;
						this.mFGWidget.MarkAsChanged();
					}
					else
					{
						this.mFGWidget.enabled = false;
					}
				}
			}
			if (this.thumb != null)
			{
				Vector3 localPosition = this.thumb.localPosition;
				if (this.mFGFilled != null)
				{
					if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Horizontal)
					{
						localPosition.x = ((!this.mFGFilled.invert) ? vector.x : (this.fullSize.x - vector.x));
					}
					else if (this.mFGFilled.fillDirection == UIFilledSprite.FillDirection.Vertical)
					{
						localPosition.y = ((!this.mFGFilled.invert) ? vector.y : (this.fullSize.y - vector.y));
					}
					else
					{
						Debug.LogWarning("Slider thumb is only supported with Horizontal or Vertical fill direction", this);
					}
				}
				else if (this.direction == UISlider.Direction.Horizontal)
				{
					localPosition.x = vector.x;
				}
				else
				{
					localPosition.y = vector.y;
				}
				this.thumb.localPosition = localPosition;
			}
			if (this.eventReceiver != null && !string.IsNullOrEmpty(this.functionName) && Application.isPlaying)
			{
				UISlider.current = this;
				this.eventReceiver.SendMessage(this.functionName, this.mStepValue, SendMessageOptions.DontRequireReceiver);
				UISlider.current = null;
			}
			if (this.onValueChange != null)
			{
				this.onValueChange(this.mStepValue);
			}
		}
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
	public void ForceUpdate()
	{
		this.Set(this.rawValue, true);
	}

	// Token: 0x04000AFC RID: 2812
	public static UISlider current;

	// Token: 0x04000AFD RID: 2813
	public Transform foreground;

	// Token: 0x04000AFE RID: 2814
	public Transform thumb;

	// Token: 0x04000AFF RID: 2815
	public UISlider.Direction direction;

	// Token: 0x04000B00 RID: 2816
	public Vector2 fullSize = Vector2.zero;

	// Token: 0x04000B01 RID: 2817
	public GameObject eventReceiver;

	// Token: 0x04000B02 RID: 2818
	public string functionName = "OnSliderChange";

	// Token: 0x04000B03 RID: 2819
	public UISlider.OnValueChange onValueChange;

	// Token: 0x04000B04 RID: 2820
	public int numberOfSteps;

	// Token: 0x04000B05 RID: 2821
	[HideInInspector]
	[SerializeField]
	private float rawValue = 1f;

	// Token: 0x04000B06 RID: 2822
	private float mStepValue = 1f;

	// Token: 0x04000B07 RID: 2823
	private BoxCollider mCol;

	// Token: 0x04000B08 RID: 2824
	private Transform mTrans;

	// Token: 0x04000B09 RID: 2825
	private Transform mFGTrans;

	// Token: 0x04000B0A RID: 2826
	private UIWidget mFGWidget;

	// Token: 0x04000B0B RID: 2827
	private UIFilledSprite mFGFilled;

	// Token: 0x04000B0C RID: 2828
	private bool mInitDone;

	// Token: 0x02000269 RID: 617
	public enum Direction
	{
		// Token: 0x04000B0E RID: 2830
		Horizontal,
		// Token: 0x04000B0F RID: 2831
		Vertical
	}

	// Token: 0x0200026A RID: 618
	// (Invoke) Token: 0x06000FB3 RID: 4019
	public delegate void OnValueChange(float val);
}
