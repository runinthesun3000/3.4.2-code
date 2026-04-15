using System;
using EB.Director.Serialization;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000C0 RID: 192
	public class TransformTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005D1 RID: 1489 RVA: 0x000281D0 File Offset: 0x000263D0
		public void Reset()
		{
			if (DirectorInformation.LocalToWorldDirectors.Contains(this._parent))
			{
				this._track.space = SpaceType.LocalToWorld;
			}
			DirectorInformation.LastTimeScale = Time.timeScale;
			this._parent.PlayTime = 0f;
			this.frame = 0;
			this.timer = 0f;
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002822C File Offset: 0x0002642C
		public override void Apply(float blend, KeyFrame from, KeyFrame to)
		{
			if (this._parent.IsPaused || DirectorInformation.Paused)
			{
				return;
			}
			if (this._playerCar == null)
			{
				Transform transform = GameObject.Find("LOCATOR_PLAYER").transform;
				int childCount = transform.GetChildCount();
				for (int i = 0; i < childCount; i++)
				{
					Transform child = transform.GetChild(i);
					if (child.camera == null)
					{
						this._playerCar = child.gameObject;
						break;
					}
				}
			}
			if (this._target.name == "Director Camera" && this.frame == 0)
			{
				if (this._track.space == SpaceType.LocalToWorld)
				{
					if (!DirectorInformation.LocalToWorldDirectors.Contains(this._parent))
					{
						DirectorInformation.LocalToWorldDirectors.Add(this._parent);
					}
					GameObject gameObject = GameObject.Find("localToWorldLocator");
					if (gameObject == null)
					{
						gameObject = new GameObject("localToWorldLocator");
					}
					gameObject.transform.position = this._playerCar.transform.position;
					gameObject.transform.eulerAngles = this._playerCar.transform.eulerAngles;
					gameObject.transform.position = this._target.transform.parent.position;
					gameObject.transform.eulerAngles = this._target.transform.parent.eulerAngles;
					this._target.transform.parent = gameObject.transform;
					this._target.transform.localPosition = Vector3.zero;
					this._target.transform.localEulerAngles = Vector3.zero;
					this._track.space = SpaceType.Local;
				}
				else if (this._target.transform.parent != null && this._target.transform.parent.name == "localToWorldLocator")
				{
					this._target.transform.parent = this._playerCar.transform;
					DirectorInformation.LastPosition = this._target.transform.localPosition;
					DirectorInformation.LastRotation = this._target.transform.localRotation;
				}
			}
			this.frame++;
			if (DirectorInformation.LerpToNextCamera && Application.isPlaying)
			{
				this._parent.PlayTime = 0f;
				this.timeToLerp = DirectorInformation.LerpTime;
				if (this.timer < this.timeToLerp)
				{
					this.timer += Time.deltaTime * ((Time.timeScale == 0f) ? 0f : (1f / Time.timeScale));
					DirectorInformation.LerpProgress = this.timer;
					float num = EZAnimation.sinusInOut(this.timer, 0f, 1f, this.timeToLerp);
					QuatPos quatPos = default(QuatPos);
					quatPos.pos = Vector3.Lerp(DirectorInformation.LastPosition, from.QuatPosValue.pos, num);
					quatPos.quat = Quaternion.Lerp(DirectorInformation.LastRotation, from.QuatPosValue.quat, num);
					quatPos.Apply(this._target.transform, this._track.space);
					DirectorInformation.LastPosition = quatPos.pos;
					DirectorInformation.LastRotation = quatPos.quat;
					this._currentQuatPos.pos = this._playerCar.transform.TransformPoint(quatPos.pos);
					this._currentQuatPos.quat = quatPos.quat;
					if (this.timer > this.timeToLerp)
					{
						this._target.transform.localPosition = from.QuatPosValue.pos;
						this._target.transform.localRotation = from.QuatPosValue.quat;
						DirectorInformation.LerpTime = 1f;
						DirectorInformation.LerpToNextCamera = false;
						this.timer = 0f;
					}
				}
				return;
			}
			if (this._target != null && !DirectorInformation.LerpToNextCamera)
			{
				QuatPos quatPosValue = from.QuatPosValue;
				QuatPos quatPosValue2 = to.QuatPosValue;
				QuatPos quatPos2 = QuatPos.Lerp(quatPosValue, quatPosValue2, blend);
				quatPos2.Apply(this._target.transform, this._track.space);
				if (this._playerCar != null)
				{
					this._currentQuatPos.pos = this._playerCar.transform.TransformPoint(quatPos2.pos);
					this._currentQuatPos.quat = quatPos2.quat;
					DirectorInformation.LastPosition = quatPos2.pos;
					DirectorInformation.LastRotation = quatPos2.quat;
				}
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00008924 File Offset: 0x00006B24
		public override void SaveState()
		{
			if (this._target != null)
			{
				this._state = QuatPos.FromTransform(this._target.transform, this._track.space);
			}
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00008958 File Offset: 0x00006B58
		public override void RestoreState()
		{
			this._state.Apply(this._target.transform, this._track.space);
		}

		// Token: 0x040003E5 RID: 997
		private QuatPos _state;

		// Token: 0x040003E6 RID: 998
		public GameObject _playerCar;

		// Token: 0x040003E7 RID: 999
		public int frame;

		// Token: 0x040003E8 RID: 1000
		private float timer;

		// Token: 0x040003E9 RID: 1001
		private float timeToLerp = 0.75f;

		// Token: 0x040003EA RID: 1002
		private QuatPos _currentQuatPos;
	}
}
