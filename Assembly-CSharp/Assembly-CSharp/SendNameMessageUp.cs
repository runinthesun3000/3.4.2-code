using System;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class SendNameMessageUp : MonoBehaviour
{
	// Token: 0x060000CC RID: 204 RVA: 0x000135E8 File Offset: 0x000117E8
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name);
		}
		else if (col.gameObject.tag == "AI")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name + "AI");
		}
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00013674 File Offset: 0x00011874
	private void OnCollisionEnter(Collision col)
	{
		if (col.gameObject.tag == "Player")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name);
		}
		else if (col.gameObject.tag == "AI")
		{
			base.transform.root.gameObject.SendMessage(base.gameObject.name + "AI");
		}
	}
}
