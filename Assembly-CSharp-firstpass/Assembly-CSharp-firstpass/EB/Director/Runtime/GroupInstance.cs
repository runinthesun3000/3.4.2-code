using System;
using System.Collections.Generic;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000BD RID: 189
	public class GroupInstance
	{
		// Token: 0x060005C2 RID: 1474 RVA: 0x00027C34 File Offset: 0x00025E34
		public GroupInstance(Component parent, Group group, Variable variable)
		{
			this._group = group;
			GroupType type = this._group.type;
			if (type != GroupType.ImageEffect)
			{
				object value = variable.Value;
				if (value != null && value is GameObject)
				{
					this._target = (GameObject)value;
				}
				else
				{
					this._target = GameObject.Find(group.targetName);
					if (!(this._target == null) || this._group.type != GroupType.Event)
					{
					}
				}
			}
			else
			{
				this._target = parent.DirectorCamera;
				if (Application.platform == RuntimePlatform.OSXWebPlayer)
				{
					return;
				}
			}
			foreach (Track track in this._group.tracks)
			{
				TrackInstance trackInstance = null;
				switch (track.type)
				{
				case TrackType.Transform:
					trackInstance = new TransformTrackInstance();
					break;
				case TrackType.FOV:
					trackInstance = new FOVTrackInstance();
					break;
				case TrackType.Event:
					trackInstance = new EventTrackInstance();
					break;
				case TrackType.Director:
					trackInstance = new DirectorTrackInstance();
					break;
				case TrackType.TimeScale:
					trackInstance = new TimeScaleTrackInstance();
					break;
				case TrackType.EnableComponent:
					trackInstance = new EnableComponentTrackInstance();
					break;
				case TrackType.Variable:
					trackInstance = new ComponentVariableTrackInstance();
					break;
				case TrackType.OrthographicSize:
					trackInstance = new OrthographicSizeTrackInstance();
					break;
				case TrackType.CameraShake:
					trackInstance = new CameraShakeInstance();
					break;
				case TrackType.Far:
					trackInstance = new FarTrackInstance();
					break;
				}
				if (trackInstance != null)
				{
					trackInstance._track = track;
					trackInstance._group = this._group;
					trackInstance._target = this._target;
					trackInstance._parent = parent;
					trackInstance.SaveState();
					this._tracks.Add(trackInstance);
				}
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00008891 File Offset: 0x00006A91
		public List<TrackInstance> Tracks
		{
			get
			{
				return this._tracks;
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x00027E38 File Offset: 0x00026038
		public void Update(float frameTime)
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				trackInstance.Update(frameTime);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00027E94 File Offset: 0x00026094
		public void Restore()
		{
			foreach (TrackInstance trackInstance in this._tracks)
			{
				if (trackInstance._track.restoreState || !Application.isPlaying)
				{
					trackInstance.RestoreState();
				}
			}
		}

		// Token: 0x040003E1 RID: 993
		public readonly Group _group;

		// Token: 0x040003E2 RID: 994
		public readonly GameObject _target;

		// Token: 0x040003E3 RID: 995
		private List<TrackInstance> _tracks = new List<TrackInstance>();
	}
}
