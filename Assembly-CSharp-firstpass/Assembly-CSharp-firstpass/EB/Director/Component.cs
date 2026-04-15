using System;
using System.Collections.Generic;
using EB.Director.Runtime;
using EB.Director.Serialization;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000B1 RID: 177
	public class Component : MonoBehaviour
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x000087C8 File Offset: 0x000069C8
		public List<GroupInstance> Instances
		{
			get
			{
				return this._instances;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x000087D0 File Offset: 0x000069D0
		public bool IsPlaying
		{
			get
			{
				return this._playing;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x000087D8 File Offset: 0x000069D8
		// (set) Token: 0x06000596 RID: 1430 RVA: 0x000087E0 File Offset: 0x000069E0
		public float PlayTime
		{
			get
			{
				return this._playTime;
			}
			set
			{
				this._playTime = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x000087E9 File Offset: 0x000069E9
		public virtual bool IsPaused
		{
			get
			{
				return this._paused;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x000087F1 File Offset: 0x000069F1
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x000087F9 File Offset: 0x000069F9
		public GameObject DirectorCamera { get; set; }

		// Token: 0x0600059A RID: 1434 RVA: 0x00027034 File Offset: 0x00025234
		public string[] GetEvents()
		{
			List<string> list = new List<string>();
			Group groupByType = this.GetGroupByType(GroupType.Event);
			if (groupByType != null)
			{
				foreach (Track track in groupByType.tracks)
				{
					if (track.type == TrackType.Event)
					{
						foreach (KeyFrame keyFrame in track.frames)
						{
							string stringValue = keyFrame.StringValue;
							if (!list.Contains(stringValue))
							{
								list.Add(stringValue);
							}
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00027110 File Offset: 0x00025310
		public Group GetGroupByType(GroupType type)
		{
			foreach (Group group in this.Groups)
			{
				if (group.type == type)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0002717C File Offset: 0x0002537C
		public GroupInstance GetGroupInstanceById(int id)
		{
			foreach (GroupInstance groupInstance in this._instances)
			{
				if (groupInstance._group.id == id)
				{
					return groupInstance;
				}
			}
			return null;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x000271EC File Offset: 0x000253EC
		public Group GetGroupById(int id)
		{
			foreach (Group group in this.Groups)
			{
				if (group.id == id)
				{
					return group;
				}
			}
			return null;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00027258 File Offset: 0x00025458
		public bool AddGroup(Group group)
		{
			if (!Utils.HasGroupInput(group.type) && this.GetGroupByType(group.type) != null)
			{
				return false;
			}
			group.id = this._nextId++;
			this.Groups.Add(group);
			this.Groups.Sort(delegate(Group group1, Group group2)
			{
				if (group1.type == group2.type)
				{
					return group1.id - group2.id;
				}
				return group1.type - group2.type;
			});
			return true;
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00008802 File Offset: 0x00006A02
		public void Pause()
		{
			this._paused = true;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0000880B File Offset: 0x00006A0B
		public void Resume()
		{
			this._paused = false;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x000272D4 File Offset: 0x000254D4
		public void FireEvent(string eventName)
		{
			Trigger trigger;
			if (this._action != null && this._events.TryGetValue(eventName, out trigger))
			{
				trigger.Invoke();
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00027308 File Offset: 0x00025508
		public void Bind(SequenceAction_Director action)
		{
			this._action = action;
			this._events.Clear();
			string[] events = this.GetEvents();
			action.Events = new Trigger[events.Length];
			for (int i = 0; i < events.Length; i++)
			{
				action.Events[i] = new Trigger();
				this._events[events[i]] = action.Events[i];
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x00027374 File Offset: 0x00025574
		public void Play()
		{
			this._paused = false;
			if (!this._playing)
			{
				this._instances.Clear();
				int num = 0;
				foreach (Group group in this.Groups)
				{
					Variable variable = Variable.Null;
					if (Utils.HasGroupInput(group.type) && this._action != null)
					{
						if (num < this._action.Groups.Length)
						{
							variable = this._action.Groups[num];
						}
						num++;
					}
					GroupInstance groupInstance = new GroupInstance(this, group, variable);
					this._instances.Add(groupInstance);
				}
				if (this._action != null)
				{
					this._action.Started.Invoke();
				}
				this._playTime = 0f;
				this._playRealTime = Time.realtimeSinceStartup;
				this._playing = true;
				this._doStop = false;
				this._inUpdate = false;
				foreach (GroupInstance groupInstance2 in this.Instances)
				{
					foreach (TrackInstance trackInstance in groupInstance2.Tracks)
					{
						if (trackInstance._track.type == TrackType.Transform)
						{
							TransformTrackInstance transformTrackInstance = (TransformTrackInstance)trackInstance;
							transformTrackInstance.Reset();
						}
					}
				}
				this.OnPlay();
				this.UpdateTracks(0f);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x00008814 File Offset: 0x00006A14
		public void Stop()
		{
			this.Stop(true);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x00027548 File Offset: 0x00025748
		public void Stop(bool notify)
		{
			if (this._inUpdate)
			{
				this._doStop = true;
				return;
			}
			if (this._playing)
			{
				this._instances.Clear();
				this._playing = false;
				this._doStop = false;
				this.OnStop();
				if (this._action != null && notify)
				{
					this._action.Stopped.Invoke();
				}
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnPlay()
		{
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnStop()
		{
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x000275B4 File Offset: 0x000257B4
		public void LateUpdate()
		{
			float num = Time.realtimeSinceStartup - this._playRealTime;
			this._playRealTime = Time.realtimeSinceStartup;
			num = Mathf.Min(num, 1f);
			this.UpdateTracks(num);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000275EC File Offset: 0x000257EC
		public void UpdateTracks(float dT)
		{
			if (this._playing)
			{
				this._playTime += ((!this.IsPaused) ? (dT * this._playSpeed) : 0f);
				bool flag = false;
				if (this._playTime > this.Length)
				{
					this._playTime = this.Length;
					flag = true;
				}
				float num = this._playTime * 15f;
				this._inUpdate = true;
				foreach (GroupInstance groupInstance in this._instances)
				{
					groupInstance.Update(num);
				}
				this._inUpdate = false;
				if (flag || this._doStop)
				{
					this.Stop();
				}
			}
		}

		// Token: 0x04000387 RID: 903
		public const int kFPS = 15;

		// Token: 0x04000388 RID: 904
		public float Length = 10f;

		// Token: 0x04000389 RID: 905
		public int _nextId = 1;

		// Token: 0x0400038A RID: 906
		public List<Group> Groups = new List<Group>();

		// Token: 0x0400038B RID: 907
		private bool _playing;

		// Token: 0x0400038C RID: 908
		private bool _paused;

		// Token: 0x0400038D RID: 909
		private bool _inUpdate;

		// Token: 0x0400038E RID: 910
		private bool _doStop;

		// Token: 0x0400038F RID: 911
		private float _playSpeed = 1f;

		// Token: 0x04000390 RID: 912
		private float _playTime;

		// Token: 0x04000391 RID: 913
		private float _playRealTime;

		// Token: 0x04000392 RID: 914
		private SequenceAction_Director _action;

		// Token: 0x04000393 RID: 915
		private List<GroupInstance> _instances = new List<GroupInstance>();

		// Token: 0x04000394 RID: 916
		private Dictionary<string, Trigger> _events = new Dictionary<string, Trigger>();
	}
}
