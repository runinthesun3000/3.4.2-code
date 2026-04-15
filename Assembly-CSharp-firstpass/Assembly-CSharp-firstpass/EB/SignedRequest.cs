using System;

namespace EB
{
	// Token: 0x020000A6 RID: 166
	public static class SignedRequest
	{
		// Token: 0x06000531 RID: 1329 RVA: 0x00025878 File Offset: 0x00023A78
		public static byte[] Parse(string contents, Hmac hmac)
		{
			string[] array = contents.Split(new char[] { '.' });
			if (array.Length != 2)
			{
				return null;
			}
			string text = array[0];
			string text2 = array[1];
			hmac.Update(Encoding.GetBytes(text2));
			string text3 = Encoding.ToBase64Url(hmac.Final());
			if (text3 != text)
			{
				return null;
			}
			return Encoding.BytesFromBase64Url(text2);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x000258D8 File Offset: 0x00023AD8
		public static string Stringify(byte[] payload, Hmac hmac)
		{
			string text = Encoding.ToBase64Url(payload);
			hmac.Update(Encoding.GetBytes(text));
			byte[] array = hmac.Final();
			return Encoding.ToBase64Url(array) + "." + text;
		}
	}
}
