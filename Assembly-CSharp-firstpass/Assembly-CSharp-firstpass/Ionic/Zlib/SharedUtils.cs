using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x020002F8 RID: 760
	internal class SharedUtils
	{
		// Token: 0x06001418 RID: 5144 RVA: 0x00012169 File Offset: 0x00010369
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x000630F0 File Offset: 0x000612F0
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x00012171 File Offset: 0x00010371
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0001217E File Offset: 0x0001037E
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}
