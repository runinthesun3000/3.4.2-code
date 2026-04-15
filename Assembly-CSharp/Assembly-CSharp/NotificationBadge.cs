using System;
using EB;
using UnityEngine;

// Token: 0x020003C0 RID: 960
public class NotificationBadge : MonoBehaviour
{
	// Token: 0x06001960 RID: 6496 RVA: 0x000AA7C8 File Offset: 0x000A89C8
	private void Start()
	{
		this._badgeIcon = Util.FindComponent<UITexture>(Util.GetObjectExactMatch(base.gameObject, "Badge_Icon"));
		this._badgeLabel = Util.FindComponent<UILabel>(Util.GetObjectExactMatch(base.gameObject, "Badge_Label"));
		TexturePoolManager.Instance.LoadTexture(this._badgeIconTexture, this, new global::EB.Action<Texture2D>(this.OnBadgeTextureLoaded));
		this.SetNotificationsLabel();
	}

	// Token: 0x170003ED RID: 1005
	// (get) Token: 0x06001961 RID: 6497 RVA: 0x00010F9E File Offset: 0x0000F19E
	// (set) Token: 0x06001962 RID: 6498 RVA: 0x00010FA6 File Offset: 0x0000F1A6
	public int Notifications
	{
		get
		{
			return this._notifications;
		}
		set
		{
			this._notifications = value;
			this.SetNotificationsLabel();
		}
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000AA830 File Offset: 0x000A8A30
	public void SetNotificationsLabel()
	{
		if (this._notifications <= 0)
		{
			this._badgeIcon.alpha = 0f;
			this._badgeLabel.text = string.Empty;
		}
		else
		{
			this._badgeIcon.alpha = 1f;
			this._badgeLabel.text = this._notifications.ToString();
		}
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x00010FB5 File Offset: 0x0000F1B5
	private void OnBadgeTextureLoaded(Texture2D texture)
	{
		this._badgeIcon.mainTexture = texture;
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x00010FC3 File Offset: 0x0000F1C3
	private void OnDestroy()
	{
		TexturePoolManager.Instance.ReleaseTexture(this._badgeIconTexture);
	}

	// Token: 0x04001BCF RID: 7119
	private int _notifications;

	// Token: 0x04001BD0 RID: 7120
	private UILabel _badgeLabel;

	// Token: 0x04001BD1 RID: 7121
	private UITexture _badgeIcon;

	// Token: 0x04001BD2 RID: 7122
	private string _badgeIconTexture = "ui_misc/badge_circle";
}
