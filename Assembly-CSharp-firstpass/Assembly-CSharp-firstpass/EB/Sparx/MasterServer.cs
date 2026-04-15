using System;

namespace EB.Sparx
{
	// Token: 0x020001F5 RID: 501
	public class MasterServer
	{
		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003DFD0 File Offset: 0x0003C1D0
		public MasterServer(object data)
		{
			this.EndPoint = Dot.String("endpoint", data, string.Empty);
			this.Token = Dot.String("token", data, string.Empty);
			this.Name = Dot.String("name", data, string.Empty);
			this.PingPort = Dot.Integer("pingPort", data, 0);
			this.Ping = 0;
			if (!string.IsNullOrEmpty(this.EndPoint))
			{
				this.Hostname = new Uri(this.EndPoint).Host;
			}
			this.Games = new MasterServerGame[0];
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x0000D277 File Offset: 0x0000B477
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x0000D27F File Offset: 0x0000B47F
		public string EndPoint { get; private set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x0000D288 File Offset: 0x0000B488
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x0000D290 File Offset: 0x0000B490
		public string Token { get; private set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x0000D299 File Offset: 0x0000B499
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x0000D2A1 File Offset: 0x0000B4A1
		public string Name { get; private set; }

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0000D2AA File Offset: 0x0000B4AA
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x0000D2B2 File Offset: 0x0000B4B2
		public string Hostname { get; private set; }

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0000D2BB File Offset: 0x0000B4BB
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x0000D2C3 File Offset: 0x0000B4C3
		public int PingPort { get; set; }

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0000D2CC File Offset: 0x0000B4CC
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x0000D2D4 File Offset: 0x0000B4D4
		public int Ping { get; set; }

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0000D2DD File Offset: 0x0000B4DD
		public bool Down
		{
			get
			{
				return this.Ping < 0;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000CFF RID: 3327 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		// (set) Token: 0x06000D00 RID: 3328 RVA: 0x0000D2F0 File Offset: 0x0000B4F0
		public MasterServerGame[] Games { get; set; }

		// Token: 0x06000D01 RID: 3329 RVA: 0x0003E070 File Offset: 0x0003C270
		public EndPoint CreateEndPoint()
		{
			return EndPointFactory.Create(this.EndPoint, new EndPointOptions
			{
				Key = Encoding.GetBytes(this.Token),
				Protocol = "io.sparx.master-client",
				ActivityTimeout = 30000
			});
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0003E0BC File Offset: 0x0003C2BC
		public override bool Equals(object obj)
		{
			if (obj is MasterServer)
			{
				MasterServer masterServer = (MasterServer)obj;
				if (masterServer.EndPoint == this.EndPoint)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003E0F4 File Offset: 0x0003C2F4
		public int CompareTo(MasterServer other)
		{
			if (this.Down != other.Down)
			{
				return (!this.Down) ? (-1) : 1;
			}
			if (this.Ping != other.Ping)
			{
				return (this.Ping >= other.Ping) ? 1 : (-1);
			}
			return 0;
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0000D2F9 File Offset: 0x0000B4F9
		public override int GetHashCode()
		{
			return this.EndPoint.GetHashCode();
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0000D306 File Offset: 0x0000B506
		public override string ToString()
		{
			return Debug.Format("[MasterServer: EndPoint={0}, Players={1}, Name={2}, Ping={3}]", new object[] { this.EndPoint, this.PlayerCount, this.Name, this.Ping });
		}

		// Token: 0x040008A0 RID: 2208
		public int GameCount;

		// Token: 0x040008A1 RID: 2209
		public int PlayerCount;
	}
}
