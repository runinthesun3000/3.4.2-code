using System;
using System.Collections;
using EB.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000071 RID: 113
	public static class Debug
	{
		// Token: 0x0600040A RID: 1034 RVA: 0x00007BBD File Offset: 0x00005DBD
		public static string Format(object message, params object[] args)
		{
			if (args.Length == 0)
			{
				return message.ToString();
			}
			return string.Format(Debug._provider, message.ToString(), args);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00007BDB File Offset: 0x00005DDB
		public static void LogIf(bool condition, object message, params object[] args)
		{
			if (condition)
			{
				Debug.Log(message, args);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0002036C File Offset: 0x0001E56C
		public static void Log(object message, params object[] args)
		{
			string text = DateTime.UtcNow.ToString() + " I:" + Debug.Format(message, args);
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(text);
			}
			Debug.Log(text);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000203D0 File Offset: 0x0001E5D0
		public static void LogWarning(object message, params object[] args)
		{
			string text = DateTime.UtcNow.ToString() + " W:" + Debug.Format(message, args);
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(text);
			}
			Debug.LogWarning(text);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00020434 File Offset: 0x0001E634
		public static void LogError(object message, params object[] args)
		{
			string text = DateTime.UtcNow.ToString() + " E:" + Debug.Format(message, args);
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				Debug._buffer.Push(text);
			}
			Debug.LogError(text);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00020498 File Offset: 0x0001E698
		public static void Dump(Hashtable table)
		{
			ArrayList arrayList = new ArrayList();
			CircularBuffer buffer = Debug._buffer;
			lock (buffer)
			{
				foreach (object obj in Debug._buffer)
				{
					string text = (string)obj;
					arrayList.Add(text);
				}
			}
			table["log"] = arrayList;
		}

		// Token: 0x040002AE RID: 686
		private static CircularBuffer _buffer = new CircularBuffer(256);

		// Token: 0x040002AF RID: 687
		private static Debug.FormatProvider _provider = new Debug.FormatProvider();

		// Token: 0x02000072 RID: 114
		private class FormatProvider : IFormatProvider, ICustomFormatter
		{
			// Token: 0x06000411 RID: 1041 RVA: 0x00007BE7 File Offset: 0x00005DE7
			public object GetFormat(Type formatType)
			{
				return this;
			}

			// Token: 0x06000412 RID: 1042 RVA: 0x00020528 File Offset: 0x0001E728
			public string Format(string format, object arg, IFormatProvider formatProvider)
			{
				string text = string.Empty;
				if (arg != null)
				{
					text = arg.ToString();
					if (arg is ICollection)
					{
						text = JSON.Stringify(arg) ?? text;
					}
				}
				else
				{
					text = "null";
				}
				return text;
			}
		}
	}
}
