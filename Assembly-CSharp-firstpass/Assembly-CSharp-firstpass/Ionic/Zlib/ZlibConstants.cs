using System;

namespace Ionic.Zlib
{
	// Token: 0x02000300 RID: 768
	public static class ZlibConstants
	{
		// Token: 0x04000F0A RID: 3850
		public const int WindowBitsMax = 15;

		// Token: 0x04000F0B RID: 3851
		public const int WindowBitsDefault = 15;

		// Token: 0x04000F0C RID: 3852
		public const int Z_OK = 0;

		// Token: 0x04000F0D RID: 3853
		public const int Z_STREAM_END = 1;

		// Token: 0x04000F0E RID: 3854
		public const int Z_NEED_DICT = 2;

		// Token: 0x04000F0F RID: 3855
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04000F10 RID: 3856
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04000F11 RID: 3857
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000F12 RID: 3858
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x04000F13 RID: 3859
		public const int WorkingBufferSizeMin = 1024;
	}
}
