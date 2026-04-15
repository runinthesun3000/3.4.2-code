using System;
using UnityEngine;

// Token: 0x020001A0 RID: 416
public class SendOnCollisionMessage : MonoBehaviour
{
	// Token: 0x06000967 RID: 2407 RVA: 0x00008A26 File Offset: 0x00006C26
	private void OnTriggerEnter(Collider collider)
	{
		this.SendCollisionMessage(collider.gameObject);
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x00008A34 File Offset: 0x00006C34
	private void OnCollisionEnter(Collision collision)
	{
		this.SendCollisionMessage(collision.gameObject);
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x00008A42 File Offset: 0x00006C42
	private void SendCollisionMessage(GameObject gameObj)
	{
		if (this._receiver == null || this._methodName.Equals(string.Empty))
		{
			return;
		}
		this._receiver.SendMessage(this._methodName, gameObj);
	}

	// Token: 0x04000A2F RID: 2607
	public GameObject _receiver;

	// Token: 0x04000A30 RID: 2608
	public string _methodName = string.Empty;
}
