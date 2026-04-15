using System;
using System.IO;

namespace tar_cs
{
	// Token: 0x020002E0 RID: 736
	public class TarWriter : LegacyTarWriter
	{
		// Token: 0x06001345 RID: 4933 RVA: 0x0001191E File Offset: 0x0000FB1E
		public TarWriter(Stream writeStream)
			: base(writeStream)
		{
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0005BB10 File Offset: 0x00059D10
		protected override void WriteHeader(string name, DateTime lastModificationTime, long count, int userId, int groupId, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userId,
				UserName = Convert.ToString(userId, 8),
				GroupId = groupId,
				GroupName = Convert.ToString(groupId, 8),
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0005BB88 File Offset: 0x00059D88
		protected virtual void WriteHeader(string name, DateTime lastModificationTime, long count, string userName, string groupName, int mode)
		{
			UsTarHeader usTarHeader = new UsTarHeader
			{
				FileName = name,
				LastModification = lastModificationTime,
				SizeInBytes = count,
				UserId = userName.GetHashCode(),
				UserName = userName,
				GroupId = groupName.GetHashCode(),
				GroupName = groupName,
				Mode = mode
			};
			this.OutStream.Write(usTarHeader.GetHeaderValue(), 0, usTarHeader.HeaderSize);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0005BBFC File Offset: 0x00059DFC
		public virtual void Write(string name, long dataSizeInBytes, string userName, string groupName, int mode, DateTime lastModificationTime, WriteDataDelegate writeDelegate)
		{
			DataWriter dataWriter = new DataWriter(this.OutStream, dataSizeInBytes);
			this.WriteHeader(name, lastModificationTime, dataSizeInBytes, userName, groupName, mode);
			while (dataWriter.CanWrite)
			{
				writeDelegate(dataWriter);
			}
			base.AlignTo512(dataSizeInBytes, false);
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00011927 File Offset: 0x0000FB27
		public void Write(Stream data, long dataSizeInBytes, string fileName, string userId, string groupId, int mode, DateTime lastModificationTime)
		{
			this.WriteHeader(fileName, lastModificationTime, dataSizeInBytes, userId, groupId, mode);
			base.WriteContent(dataSizeInBytes, data);
			base.AlignTo512(dataSizeInBytes, false);
		}
	}
}
