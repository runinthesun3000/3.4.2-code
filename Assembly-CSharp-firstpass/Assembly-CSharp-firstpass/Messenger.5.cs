using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000042 RID: 66
public static class Messenger<Type1, Type2, Type3, Type4>
{
	// Token: 0x0600024A RID: 586 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x0600024B RID: 587 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x0600024C RID: 588 RVA: 0x0001B7DC File Offset: 0x000199DC
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3, Type4> callback = @delegate as Callback<Type1, Type2, Type3, Type4>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3, Type4>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4);
				}
			}
		}
		return flag;
	}

	// Token: 0x0600024D RID: 589 RVA: 0x0000687F File Offset: 0x00004A7F
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4)
	{
		return Messenger<Type1, Type2, Type3, Type4>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, false);
	}

	// Token: 0x0600024E RID: 590 RVA: 0x0001B8C8 File Offset: 0x00019AC8
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3, Type4> callback = (Callback<Type1, Type2, Type3, Type4>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4);
			}
			flag = true;
		}
		return flag;
	}
}
