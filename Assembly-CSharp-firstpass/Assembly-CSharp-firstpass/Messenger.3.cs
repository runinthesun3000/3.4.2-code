using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000040 RID: 64
public static class Messenger<Type1, Type2>
{
	// Token: 0x06000240 RID: 576 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0001B520 File Offset: 0x00019720
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2> callback = @delegate as Callback<Type1, Type2>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000243 RID: 579 RVA: 0x00006865 File Offset: 0x00004A65
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2)
	{
		return Messenger<Type1, Type2>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, false);
	}

	// Token: 0x06000244 RID: 580 RVA: 0x0001B604 File Offset: 0x00019804
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2> callback = (Callback<Type1, Type2>)obj;
				callback(ref Argument1, ref Argument2);
			}
			flag = true;
		}
		return flag;
	}
}
