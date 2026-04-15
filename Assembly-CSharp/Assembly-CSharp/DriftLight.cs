using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x0200019E RID: 414
public class DriftLight : MonoBehaviour
{
	// Token: 0x06000962 RID: 2402 RVA: 0x000089BE File Offset: 0x00006BBE
	private void Start()
	{
		this._thisSprite = base.gameObject.GetComponent<UISprite>();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x000089DC File Offset: 0x00006BDC
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, this.lightNumber.ToString(), typeof(SequenceEvent_DriftLightsMessage));
		}
	}

	// Token: 0x04000A2C RID: 2604
	private UISprite _thisSprite;

	// Token: 0x04000A2D RID: 2605
	public Color _onColor;

	// Token: 0x04000A2E RID: 2606
	public int lightNumber;
}
