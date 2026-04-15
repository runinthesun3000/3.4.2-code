using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000065 RID: 101
	public class Coroutines
	{
		// Token: 0x060003BC RID: 956 RVA: 0x0001FE6C File Offset: 0x0001E06C
		public static Coroutine Run(IEnumerator function)
		{
			if (Coroutines._this == null)
			{
				GameObject gameObject = new GameObject("COROUTINES");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				Coroutines._this = gameObject.AddComponent<CoreCoroutines>();
			}
			return Coroutines._this.StartCoroutine(function);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0001FEB8 File Offset: 0x0001E0B8
		public static object SetInterval(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetInterval(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00007976 File Offset: 0x00005B76
		public static void ClearInterval(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x060003BF RID: 959 RVA: 0x0001FEDC File Offset: 0x0001E0DC
		private static IEnumerator _SetInterval(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			for (;;)
			{
				float end = Time.realtimeSinceStartup + seconds;
				while (Time.realtimeSinceStartup < end)
				{
					yield return 1;
				}
				if (!handle.Running)
				{
					break;
				}
				cb();
			}
			yield break;
			yield break;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x0001FF1C File Offset: 0x0001E11C
		public static object SetTimeout(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			intervalHandle.Couroutine = Coroutines.Run(Coroutines._SetTimeout(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00007976 File Offset: 0x00005B76
		public static void ClearTimeout(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0001FF44 File Offset: 0x0001E144
		private static IEnumerator _SetTimeout(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			yield return new WaitForSeconds(seconds);
			if (handle.Running)
			{
				cb();
			}
			yield break;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00007995 File Offset: 0x00005B95
		public static Coroutine NextFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._NextFrame(cb));
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0001FF84 File Offset: 0x0001E184
		private static IEnumerator _NextFrame(Action cb)
		{
			yield return 1;
			cb();
			yield break;
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000079A2 File Offset: 0x00005BA2
		public static Coroutine EndOfFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._EndOfFrame(cb));
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0001FFA8 File Offset: 0x0001E1A8
		private static IEnumerator _EndOfFrame(Action cb)
		{
			yield return new WaitForEndOfFrame();
			cb();
			yield break;
		}

		// Token: 0x0400028A RID: 650
		private static CoreCoroutines _this;

		// Token: 0x02000066 RID: 102
		private class IntervalHandle
		{
			// Token: 0x0400028B RID: 651
			public bool Running = true;

			// Token: 0x0400028C RID: 652
			public Coroutine Couroutine;
		}
	}
}
