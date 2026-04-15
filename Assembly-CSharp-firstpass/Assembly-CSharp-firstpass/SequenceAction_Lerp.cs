using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x02000100 RID: 256
[MenuItem(Path = "Actions/Lerp")]
public class SequenceAction_Lerp : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600076E RID: 1902 RVA: 0x00009B9F File Offset: 0x00007D9F
	[Entry]
	public void Start()
	{
		this._t = 0f;
		this.Duration = Mathf.Max(this.Duration, 0.01f);
		this.Activate();
	}

	// Token: 0x0600076F RID: 1903 RVA: 0x0002EC08 File Offset: 0x0002CE08
	public override bool Update()
	{
		this._t += global::UnityEngine.Time.deltaTime;
		float num = Mathf.Clamp01(this._t / this.Duration);
		this.Lerp(num);
		if (num > 0.99f)
		{
			this.Finished.Invoke();
			return false;
		}
		return true;
	}

	// Token: 0x06000770 RID: 1904 RVA: 0x0002EC5C File Offset: 0x0002CE5C
	private void Lerp(float t)
	{
		GameObject gameObject = (GameObject)this.From.Value;
		GameObject gameObject2 = (GameObject)this.To.Value;
		GameObject gameObject3 = (GameObject)this.Target.Value;
		if (gameObject3 != null && gameObject != null && gameObject2 != null)
		{
			gameObject3.transform.position = Vector3.Lerp(gameObject.transform.position, gameObject2.transform.position, t);
			gameObject3.transform.rotation = Quaternion.Slerp(gameObject.transform.rotation, gameObject2.transform.rotation, t);
		}
		if (this.useScale)
		{
			if (gameObject3 != null && gameObject != null)
			{
				gameObject3.transform.localScale = Vector3.Lerp(gameObject.transform.localScale, new Vector3(this.scaleTarget, this.scaleTarget, this.scaleTarget), t);
			}
			else
			{
				global::EB.Debug.Log("SequenceAction_Lerp - scale cannot be used - target or from missing", new object[0]);
			}
		}
	}

	// Token: 0x040004F7 RID: 1271
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable From = Variable.Null;

	// Token: 0x040004F8 RID: 1272
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable To = Variable.Null;

	// Token: 0x040004F9 RID: 1273
	[Variable(ExpectedType = typeof(GameObject))]
	public Variable Target = Variable.Null;

	// Token: 0x040004FA RID: 1274
	[Property]
	public float Duration = 1f;

	// Token: 0x040004FB RID: 1275
	[Property]
	public bool useScale;

	// Token: 0x040004FC RID: 1276
	[Property]
	public float scaleTarget = 1f;

	// Token: 0x040004FD RID: 1277
	private float _t;

	// Token: 0x040004FE RID: 1278
	[Trigger]
	public Trigger Finished = new Trigger();
}
