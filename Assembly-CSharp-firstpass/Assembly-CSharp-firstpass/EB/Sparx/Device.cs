using System;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000208 RID: 520
	public static class Device
	{
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x0003EE2C File Offset: 0x0003D02C
		public static string UniqueIdentifier
		{
			get
			{
				string text = PlayerPrefs.GetString("udid", string.Empty);
				if (string.IsNullOrEmpty(text))
				{
					text = Version.GetUDID();
					if (string.IsNullOrEmpty(text))
					{
						text = Device.NewUniqueIdentifier();
					}
				}
				return text;
			}
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0003EE6C File Offset: 0x0003D06C
		public static string NewUniqueIdentifier()
		{
			string text = Guid.NewGuid().ToString();
			PlayerPrefs.SetString("udid", text);
			PlayerPrefs.Save();
			return text;
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0000D95D File Offset: 0x0000BB5D
		public static string Platform
		{
			get
			{
				return "android";
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0000D964 File Offset: 0x0000BB64
		public static string DeviceModel
		{
			get
			{
				return SystemInfo.deviceModel;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x0000D96B File Offset: 0x0000BB6B
		public static string MobilePlatform
		{
			get
			{
				if (SystemInfo.deviceModel.ToLower().IndexOf("amazon") != -1)
				{
					return "amazonapp";
				}
				return "android";
			}
		}
	}
}
