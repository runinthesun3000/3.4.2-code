using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using EB.Sparx;
using UnityEngine;

// Token: 0x020001DA RID: 474
public class LocalNotificationManager : MonoBehaviour, ISaveLoadInterface
{
	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00009ADF File Offset: 0x00007CDF
	// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00009AE6 File Offset: 0x00007CE6
	public static LocalNotificationManager Instance { get; private set; }

	// Token: 0x06000B2D RID: 2861 RVA: 0x00009AEE File Offset: 0x00007CEE
	public void Reset()
	{
		this.notifications = new List<LocalNotificationManager.Notification>();
		this.RefreshNotifications();
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x0004E668 File Offset: 0x0004C868
	public void AddNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		LocalNotificationManager.Notification notification = new LocalNotificationManager.Notification();
		notification.alertBody = localizedNotification;
		notification.fireDate = newFireDate;
		notification.notificationType = t;
		this.notifications.Add(notification);
		this.RefreshNotifications();
		this.Save();
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x0004E6AC File Offset: 0x0004C8AC
	public void RemoveNotifications(LocalNotificationManager.NotificationType t)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.notificationType == t);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x0004E748 File Offset: 0x0004C948
	public void RemoveNotifications(string localizedNotification)
	{
		List<LocalNotificationManager.Notification> list = this.notifications.FindAll((LocalNotificationManager.Notification item) => item.alertBody == localizedNotification);
		foreach (LocalNotificationManager.Notification notification in list)
		{
			this.notifications.Remove(notification);
		}
		if (list.Count > 0)
		{
			this.RefreshNotifications();
			this.Save();
		}
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x00009B01 File Offset: 0x00007D01
	public void AddUniqueNotification(string localizedNotification, DateTime newFireDate, LocalNotificationManager.NotificationType t)
	{
		this.RemoveNotifications(t);
		this.AddNotification(localizedNotification, newFireDate, t);
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x0004E7E4 File Offset: 0x0004C9E4
	private void RefreshNotifications()
	{
		if (this.debugLocalNotifications)
		{
			string text = string.Format("LocalNotificationManager > RefreshNotifications > There are {0} notifications.\n", this.notifications.Count);
			int num = 0;
			foreach (LocalNotificationManager.Notification notification in this.notifications)
			{
				text += string.Format("[{0}] msg:'{1}' Fire:'{2}' Type:'{3}'\n", new object[]
				{
					num,
					notification.alertBody,
					notification.fireDate.ToString(),
					notification.notificationType.ToString()
				});
				num++;
			}
			global::EB.Debug.Log(text, new object[0]);
		}
	}

	// Token: 0x06000B33 RID: 2867 RVA: 0x00009B13 File Offset: 0x00007D13
	private void Awake()
	{
		LocalNotificationManager.Instance = this;
		Hub.Instance.SaveLoadManager.Register(this);
	}

	// Token: 0x06000B34 RID: 2868 RVA: 0x00009798 File Offset: 0x00007998
	public Coroutine Save()
	{
		return Hub.Instance.SaveLoadManager.Save(new ISaveLoadInterface[] { this });
	}

	// Token: 0x06000B35 RID: 2869 RVA: 0x0004E8BC File Offset: 0x0004CABC
	public IEnumerator Save(Id userId, Hashtable data)
	{
		data["entries"] = this.notifications.Count;
		for (int i = 0; i < this.notifications.Count; i++)
		{
			Hashtable h = new Hashtable();
			h["alertBody"] = this.notifications[i].alertBody;
			h["fireDate"] = this.notifications[i].fireDate.ToBinary().ToString();
			h["notificationType"] = this.notifications[i].notificationType.ToString();
			data[i.ToString()] = h;
		}
		yield break;
	}

	// Token: 0x06000B36 RID: 2870 RVA: 0x0004E8E8 File Offset: 0x0004CAE8
	public IEnumerator Load(Id userId, Hashtable data)
	{
		int count = Dot.Integer("entries", data, 0);
		this.notifications = new List<LocalNotificationManager.Notification>();
		for (int i = 0; i < count; i++)
		{
			Hashtable h = Dot.Object(i.ToString(), data, new Hashtable());
			LocalNotificationManager.Notification j = new LocalNotificationManager.Notification();
			j.alertBody = Dot.String("alertBody", h, string.Empty);
			j.fireDate = DateTime.FromBinary(Dot.Long("fireDate", h, 0L));
			j.notificationType = (LocalNotificationManager.NotificationType)((int)Enum.Parse(typeof(LocalNotificationManager.NotificationType), Dot.String("notificationType", h, "None")));
			if (j.IsValid())
			{
				this.notifications.Add(j);
			}
		}
		this.RefreshNotifications();
		yield break;
	}

	// Token: 0x06000B37 RID: 2871 RVA: 0x0004E914 File Offset: 0x0004CB14
	public IEnumerator PostLoad(Id userId)
	{
		yield break;
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00009B2B File Offset: 0x00007D2B
	public string Key
	{
		get
		{
			return "notifications";
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00006DAA File Offset: 0x00004FAA
	public bool PostLoadSaveRequired
	{
		get
		{
			return false;
		}
	}

	// Token: 0x04000B5F RID: 2911
	private List<LocalNotificationManager.Notification> notifications = new List<LocalNotificationManager.Notification>();

	// Token: 0x04000B60 RID: 2912
	private bool debugLocalNotifications;

	// Token: 0x020001DB RID: 475
	public enum NotificationType
	{
		// Token: 0x04000B63 RID: 2915
		FullEnergy,
		// Token: 0x04000B64 RID: 2916
		BeginnerSaleExpiryWarning,
		// Token: 0x04000B65 RID: 2917
		None
	}

	// Token: 0x020001DC RID: 476
	private class Notification
	{
		// Token: 0x06000B3B RID: 2875 RVA: 0x00009B32 File Offset: 0x00007D32
		public bool IsValid()
		{
			return this.notificationType != LocalNotificationManager.NotificationType.None && this.fireDate.CompareTo(DateTime.Now) > 0 && this.alertBody != string.Empty;
		}

		// Token: 0x04000B66 RID: 2918
		public string alertBody;

		// Token: 0x04000B67 RID: 2919
		public DateTime fireDate;

		// Token: 0x04000B68 RID: 2920
		public LocalNotificationManager.NotificationType notificationType;
	}
}
