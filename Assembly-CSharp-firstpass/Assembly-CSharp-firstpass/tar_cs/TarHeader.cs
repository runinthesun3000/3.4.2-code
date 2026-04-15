using System;
using System.Net;
using System.Text;

namespace tar_cs
{
	// Token: 0x020002DE RID: 734
	internal class TarHeader : ITarHeader
	{
		// Token: 0x06001320 RID: 4896 RVA: 0x0005B348 File Offset: 0x00059548
		public TarHeader()
		{
			this.Mode = 511;
			this.UserId = 61;
			this.GroupId = 61;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x000117C0 File Offset: 0x0000F9C0
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x000117D7 File Offset: 0x0000F9D7
		public virtual string FileName
		{
			get
			{
				return this.fileName.Replace("\0", string.Empty);
			}
			set
			{
				if (value.Length > 100)
				{
					throw new TarException("A file name can not be more than 100 chars long");
				}
				this.fileName = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x000117F8 File Offset: 0x0000F9F8
		// (set) Token: 0x06001324 RID: 4900 RVA: 0x00011800 File Offset: 0x0000FA00
		public int Mode { get; set; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00011809 File Offset: 0x0000FA09
		public string ModeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.Mode, 8), 7, '0', true);
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00011820 File Offset: 0x0000FA20
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x00011828 File Offset: 0x0000FA28
		public int UserId { get; set; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x0005B39C File Offset: 0x0005959C
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x00011831 File Offset: 0x0000FA31
		public virtual string UserName
		{
			get
			{
				return this.UserId.ToString();
			}
			set
			{
				this.UserId = int.Parse(value);
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x0001183F File Offset: 0x0000FA3F
		public string UserIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.UserId, 8), 7, '0', true);
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00011856 File Offset: 0x0000FA56
		// (set) Token: 0x0600132C RID: 4908 RVA: 0x0001185E File Offset: 0x0000FA5E
		public int GroupId { get; set; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x0005B3B8 File Offset: 0x000595B8
		// (set) Token: 0x0600132E RID: 4910 RVA: 0x00011867 File Offset: 0x0000FA67
		public virtual string GroupName
		{
			get
			{
				return this.GroupId.ToString();
			}
			set
			{
				this.GroupId = int.Parse(value);
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x00011875 File Offset: 0x0000FA75
		public string GroupIdString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.GroupId, 8), 7, '0', true);
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0001188C File Offset: 0x0000FA8C
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x00011894 File Offset: 0x0000FA94
		public long SizeInBytes { get; set; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x0001189D File Offset: 0x0000FA9D
		public string SizeString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.SizeInBytes, 8), 11, '0', true);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x000118B5 File Offset: 0x0000FAB5
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x000118BD File Offset: 0x0000FABD
		public DateTime LastModification { get; set; }

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x0005B3D4 File Offset: 0x000595D4
		public string LastModificationString
		{
			get
			{
				long num = (long)(this.LastModification - this.TheEpoch).TotalSeconds;
				return TarHeader.AddChars(Convert.ToString(num, 8), 11, '0', true);
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x000118C6 File Offset: 0x0000FAC6
		public string HeaderChecksumString
		{
			get
			{
				return TarHeader.AddChars(Convert.ToString(this.headerChecksum, 8), 6, '0', true);
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001337 RID: 4919 RVA: 0x000118DD File Offset: 0x0000FADD
		public virtual int HeaderSize
		{
			get
			{
				return 512;
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0005B410 File Offset: 0x00059610
		private static string AddChars(string str, int num, char ch, bool isLeading)
		{
			for (int i = num - str.Length; i > 0; i--)
			{
				if (isLeading)
				{
					str = ch + str;
				}
				else
				{
					str += ch;
				}
			}
			return str;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x000118E4 File Offset: 0x0000FAE4
		public byte[] GetBytes()
		{
			return this.buffer;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0005B460 File Offset: 0x00059660
		public virtual bool UpdateHeaderFromBytes()
		{
			this.FileName = Encoding.ASCII.GetString(this.buffer, 0, 100);
			this.Mode = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 100, 7), 8);
			this.UserId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 108, 7), 8);
			this.GroupId = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 116, 7), 8);
			if ((this.buffer[124] & 128) == 128)
			{
				long num = BitConverter.ToInt64(this.buffer, 128);
				this.SizeInBytes = IPAddress.NetworkToHostOrder(num);
			}
			else
			{
				this.SizeInBytes = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 124, 11), 8);
			}
			long num2 = Convert.ToInt64(Encoding.ASCII.GetString(this.buffer, 136, 11));
			this.LastModification = this.TheEpoch.AddSeconds((double)num2);
			int num3 = Convert.ToInt32(Encoding.ASCII.GetString(this.buffer, 148, 6));
			this.RecalculateChecksum(this.buffer);
			if ((long)num3 == this.headerChecksum)
			{
				return true;
			}
			this.RecalculateAltChecksum(this.buffer);
			return (long)num3 == this.headerChecksum;
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0005B5C0 File Offset: 0x000597C0
		private void RecalculateAltChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				if ((b & 128) == 128)
				{
					this.headerChecksum -= (long)(b ^ 128);
				}
				else
				{
					this.headerChecksum += (long)b;
				}
			}
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0005B644 File Offset: 0x00059844
		public virtual byte[] GetHeaderValue()
		{
			for (int i = 0; i < 512; i++)
			{
				this.buffer[i] = 0;
			}
			if (string.IsNullOrEmpty(this.FileName))
			{
				throw new TarException("FileName can not be empty.");
			}
			if (this.FileName.Length >= 100)
			{
				throw new TarException("FileName is too long. It must be less than 100 bytes.");
			}
			Encoding.ASCII.GetBytes(TarHeader.AddChars(this.FileName, 100, '\0', false)).CopyTo(this.buffer, 0);
			Encoding.ASCII.GetBytes(this.ModeString).CopyTo(this.buffer, 100);
			Encoding.ASCII.GetBytes(this.UserIdString).CopyTo(this.buffer, 108);
			Encoding.ASCII.GetBytes(this.GroupIdString).CopyTo(this.buffer, 116);
			Encoding.ASCII.GetBytes(this.SizeString).CopyTo(this.buffer, 124);
			Encoding.ASCII.GetBytes(this.LastModificationString).CopyTo(this.buffer, 136);
			this.RecalculateChecksum(this.buffer);
			Encoding.ASCII.GetBytes(this.HeaderChecksumString).CopyTo(this.buffer, 148);
			return this.buffer;
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0005B794 File Offset: 0x00059994
		protected virtual void RecalculateChecksum(byte[] buf)
		{
			Encoding.ASCII.GetBytes("        ").CopyTo(buf, 148);
			this.headerChecksum = 0L;
			foreach (byte b in buf)
			{
				this.headerChecksum += (long)b;
			}
		}

		// Token: 0x04000DB1 RID: 3505
		private readonly byte[] buffer = new byte[512];

		// Token: 0x04000DB2 RID: 3506
		private long headerChecksum;

		// Token: 0x04000DB3 RID: 3507
		private string fileName;

		// Token: 0x04000DB4 RID: 3508
		protected readonly DateTime TheEpoch = new DateTime(1970, 1, 1, 0, 0, 0);
	}
}
