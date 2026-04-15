using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class BreakableObject : MonoBehaviour
{
	// Token: 0x06000113 RID: 275 RVA: 0x000175FC File Offset: 0x000157FC
	private void Start()
	{
		if (base.collider == null)
		{
			global::EB.Debug.LogWarning(base.gameObject.name + " is missing a collider. You should probably add one!", new object[0]);
		}
		else
		{
			base.collider.isTrigger = true;
		}
	}

	// Token: 0x06000114 RID: 276 RVA: 0x00002DC5 File Offset: 0x00000FC5
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.B))
		{
			this.Break();
		}
	}

	// Token: 0x06000115 RID: 277 RVA: 0x0001764C File Offset: 0x0001584C
	private void Break()
	{
		this._hasBroken = true;
		base.collider.enabled = false;
		foreach (BreakableObject.BreakableObjectPiece breakableObjectPiece in this._objects)
		{
			if (breakableObjectPiece._gameObject.renderer != null)
			{
				breakableObjectPiece._gameObject.renderer.enabled = breakableObjectPiece._rendererOn;
			}
			if (breakableObjectPiece._usesRigidbody)
			{
				breakableObjectPiece._gameObject.AddComponent<Rigidbody>();
				if (breakableObjectPiece._usesGravity)
				{
					breakableObjectPiece._gameObject.rigidbody.useGravity = true;
				}
				if (breakableObjectPiece._mass != 0f)
				{
					breakableObjectPiece._gameObject.rigidbody.mass = breakableObjectPiece._mass;
				}
				if (breakableObjectPiece._randomSpeed)
				{
					breakableObjectPiece._gameObject.rigidbody.velocity = new Vector3(global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.x, breakableObjectPiece._maxRandomSpeed.x), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.y, breakableObjectPiece._maxRandomSpeed.y), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomSpeed.z, breakableObjectPiece._maxRandomSpeed.z));
				}
				else
				{
					breakableObjectPiece._gameObject.rigidbody.velocity = breakableObjectPiece._setSpeed;
				}
				if (breakableObjectPiece._randomTorque)
				{
					breakableObjectPiece._gameObject.rigidbody.angularVelocity = new Vector3(global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.x, breakableObjectPiece._maxRandomTorque.x), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.y, breakableObjectPiece._maxRandomTorque.y), global::UnityEngine.Random.Range(breakableObjectPiece._minRandomTorque.z, breakableObjectPiece._maxRandomTorque.z));
				}
				else
				{
					breakableObjectPiece._gameObject.rigidbody.angularVelocity = breakableObjectPiece._setTorque;
				}
			}
			if (breakableObjectPiece._particleSystem != null)
			{
				breakableObjectPiece._particleSystem.Play();
			}
		}
	}

	// Token: 0x06000116 RID: 278 RVA: 0x00017844 File Offset: 0x00015A44
	private IEnumerator WaitToDestroy()
	{
		yield return new WaitForSeconds(1f);
		foreach (BreakableObject.BreakableObjectPiece bop in this._objects)
		{
			NGUITools.SetActive(bop._gameObject, false);
		}
		yield break;
	}

	// Token: 0x06000117 RID: 279 RVA: 0x00002DD9 File Offset: 0x00000FD9
	private void OnTriggerEnter(Collider col)
	{
		if ((col.tag == "Player" || col.tag == "AI") && !this._hasBroken)
		{
			this.Break();
		}
	}

	// Token: 0x040000DE RID: 222
	public BreakableObject.BreakableObjectPiece[] _objects;

	// Token: 0x040000DF RID: 223
	private bool _hasBroken;

	// Token: 0x02000024 RID: 36
	[global::System.Serializable]
	public class BreakableObjectPiece
	{
		// Token: 0x040000E0 RID: 224
		public GameObject _gameObject;

		// Token: 0x040000E1 RID: 225
		public bool _rendererOn;

		// Token: 0x040000E2 RID: 226
		public bool _usesRigidbody;

		// Token: 0x040000E3 RID: 227
		public bool _usesGravity;

		// Token: 0x040000E4 RID: 228
		public float _mass;

		// Token: 0x040000E5 RID: 229
		public bool _randomSpeed;

		// Token: 0x040000E6 RID: 230
		public Vector3 _minRandomSpeed;

		// Token: 0x040000E7 RID: 231
		public Vector3 _maxRandomSpeed;

		// Token: 0x040000E8 RID: 232
		public Vector3 _setSpeed;

		// Token: 0x040000E9 RID: 233
		public bool _randomTorque;

		// Token: 0x040000EA RID: 234
		public Vector3 _minRandomTorque;

		// Token: 0x040000EB RID: 235
		public Vector3 _maxRandomTorque;

		// Token: 0x040000EC RID: 236
		public Vector3 _setTorque;

		// Token: 0x040000ED RID: 237
		public ParticleSystem _particleSystem;
	}
}
