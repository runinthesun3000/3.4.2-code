using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000019 RID: 25
public class Pylon : MonoBehaviour
{
	// Token: 0x060000C2 RID: 194 RVA: 0x000133BC File Offset: 0x000115BC
	private void Start()
	{
		if (Pylon._pylonAudioEvent == null)
		{
			Pylon._pylonAudioEvent = (global::UnityEngine.Object.Instantiate(Resources.Load("Audio/AudioEvent_PHX_TrafficCone")) as GameObject).GetComponent<AudioEvent>();
		}
		base.transform.position = new Vector3(base.transform.position.x, 0.01f, base.transform.position.z);
		base.collider.isTrigger = true;
		base.rigidbody.isKinematic = true;
		base.rigidbody.useGravity = false;
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x00013458 File Offset: 0x00011658
	private void OnTriggerEnter(Collider col)
	{
		if (col.gameObject.tag == "Player")
		{
			base.rigidbody.isKinematic = false;
			base.rigidbody.useGravity = true;
			base.rigidbody.velocity = new Vector3(0f, 10f, 0f);
			base.rigidbody.AddExplosionForce(100f, col.transform.position, 0f);
			base.rigidbody.AddTorque(new Vector3((float)global::UnityEngine.Random.Range(-100, 100), (float)global::UnityEngine.Random.Range(-100, 100), (float)global::UnityEngine.Random.Range(-100, 100)));
			AudioBridge.Play(Pylon._pylonAudioEvent);
			base.StartCoroutine("WaitToDestroy");
		}
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x0001351C File Offset: 0x0001171C
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(0.25f);
		while (base.transform.position.y > 0f)
		{
			yield return new WaitForSeconds(0.1f);
		}
		global::UnityEngine.Object.Destroy(base.gameObject);
		yield break;
	}

	// Token: 0x04000069 RID: 105
	public static AudioEvent _pylonAudioEvent;

	// Token: 0x0400006A RID: 106
	private Vector3 origPosition;

	// Token: 0x0400006B RID: 107
	private Vector3 origRotation;
}
