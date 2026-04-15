using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000041 RID: 65
public static class Messenger<Type1, Type2, Type3>
{
	// Token: 0x06000245 RID: 581 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000246 RID: 582 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000247 RID: 583 RVA: 0x0001B67C File Offset: 0x0001987C
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3> callback = @delegate as Callback<Type1, Type2, Type3>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000248 RID: 584 RVA: 0x00006871 File Offset: 0x00004A71
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3)
	{
		return Messenger<Type1, Type2, Type3>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, false);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0001B764 File Offset: 0x00019964
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3> callback = (Callback<Type1, Type2, Type3>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3);
			}
			flag = true;
		}
		return flag;
	}
}
