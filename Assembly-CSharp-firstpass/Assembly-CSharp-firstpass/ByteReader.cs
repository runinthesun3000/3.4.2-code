using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x0200027B RID: 635
public class ByteReader
{
	// Token: 0x06001005 RID: 4101 RVA: 0x0000F47A File Offset: 0x0000D67A
	public ByteReader(byte[] bytes)
	{
		this.mBuffer = bytes;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x0000F489 File Offset: 0x0000D689
	public ByteReader(TextAsset asset)
	{
		this.mBuffer = asset.bytes;
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06001007 RID: 4103 RVA: 0x0000F49D File Offset: 0x0000D69D
	public bool canRead
	{
		get
		{
			return this.mBuffer != null && this.mOffset < this.mBuffer.Length;
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x0000F4BD File Offset: 0x0000D6BD
	private static string ReadLine(byte[] buffer, int start, int count)
	{
		return Encoding.UTF8.GetString(buffer, start, count);
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x0004A604 File Offset: 0x00048804
	public string ReadLine()
	{
		int num = this.mBuffer.Length;
		while (this.mOffset < num && this.mBuffer[this.mOffset] < 32)
		{
			this.mOffset++;
		}
		int i = this.mOffset;
		if (i < num)
		{
			while (i < num)
			{
				int num2 = (int)this.mBuffer[i++];
				if (num2 == 10 || num2 == 13)
				{
					IL_0081:
					string text = ByteReader.ReadLine(this.mBuffer, this.mOffset, i - this.mOffset - 1);
					this.mOffset = i;
					return text;
				}
			}
			i++;
			goto IL_0081;
		}
		this.mOffset = num;
		return null;
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x0004A6C4 File Offset: 0x000488C4
	public Dictionary<string, string> ReadDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		char[] array = new char[] { '=' };
		while (this.canRead)
		{
			string text = this.ReadLine();
			if (text == null)
			{
				break;
			}
			string[] array2 = text.Split(array, 2, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 2)
			{
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				dictionary[text2] = text3;
			}
		}
		return dictionary;
	}

	// Token: 0x04000B63 RID: 2915
	private byte[] mBuffer;

	// Token: 0x04000B64 RID: 2916
	private int mOffset;
}
