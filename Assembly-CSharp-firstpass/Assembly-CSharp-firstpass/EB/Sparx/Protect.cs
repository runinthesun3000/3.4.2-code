using System;
using System.Collections;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000203 RID: 515
	public static class Protect
	{
		// Token: 0x06000D91 RID: 3473 RVA: 0x0003E754 File Offset: 0x0003C954
		public static IEnumerator CalculateSha1(Action<string> cb)
		{
			if (!string.IsNullOrEmpty(Protect._sha1))
			{
				cb(Protect._sha1);
				yield break;
			}
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateSHA1SignatureFromAPK(jarPath, delegate(string sha1)
			{
				Protect._sha1 = sha1;
			}));
			cb(Protect._sha1);
			yield break;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0003E778 File Offset: 0x0003C978
		public static IEnumerator CalculateHmac(string salt, Action<string> cb)
		{
			string chal = string.Empty;
			string jarPath = Application.dataPath.Replace("jar:file://", string.Empty).Split(new char[] { '!' })[0];
			yield return Coroutines.Run(APKSignature.SyncGenerateHMACSignatureFromAPK(jarPath, salt, delegate(string hmac)
			{
				chal = hmac;
			}));
			cb(chal);
			yield break;
		}

		// Token: 0x040008E9 RID: 2281
		private static string _sha1 = string.Empty;
	}
}
