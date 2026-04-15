using System;

namespace EB.Net
{
	// Token: 0x020000F4 RID: 244
	public enum WebSocketOpCode
	{
		// Token: 0x040004BB RID: 1211
		Continuation,
		// Token: 0x040004BC RID: 1212
		Text,
		// Token: 0x040004BD RID: 1213
		Binary,
		// Token: 0x040004BE RID: 1214
		Close = 8,
		// Token: 0x040004BF RID: 1215
		Ping,
		// Token: 0x040004C0 RID: 1216
		Pong,
		// Token: 0x040004C1 RID: 1217
		Control = 8
	}
}
