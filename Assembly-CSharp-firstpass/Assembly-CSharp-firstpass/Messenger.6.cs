using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000043 RID: 67
public static class Messenger<Type1, Type2, Type3, Type4, Type5>
{
	// Token: 0x0600024F RID: 591 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4, Type5> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000250 RID: 592 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4, Type5> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000251 RID: 593 RVA: 0x0001B944 File Offset: 0x00019B44
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3, Type4, Type5> callback = @delegate as Callback<Type1, Type2, Type3, Type4, Type5>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3, Type4, Type5>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000252 RID: 594 RVA: 0x0000688F File Offset: 0x00004A8F
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5)
	{
		return Messenger<Type1, Type2, Type3, Type4, Type5>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5, false);
	}

	// Token: 0x06000253 RID: 595 RVA: 0x0001BA34 File Offset: 0x00019C34
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, ref Type5 Argument5)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3, Type4, Type5> callback = (Callback<Type1, Type2, Type3, Type4, Type5>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4, ref Argument5);
			}
			flag = true;
		}
		return flag;
	}
}
