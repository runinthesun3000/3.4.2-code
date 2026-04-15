using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000291 RID: 657
[AddComponentMenu("NGUI/Internal/Update Manager")]
[ExecuteInEditMode]
public class UpdateManager : MonoBehaviour
{
	// Token: 0x060010E2 RID: 4322 RVA: 0x0000FE68 File Offset: 0x0000E068
	private static int Compare(UpdateManager.UpdateEntry a, UpdateManager.UpdateEntry b)
	{
		if (a.index < b.index)
		{
			return 1;
		}
		if (a.index > b.index)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060010E3 RID: 4323 RVA: 0x0004DCCC File Offset: 0x0004BECC
	private static void CreateInstance()
	{
		if (UpdateManager.mInst == null)
		{
			UpdateManager.mInst = global::UnityEngine.Object.FindObjectOfType(typeof(UpdateManager)) as UpdateManager;
			if (UpdateManager.mInst == null && Application.isPlaying)
			{
				GameObject gameObject = new GameObject("_UpdateManager");
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				UpdateManager.mInst = gameObject.AddComponent<UpdateManager>();
			}
		}
	}

	// Token: 0x060010E4 RID: 4324 RVA: 0x0004DD38 File Offset: 0x0004BF38
	private void UpdateList(List<UpdateManager.UpdateEntry> list, float delta)
	{
		int i = list.Count;
		while (i > 0)
		{
			UpdateManager.UpdateEntry updateEntry = list[--i];
			if (updateEntry.isMonoBehaviour)
			{
				if (updateEntry.mb == null)
				{
					list.RemoveAt(i);
					continue;
				}
				if (!updateEntry.mb.enabled || !NGUITools.GetActive(updateEntry.mb.gameObject))
				{
					continue;
				}
			}
			updateEntry.func(delta);
		}
	}

	// Token: 0x060010E5 RID: 4325 RVA: 0x0000FE91 File Offset: 0x0000E091
	private void Start()
	{
		if (Application.isPlaying)
		{
			this.mTime = Time.realtimeSinceStartup;
			base.StartCoroutine(this.CoroutineFunction());
		}
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x0000FEB5 File Offset: 0x0000E0B5
	private void OnApplicationQuit()
	{
		global::UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x0000FEC2 File Offset: 0x0000E0C2
	private void Update()
	{
		if (UpdateManager.mInst != this)
		{
			NGUITools.Destroy(base.gameObject);
		}
		else
		{
			this.UpdateList(this.mOnUpdate, Time.deltaTime);
		}
	}

	// Token: 0x060010E8 RID: 4328 RVA: 0x0000FEF5 File Offset: 0x0000E0F5
	private void LateUpdate()
	{
		this.UpdateList(this.mOnLate, Time.deltaTime);
		if (!Application.isPlaying)
		{
			this.CoroutineUpdate();
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x0004DDC4 File Offset: 0x0004BFC4
	private bool CoroutineUpdate()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = realtimeSinceStartup - this.mTime;
		if (num < 0.001f)
		{
			return true;
		}
		this.mTime = realtimeSinceStartup;
		this.UpdateList(this.mOnCoro, num);
		bool isPlaying = Application.isPlaying;
		int i = this.mDest.size;
		while (i > 0)
		{
			UpdateManager.DestroyEntry destroyEntry = this.mDest.buffer[--i];
			if (!isPlaying || destroyEntry.time < this.mTime)
			{
				if (destroyEntry.obj != null)
				{
					NGUITools.Destroy(destroyEntry.obj);
					destroyEntry.obj = null;
				}
				this.mDest.RemoveAt(i);
			}
		}
		if (this.mOnUpdate.Count == 0 && this.mOnLate.Count == 0 && this.mOnCoro.Count == 0 && this.mDest.size == 0)
		{
			NGUITools.Destroy(base.gameObject);
			return false;
		}
		return true;
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x0004DECC File Offset: 0x0004C0CC
	private IEnumerator CoroutineFunction()
	{
		while (Application.isPlaying)
		{
			if (!this.CoroutineUpdate())
			{
				break;
			}
			yield return null;
		}
		yield break;
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x0004DEE8 File Offset: 0x0004C0E8
	private void Add(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func, List<UpdateManager.UpdateEntry> list)
	{
		int i = 0;
		int count = list.Count;
		while (i < count)
		{
			UpdateManager.UpdateEntry updateEntry = list[i];
			if (updateEntry.func == func)
			{
				return;
			}
			i++;
		}
		list.Add(new UpdateManager.UpdateEntry
		{
			index = updateOrder,
			func = func,
			mb = mb,
			isMonoBehaviour = (mb != null)
		});
		if (updateOrder != 0)
		{
			list.Sort(new Comparison<UpdateManager.UpdateEntry>(UpdateManager.Compare));
		}
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x0000FF19 File Offset: 0x0000E119
	public static void AddUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnUpdate);
	}

	// Token: 0x060010ED RID: 4333 RVA: 0x0000FF37 File Offset: 0x0000E137
	public static void AddLateUpdate(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnLate);
	}

	// Token: 0x060010EE RID: 4334 RVA: 0x0000FF55 File Offset: 0x0000E155
	public static void AddCoroutine(MonoBehaviour mb, int updateOrder, UpdateManager.OnUpdate func)
	{
		UpdateManager.CreateInstance();
		UpdateManager.mInst.Add(mb, updateOrder, func, UpdateManager.mInst.mOnCoro);
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x0004DF74 File Offset: 0x0004C174
	public static void AddDestroy(global::UnityEngine.Object obj, float delay)
	{
		if (obj == null)
		{
			return;
		}
		if (Application.isPlaying)
		{
			if (delay > 0f)
			{
				UpdateManager.CreateInstance();
				UpdateManager.DestroyEntry destroyEntry = new UpdateManager.DestroyEntry();
				destroyEntry.obj = obj;
				destroyEntry.time = Time.realtimeSinceStartup + delay;
				UpdateManager.mInst.mDest.Add(destroyEntry);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
		else
		{
			global::UnityEngine.Object.DestroyImmediate(obj);
		}
	}

	// Token: 0x04000BC4 RID: 3012
	private static UpdateManager mInst;

	// Token: 0x04000BC5 RID: 3013
	private List<UpdateManager.UpdateEntry> mOnUpdate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000BC6 RID: 3014
	private List<UpdateManager.UpdateEntry> mOnLate = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000BC7 RID: 3015
	private List<UpdateManager.UpdateEntry> mOnCoro = new List<UpdateManager.UpdateEntry>();

	// Token: 0x04000BC8 RID: 3016
	private BetterList<UpdateManager.DestroyEntry> mDest = new BetterList<UpdateManager.DestroyEntry>();

	// Token: 0x04000BC9 RID: 3017
	private float mTime;

	// Token: 0x02000292 RID: 658
	public class UpdateEntry
	{
		// Token: 0x04000BCA RID: 3018
		public int index;

		// Token: 0x04000BCB RID: 3019
		public UpdateManager.OnUpdate func;

		// Token: 0x04000BCC RID: 3020
		public MonoBehaviour mb;

		// Token: 0x04000BCD RID: 3021
		public bool isMonoBehaviour;
	}

	// Token: 0x02000293 RID: 659
	public class DestroyEntry
	{
		// Token: 0x04000BCE RID: 3022
		public global::UnityEngine.Object obj;

		// Token: 0x04000BCF RID: 3023
		public float time;
	}

	// Token: 0x02000294 RID: 660
	// (Invoke) Token: 0x060010F3 RID: 4339
	public delegate void OnUpdate(float delta);
}
