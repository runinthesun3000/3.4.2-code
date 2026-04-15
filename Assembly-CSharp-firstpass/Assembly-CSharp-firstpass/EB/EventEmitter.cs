using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000077 RID: 119
	public class EventEmitter : IDisposable
	{
		// Token: 0x06000430 RID: 1072 RVA: 0x00020CD0 File Offset: 0x0001EED0
		public virtual void Dispose()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x00020D14 File Offset: 0x0001EF14
		private EventEmitter.Handle Add(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList == null)
				{
					arrayList = new ArrayList();
					this._events[name] = arrayList;
				}
				arrayList.Add(cb);
			}
			return new EventEmitter.Handle
			{
				C = cb,
				P = this,
				N = name
			};
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00020DA0 File Offset: 0x0001EFA0
		private void Call(string name, params object[] pars)
		{
			ArrayList tmp = this._tmp;
			lock (tmp)
			{
				this._tmp.Clear();
				Hashtable events = this._events;
				lock (events)
				{
					ArrayList arrayList = (ArrayList)this._events[name];
					if (arrayList != null)
					{
						foreach (object obj in arrayList)
						{
							this._tmp.Add(obj);
						}
					}
					else
					{
						Debug.Log("EE: no handlers for " + name, new object[0]);
					}
				}
				foreach (object obj2 in this._tmp)
				{
					Delegate @delegate = (Delegate)obj2;
					@delegate.DynamicInvoke(pars);
				}
			}
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x00020CD0 File Offset: 0x0001EED0
		public void Clear()
		{
			Hashtable events = this._events;
			lock (events)
			{
				this._events.Clear();
			}
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00020EEC File Offset: 0x0001F0EC
		public void RemoveAll(string name)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					arrayList.Clear();
				}
			}
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x00020F40 File Offset: 0x0001F140
		public void Remove(string name, Delegate cb)
		{
			Hashtable events = this._events;
			lock (events)
			{
				ArrayList arrayList = (ArrayList)this._events[name];
				if (arrayList != null)
				{
					if (!arrayList.Contains(cb))
					{
						Debug.LogError("Warning callback not found for name: " + name, new object[0]);
					}
					arrayList.Remove(cb);
				}
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00007CA2 File Offset: 0x00005EA2
		public void Remove(EventEmitter.Handle handle)
		{
			this.Remove(handle.N, handle.C);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public EventEmitter.Handle On(string name, Action callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public EventEmitter.Handle On<Arg1>(string name, Action<Arg1> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public EventEmitter.Handle On<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x00007CB8 File Offset: 0x00005EB8
		public EventEmitter.Handle On<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			return this.Add(name, callback);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x00020FB8 File Offset: 0x0001F1B8
		public EventEmitter.Handle Once(string name, Action callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action(delegate
			{
				h.Clear();
				callback();
			}));
			return h;
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00021000 File Offset: 0x0001F200
		public EventEmitter.Handle Once<Arg1>(string name, Action<Arg1> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1>(delegate(Arg1 arg1)
			{
				h.Clear();
				callback(arg1);
			}));
			return h;
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00021048 File Offset: 0x0001F248
		public EventEmitter.Handle Once<Arg1, Arg2>(string name, Action<Arg1, Arg2> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2>(delegate(Arg1 arg1, Arg2 arg2)
			{
				h.Clear();
				callback(arg1, arg2);
			}));
			return h;
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00021090 File Offset: 0x0001F290
		public EventEmitter.Handle Once<Arg1, Arg2, Arg3>(string name, Action<Arg1, Arg2, Arg3> callback)
		{
			EventEmitter.Handle h = default(EventEmitter.Handle);
			h = this.Add(name, new Action<Arg1, Arg2, Arg3>(delegate(Arg1 arg1, Arg2 arg2, Arg3 arg3)
			{
				h.Clear();
				callback(arg1, arg2, arg3);
			}));
			return h;
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x00007CC2 File Offset: 0x00005EC2
		public void Emit(string name)
		{
			this.Call(name, new object[0]);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00007CD1 File Offset: 0x00005ED1
		public void Emit<Arg1>(string name, Arg1 arg1)
		{
			this.Call(name, new object[] { arg1 });
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00007CE9 File Offset: 0x00005EE9
		public void Emit<Arg1, Arg2>(string name, Arg1 arg1, Arg2 arg2)
		{
			this.Call(name, new object[] { arg1, arg2 });
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00007D0A File Offset: 0x00005F0A
		public void Emit<Arg1, Arg2, Arg3>(string name, Arg1 arg1, Arg2 arg2, Arg3 arg3)
		{
			this.Call(name, new object[] { arg1, arg2, arg3 });
		}

		// Token: 0x040002B5 RID: 693
		private Hashtable _events = new Hashtable();

		// Token: 0x040002B6 RID: 694
		private ArrayList _tmp = new ArrayList(16);

		// Token: 0x02000078 RID: 120
		public struct Handle
		{
			// Token: 0x06000443 RID: 1091 RVA: 0x00007D35 File Offset: 0x00005F35
			public void Clear()
			{
				if (this.P != null)
				{
					this.P.Remove(this.N, this.C);
					this.P = null;
				}
			}

			// Token: 0x040002B7 RID: 695
			public Delegate C;

			// Token: 0x040002B8 RID: 696
			public EventEmitter P;

			// Token: 0x040002B9 RID: 697
			public string N;
		}
	}
}
