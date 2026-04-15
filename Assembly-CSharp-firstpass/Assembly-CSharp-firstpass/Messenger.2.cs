using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003F RID: 63
public static class Messenger<Type1>
{
	// Token: 0x0600023B RID: 571 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x0600023C RID: 572 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x0600023D RID: 573 RVA: 0x0001B3C8 File Offset: 0x000195C8
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1> callback = @delegate as Callback<Type1>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1>.Broadcast(transform.gameObject, EventName, ref Argument1);
				}
			}
		}
		return flag;
	}

	// Token: 0x0600023E RID: 574 RVA: 0x0000685A File Offset: 0x00004A5A
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1)
	{
		return Messenger<Type1>.Broadcast(GameObject, EventName, ref Argument1, false);
	}

	// Token: 0x0600023F RID: 575 RVA: 0x0001B4A8 File Offset: 0x000196A8
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1> callback = (Callback<Type1>)obj;
				callback(ref Argument1);
			}
			flag = true;
		}
		return flag;
	}
}
