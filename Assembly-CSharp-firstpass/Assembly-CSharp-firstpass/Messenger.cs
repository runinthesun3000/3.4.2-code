using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003E RID: 62
public static class Messenger
{
	// Token: 0x06000235 RID: 565 RVA: 0x00006848 File Offset: 0x00004A48
	public static void ShowDebugInfo()
	{
		MessengerInternal.ShowDebugInfo(false);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0001B228 File Offset: 0x00019428
	public static void AddListener(GameObject GameObject, string EventName, Callback Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0001B24C File Offset: 0x0001944C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0001B270 File Offset: 0x00019470
	public static bool Broadcast(GameObject GameObject, string EventName, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback callback = @delegate as Callback;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback();
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger.Broadcast(transform.gameObject, EventName);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000239 RID: 569 RVA: 0x00006850 File Offset: 0x00004A50
	public static bool Broadcast(GameObject GameObject, string EventName)
	{
		return Messenger.Broadcast(GameObject, EventName, false);
	}

	// Token: 0x0600023A RID: 570 RVA: 0x0001B350 File Offset: 0x00019550
	public static bool BroadcastToAllListeners(string EventName)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback callback = (Callback)obj;
				callback();
			}
			flag = true;
		}
		return flag;
	}
}
