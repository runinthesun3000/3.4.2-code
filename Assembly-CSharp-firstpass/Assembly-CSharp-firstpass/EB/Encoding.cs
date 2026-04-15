using System;
using System.Text;

namespace EB
{
	// Token: 0x02000076 RID: 118
	public static class Encoding
	{
		// Token: 0x06000422 RID: 1058 RVA: 0x00007C16 File Offset: 0x00005E16
		public static byte[] GetBytes(string str)
		{
			return Encoding._encoding.GetBytes(str ?? string.Empty);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00007C2F File Offset: 0x00005E2F
		public static string GetString(byte[] bytes)
		{
			return Encoding._encoding.GetString(bytes);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00020B20 File Offset: 0x0001ED20
		public static string GetString(Buffer buffer)
		{
			ArraySegment<byte> arraySegment = buffer.ToArraySegment(true);
			return Encoding.GetString(arraySegment.Array, arraySegment.Offset, arraySegment.Count);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00007C3C File Offset: 0x00005E3C
		public static string GetString(byte[] bytes, int offset, int count)
		{
			return Encoding._encoding.GetString(bytes, offset, count);
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00007C4B File Offset: 0x00005E4B
		public static string ToBase64String(byte[] bytes)
		{
			return Convert.ToBase64String(bytes);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x00007C53 File Offset: 0x00005E53
		public static byte[] FromBase64String(string base64)
		{
			return Convert.FromBase64String(base64);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00020B50 File Offset: 0x0001ED50
		public static string ToBase64Url(byte[] data)
		{
			string text = Convert.ToBase64String(data);
			text = text.Replace("=", string.Empty);
			text = text.Replace("+", "-");
			return text.Replace("/", "_");
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x00007C5B File Offset: 0x00005E5B
		public static string ToBase64Url(string data)
		{
			return Encoding.ToBase64Url(Encoding.GetBytes(data));
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00020B98 File Offset: 0x0001ED98
		public static byte[] BytesFromBase64Url(string base64Url)
		{
			string text = base64Url.Replace("-", "+");
			text = text.Replace("_", "/");
			while (text.Length % 4 != 0)
			{
				text += '=';
			}
			return Convert.FromBase64String(text);
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00007C68 File Offset: 0x00005E68
		public static string StringFromBase64Url(string base64Url)
		{
			return Encoding.GetString(Encoding.BytesFromBase64Url(base64Url));
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00020BF0 File Offset: 0x0001EDF0
		public static byte[] FromHexString(string str)
		{
			str = str.Replace(" ", string.Empty);
			if ((str.Length & 1) != 0)
			{
				throw new Exception("str must be even length");
			}
			int num = str.Length / 2;
			byte[] array = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = Convert.ToByte(str.Substring(i * 2, 2), 16);
			}
			return array;
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x00007C75 File Offset: 0x00005E75
		public static string ToHexString(byte[] bytes, int spacing = 0)
		{
			return Encoding.ToHexString(bytes, 0, bytes.Length, spacing);
		}

		// Token: 0x0600042E RID: 1070 RVA: 0x00020C60 File Offset: 0x0001EE60
		public static string ToHexString(byte[] bytes, int offset, int count, int spacing = 0)
		{
			StringBuilder stringBuilder = new StringBuilder(count * 2);
			string text = string.Empty;
			for (int i = 0; i < spacing; i++)
			{
				text += " ";
			}
			for (int j = 0; j < count; j++)
			{
				stringBuilder.AppendFormat("{0:X2}", bytes[offset + j]);
				stringBuilder.Append(text);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040002B4 RID: 692
		private static Encoding _encoding = Encoding.UTF8;
	}
}
