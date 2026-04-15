using System;

namespace EB.Sparx
{
	// Token: 0x020001EE RID: 494
	public class Packet
	{
		// Token: 0x06000CAD RID: 3245 RVA: 0x0000CED6 File Offset: 0x0000B0D6
		public Packet(Channel channel, Buffer buffer)
		{
			this.Channel = channel;
			this.Data = buffer;
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		public Packet(Channel channel, byte[] data)
			: this(channel, new Buffer(data, true))
		{
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public Packet(Channel channel, string message)
			: this(channel, Encoding.GetBytes(message))
		{
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x06000CB0 RID: 3248 RVA: 0x0000CF0B File Offset: 0x0000B10B
		// (set) Token: 0x06000CB1 RID: 3249 RVA: 0x0000CF13 File Offset: 0x0000B113
		public Channel Channel { get; set; }

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000CB2 RID: 3250 RVA: 0x0000CF1C File Offset: 0x0000B11C
		// (set) Token: 0x06000CB3 RID: 3251 RVA: 0x0000CF24 File Offset: 0x0000B124
		public Buffer Data { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0000CF2D File Offset: 0x0000B12D
		public string Utf8Data
		{
			get
			{
				return Encoding.GetString(this.Data);
			}
		}
	}
}
