using System;
using System.Collections.Generic;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x0200014C RID: 332
[MenuItem(Path = "Variables/Race Track", VariableType = typeof(SequenceVariable_RaceTrack.RaceTrackInfo))]
public class SequenceVariable_RaceTrack : Variable
{
	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x0600066B RID: 1643 RVA: 0x000072BD File Offset: 0x000054BD
	// (set) Token: 0x0600066C RID: 1644 RVA: 0x000072C5 File Offset: 0x000054C5
	public override object Value
	{
		get
		{
			return this._raceTrackInfo;
		}
		set
		{
			this._raceTrackInfo = (SequenceVariable_RaceTrack.RaceTrackInfo)value;
		}
	}

	// Token: 0x040006CB RID: 1739
	public SequenceVariable_RaceTrack.RaceTrackInfo _raceTrackInfo;

	// Token: 0x0200014D RID: 333
	public class RaceTrackInfo
	{
		// Token: 0x040006CC RID: 1740
		public List<float> _heistGateTimeList = new List<float>();

		// Token: 0x040006CD RID: 1741
		public float _totalTrackLength;

		// Token: 0x040006CE RID: 1742
		public float _totalTrackLengthAI;
	}
}
