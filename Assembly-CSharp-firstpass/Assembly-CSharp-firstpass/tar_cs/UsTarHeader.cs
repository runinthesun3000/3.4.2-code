using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x020002E1 RID: 737
	internal class UsTarHeader : TarHeader
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x0001195C File Offset: 0x0000FB5C
		// (set) Token: 0x0600134C RID: 4940 RVA: 0x00011973 File Offset: 0x0000FB73
		public override string UserName
		{
			get
			{
				return this.userName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("user name can not be longer than 32 chars");
				}
				this.userName = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x00011994 File Offset: 0x0000FB94
		// (set) Token: 0x0600134E RID: 4942 RVA: 0x000119AB File Offset: 0x0000FBAB
		public override string GroupName
		{
			get
			{
				return this.groupName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 32)
				{
					throw new TarException("group name can not be longer than 32 chars");
				}
				this.groupName = value;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x000119CC File Offset: 0x0000FBCC
		// (set) Token: 0x06001350 RID: 4944 RVA: 0x0005BC48 File Offset: 0x00059E48
		public override string FileName
		{
			get
			{
				return this.namePrefix.Replace("\0", string.Empty) + base.FileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					if (value.Length > 255)
					{
						throw new TarException("UsTar fileName can not be longer thatn 255 chars");
					}
					int num = value.Length - 100;
					while (!UsTarHeader.IsPathSeparator(value[num]))
					{
						num++;
						if (num == value.Length)
						{
							break;
						}
					}
					if (num == value.Length)
					{
						num = value.Length - 100;
					}
					this.namePrefix = value.Substring(0, num);
					base.FileName = value.Substring(num, value.Length - num);
				}
				else
				{
					base.FileName = value;
				}
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x0005BCF8 File Offset: 0x00059EF8
		public override bool UpdateHeaderFromBytes()
		{
			byte[] bytes = base.GetBytes();
			this.UserName = Encoding.ASCII.GetString(bytes, 265, 32);
			this.GroupName = Encoding.ASCII.GetString(bytes, 297, 32);
			this.namePrefix = Encoding.ASCII.GetString(bytes, 347, 157);
			return base.UpdateHeaderFromBytes();
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x000119FD File Offset: 0x0000FBFD
		private static bool IsPathSeparator(char ch)
		{
			return ch == '\\' || ch == '/' || ch == '|';
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x0005BD60 File Offset: 0x00059F60
		public override byte[] GetHeaderValue()
		{
			byte[] headerValue = base.GetHeaderValue();
			Encoding.ASCII.GetBytes("ustar").CopyTo(headerValue, 257);
			Encoding.ASCII.GetBytes("  ").CopyTo(headerValue, 262);
			Encoding.ASCII.GetBytes(this.UserName).CopyTo(headerValue, 265);
			Encoding.ASCII.GetBytes(this.GroupName).CopyTo(headerValue, 297);
			Encoding.ASCII.GetBytes(this.namePrefix).CopyTo(headerValue, 347);
			if (this.SizeInBytes >= 8589934591L)
			{
				byte[] bytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(this.SizeInBytes));
				UsTarHeader.SetMarker(UsTarHeader.AlignTo12(bytes)).CopyTo(headerValue, 124);
			}
			this.RecalculateChecksum(headerValue);
			Encoding.ASCII.GetBytes(base.HeaderChecksumString).CopyTo(headerValue, 148);
			return headerValue;
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00011A17 File Offset: 0x0000FC17
		private static byte[] SetMarker(byte[] bytes)
		{
			int num = 0;
			bytes[num] |= 128;
			return bytes;
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x0005BE54 File Offset: 0x0005A054
		private static byte[] AlignTo12(byte[] bytes)
		{
			byte[] array = new byte[12];
			bytes.CopyTo(array, 12 - bytes.Length);
			return array;
		}

		// Token: 0x04000DBE RID: 3518
		private const string magic = "ustar";

		// Token: 0x04000DBF RID: 3519
		private const string version = "  ";

		// Token: 0x04000DC0 RID: 3520
		private string groupName;

		// Token: 0x04000DC1 RID: 3521
		private string namePrefix = string.Empty;

		// Token: 0x04000DC2 RID: 3522
		private string userName;
	}
}
