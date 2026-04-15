using System;

namespace EB.Net
{
	// Token: 0x020000F2 RID: 242
	public enum WebSocketCloseStatus
	{
		// Token: 0x040004AA RID: 1194
		NormalClosure = 1000,
		// Token: 0x040004AB RID: 1195
		EndpointUnavailable,
		// Token: 0x040004AC RID: 1196
		ProtocolError,
		// Token: 0x040004AD RID: 1197
		InvalidMessageType,
		// Token: 0x040004AE RID: 1198
		Empty = 0,
		// Token: 0x040004AF RID: 1199
		InvalidPayloadData = 1007,
		// Token: 0x040004B0 RID: 1200
		PolicyViolation,
		// Token: 0x040004B1 RID: 1201
		MessageTooBig = 1004,
		// Token: 0x040004B2 RID: 1202
		MandatoryExtension = 1010,
		// Token: 0x040004B3 RID: 1203
		InternalServerError
	}
}
