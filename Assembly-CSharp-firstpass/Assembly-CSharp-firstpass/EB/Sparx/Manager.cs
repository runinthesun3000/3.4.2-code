using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001C3 RID: 451
	public abstract class Manager : IDisposable
	{
		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x0000C20E File Offset: 0x0000A40E
		protected Hub Hub
		{
			get
			{
				return Hub.Instance;
			}
		}

		// Token: 0x06000B66 RID: 2918
		public abstract void Initialize(Config config);

		// Token: 0x06000B67 RID: 2919
		public abstract IEnumerator LoadOfflineData();

		// Token: 0x06000B68 RID: 2920 RVA: 0x0000C215 File Offset: 0x0000A415
		protected Coroutine StartCoroutine(IEnumerator fn)
		{
			return this.Hub.StartCoroutine(fn);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnLoggedIn()
		{
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnEnteredBackground()
		{
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void OnEnteredForeground()
		{
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Async(string message, object payload)
		{
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000055D5 File Offset: 0x000037D5
		public virtual void Dispose()
		{
		}
	}
}
