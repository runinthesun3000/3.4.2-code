using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000092 RID: 146
public class JetTakeoffAnimationTrigger : MonoBehaviour
{
	// Token: 0x06000440 RID: 1088 RVA: 0x00028020 File Offset: 0x00026220
	private void OnTriggerEnter(Collider col)
	{
		if (col.transform.root.tag == "Player" && !this._played)
		{
			float num = (float)CarStatsDisplayHelper.Instance.GetPIFromRecipe(Profile.Instance.Recipe);
			this._target = GameObject.Find(this._targetName);
			this._played = true;
			if (this._useDelay)
			{
				this._delay = Mathf.Clamp((1f - Mathf.Clamp01((Mathf.Clamp(num, this._minPI, this._maxPI) - this._minPI) / (this._maxPI - this._minPI))) * this._maxAnimDelay, 0f, this._maxAnimDelay) + 0.01f;
			}
			else if (this._target != null)
			{
				if (this._target.animation.GetClip(this._animationName) != null)
				{
					this._target.animation.Play(this._animationName);
					EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
				}
				else
				{
					Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName);
				}
			}
			else
			{
				Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName);
			}
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00028198 File Offset: 0x00026398
	private void Update()
	{
		if (this._delay > 0f)
		{
			this._delay -= Time.deltaTime;
			if (this._delay <= 0f)
			{
				this._delay = 0f;
				if (this._target != null)
				{
					if (this._target.animation.GetClip(this._animationName) != null)
					{
						this._target.animation.Play(this._animationName);
						EB.Sequence.Component.Activate(base.gameObject, "OnJetTakeoff", typeof(SequenceEvent_GameEvent));
					}
					else
					{
						Debug.LogWarning("Animation: " + this._animationName + " does not exist on object: " + this._targetName);
					}
				}
				else
				{
					Debug.LogWarning("Can not find target: " + this._targetName + " to play animation: " + this._animationName);
				}
			}
		}
	}

	// Token: 0x04000456 RID: 1110
	public string _targetName;

	// Token: 0x04000457 RID: 1111
	public string _animationName;

	// Token: 0x04000458 RID: 1112
	public bool _useDelay;

	// Token: 0x04000459 RID: 1113
	public float _maxAnimDelay;

	// Token: 0x0400045A RID: 1114
	public float _minPI;

	// Token: 0x0400045B RID: 1115
	public float _maxPI;

	// Token: 0x0400045C RID: 1116
	private bool _played;

	// Token: 0x0400045D RID: 1117
	private GameObject _target;

	// Token: 0x0400045E RID: 1118
	private float _delay;

	// Token: 0x0400045F RID: 1119
	private float _timer;
}
