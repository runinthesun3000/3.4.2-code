using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200038A RID: 906
public class UITutorialArrow : MonoBehaviour
{
	// Token: 0x06001819 RID: 6169 RVA: 0x000102F2 File Offset: 0x0000E4F2
	public void ShowArrow()
	{
		this.isArrowActive = true;
		this.DoShowArrow();
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x000A2E88 File Offset: 0x000A1088
	public void DoShowArrow()
	{
		if (this.isArrowAllowed)
		{
			if (this.arrow == null)
			{
				this.arrow = base.gameObject.AddComponent<BigArrow>();
				this.arrow.arrowAssetPath = this.arrowAssetPath;
				this.arrow.SetArrowType(this.arrowType);
				this.arrow.transform.position = base.gameObject.transform.position;
				this.arrow.SetOffset(this.offset.x, this.offset.y, this.offset.z);
				this.arrow.SetAngle(this.angle);
				this.arrow.SetUIParent(base.gameObject);
				this.arrow.SetCallback(new global::EB.Action(this.OnClickedFromArrow));
			}
		}
		else
		{
			this.DoHideArrow();
		}
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x00002A75 File Offset: 0x00000C75
	public void OnClickedFromArrow()
	{
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x00010301 File Offset: 0x0000E501
	public void Start()
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x00010314 File Offset: 0x0000E514
	public void HideArrow()
	{
		this.isArrowActive = false;
		this.DoHideArrow();
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x00010323 File Offset: 0x0000E523
	public void DoHideArrow()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x00010301 File Offset: 0x0000E501
	public void OnUILayerChange(bool state)
	{
		TutorialManager.Instance.RegisterArrow(this.tutorialId, this);
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x00010330 File Offset: 0x0000E530
	public void OnDestroy()
	{
		this.HideArrow();
		if (TutorialManager.Instance != null)
		{
			TutorialManager.Instance.UnRegisterArrow(this.tutorialId, this);
		}
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x00010359 File Offset: 0x0000E559
	public void OnPress(bool down)
	{
		if (down)
		{
			global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonPressed));
		}
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x0001037C File Offset: 0x0000E57C
	public void OnClick()
	{
		global::EB.Sequence.Component.Activate(base.gameObject, this.tutorialId, typeof(SequenceEvent_OnButtonClick));
	}

	// Token: 0x04001A58 RID: 6744
	public string tutorialId = string.Empty;

	// Token: 0x04001A59 RID: 6745
	private BigArrow arrow;

	// Token: 0x04001A5A RID: 6746
	public Vector3 offset = Vector3.zero;

	// Token: 0x04001A5B RID: 6747
	public float angle;

	// Token: 0x04001A5C RID: 6748
	public bool isArrowActive;

	// Token: 0x04001A5D RID: 6749
	public bool isArrowAllowed = true;

	// Token: 0x04001A5E RID: 6750
	public BigArrow.ArrowType arrowType = BigArrow.ArrowType.UI;

	// Token: 0x04001A5F RID: 6751
	public string arrowAssetPath = "UI/BigArrow";
}
