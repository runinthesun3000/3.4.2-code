using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200037E RID: 894
public class BigArrow : MonoBehaviour
{
	// Token: 0x060017C1 RID: 6081 RVA: 0x000A0A34 File Offset: 0x0009EC34
	private IEnumerator Start()
	{
		GameObject prefab = null;
		yield return Assets.LoadAsync(this.arrowAssetPath, typeof(GameObject), delegate(global::UnityEngine.Object asset)
		{
			prefab = (GameObject)asset;
		});
		this.arrow = (GameObject)global::UnityEngine.Object.Instantiate(prefab, Vector3.zero, Quaternion.identity);
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.parent = base.gameObject.transform;
		}
		else
		{
			GameObject uiPanel = Util.GetObject(ScreenManager.Instance.gameObject, "Panel");
			this.arrow.transform.parent = uiPanel.transform;
			this.uiCamera = NGUITools.FindCameraForLayer(uiPanel.layer);
		}
		this.arrow.transform.localPosition = Vector3.zero;
		if (this.arrowType == BigArrow.ArrowType.UI)
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		else
		{
			this.arrow.transform.localScale = Vector3.one * 1f;
		}
		this.RefreshArrowProperties();
		global::UnityEngine.Object.DontDestroyOnLoad(this.arrow);
		yield break;
	}

	// Token: 0x060017C2 RID: 6082 RVA: 0x000100E9 File Offset: 0x0000E2E9
	private void OnClicked(object context)
	{
		if (this.callback != null)
		{
			this.callback();
		}
	}

	// Token: 0x060017C3 RID: 6083 RVA: 0x00010101 File Offset: 0x0000E301
	public void SetCallback(global::EB.Action user)
	{
		this.callback = user;
	}

	// Token: 0x060017C4 RID: 6084 RVA: 0x0001010A File Offset: 0x0000E30A
	public void SetUIParent(GameObject go)
	{
		this.uiParent = go;
	}

	// Token: 0x060017C5 RID: 6085 RVA: 0x000A0A50 File Offset: 0x0009EC50
	private Vector3 WorldToScreen(Vector3 pos)
	{
		Vector3 vector = Camera.main.WorldToViewportPoint(pos);
		return this.uiCamera.ViewportToWorldPoint(vector);
	}

	// Token: 0x060017C6 RID: 6086 RVA: 0x000A0A78 File Offset: 0x0009EC78
	private void WorldToScreen(Transform t, Vector3 pos)
	{
		t.position = this.WorldToScreen(pos);
		Vector3 vector = new Vector3((float)((int)t.localPosition.x), (float)((int)t.localPosition.y), 5f);
		t.localPosition = vector;
	}

	// Token: 0x060017C7 RID: 6087 RVA: 0x000A0AC8 File Offset: 0x0009ECC8
	private void RefreshArrowProperties()
	{
		if (this.arrow != null)
		{
			this.amplitude = Tuning.Instance.bigarrow_uiAmplitude;
			this.speed = Tuning.Instance.bigarrow_uiSpeed;
			this.squish = Tuning.Instance.bigarrow_uiSquish;
			if (this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
			}
			else if (this.arrowType == BigArrow.ArrowType.UI)
			{
				this.bounds.y = this.bounds.y - this.arrow.transform.localPosition.y;
				Vector3 vector = new Vector3(0f, 0f, -50f);
				this.arrow.transform.localPosition += vector;
			}
			this.originalScale = this.arrow.transform.localScale;
		}
		this.Update();
	}

	// Token: 0x060017C8 RID: 6088 RVA: 0x00010113 File Offset: 0x0000E313
	private void OnDestroy()
	{
		global::UnityEngine.Object.Destroy(this.arrow);
	}

	// Token: 0x060017C9 RID: 6089 RVA: 0x00010120 File Offset: 0x0000E320
	public void SetArrowType(BigArrow.ArrowType at)
	{
		this.arrowType = at;
	}

	// Token: 0x060017CA RID: 6090 RVA: 0x00010129 File Offset: 0x0000E329
	public void SetOffset(float x, float y, float z)
	{
		this.offset = new Vector3(x, y, z);
	}

	// Token: 0x060017CB RID: 6091 RVA: 0x00010139 File Offset: 0x0000E339
	public void SetAngle(float rot)
	{
		this.angle = rot;
	}

	// Token: 0x060017CC RID: 6092 RVA: 0x000A0BDC File Offset: 0x0009EDDC
	public void Update()
	{
		if (this.arrow != null)
		{
			this.count = global::UnityEngine.Time.realtimeSinceStartup * this.speed;
			Vector3 zero = Vector3.zero;
			zero.x = -Mathf.Sin(this.angle * 0.0174532924f) * 1f;
			zero.y = Mathf.Cos(this.angle * 0.0174532924f) * 1f;
			this.arrow.transform.localRotation = Quaternion.Euler(0f, 0f, this.angle);
			float num = Mathf.Sin(this.count) * this.amplitude;
			float num2 = (1f - Mathf.Sin(this.count)) * this.squish;
			Vector3 zero2 = Vector3.zero;
			zero2.x = num2;
			this.arrow.transform.localScale = this.originalScale + zero2;
			this.animationOffset.x = zero.x * num;
			this.animationOffset.y = zero.y * num;
			if (this.uiParent != null && this.arrowType == BigArrow.ArrowType.World)
			{
				Vector3 position = this.uiParent.transform.position;
				this.WorldToScreen(this.arrow.transform, position + this.offset);
				this.arrow.transform.localPosition = this.arrow.transform.localPosition + this.animationOffset;
			}
			else
			{
				this.arrow.transform.localPosition = this.offset + this.bounds + this.animationOffset;
			}
		}
	}

	// Token: 0x060017CD RID: 6093 RVA: 0x00010142 File Offset: 0x0000E342
	private void OnDrawGizmos()
	{
		if (this.arrow != null)
		{
			Gizmos.DrawSphere(this.arrow.transform.position, 0.1f);
		}
	}

	// Token: 0x040019E5 RID: 6629
	public GameObject arrow;

	// Token: 0x040019E6 RID: 6630
	private Vector3 offset = Vector3.zero;

	// Token: 0x040019E7 RID: 6631
	private Vector3 animationOffset = Vector3.zero;

	// Token: 0x040019E8 RID: 6632
	private Vector3 originalScale = Vector3.zero;

	// Token: 0x040019E9 RID: 6633
	private float count;

	// Token: 0x040019EA RID: 6634
	private float speed = 10f;

	// Token: 0x040019EB RID: 6635
	private float amplitude = 0.1f;

	// Token: 0x040019EC RID: 6636
	private float squish = 1f;

	// Token: 0x040019ED RID: 6637
	private Vector3 bounds = Vector3.zero;

	// Token: 0x040019EE RID: 6638
	private float angle;

	// Token: 0x040019EF RID: 6639
	private GameObject uiParent;

	// Token: 0x040019F0 RID: 6640
	private global::EB.Action callback;

	// Token: 0x040019F1 RID: 6641
	public string arrowAssetPath = string.Empty;

	// Token: 0x040019F2 RID: 6642
	private BigArrow.ArrowType arrowType;

	// Token: 0x040019F3 RID: 6643
	private Camera uiCamera;

	// Token: 0x0200037F RID: 895
	public enum ArrowType
	{
		// Token: 0x040019F5 RID: 6645
		Unknown,
		// Token: 0x040019F6 RID: 6646
		World,
		// Token: 0x040019F7 RID: 6647
		UI
	}
}
