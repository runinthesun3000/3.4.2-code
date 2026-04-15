using System;
using UnityEngine;

// Token: 0x02000266 RID: 614
public class TrackPieceData : MonoBehaviour
{
	// Token: 0x170002D1 RID: 721
	// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0000BD06 File Offset: 0x00009F06
	// (set) Token: 0x06000F5E RID: 3934 RVA: 0x0000BCFD File Offset: 0x00009EFD
	public string TrackID
	{
		get
		{
			return this._trackId;
		}
		set
		{
			this._trackId = value;
		}
	}

	// Token: 0x170002D2 RID: 722
	// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0000BD17 File Offset: 0x00009F17
	// (set) Token: 0x06000F60 RID: 3936 RVA: 0x0000BD0E File Offset: 0x00009F0E
	public float Length
	{
		get
		{
			return this._length;
		}
		set
		{
			this._length = value;
		}
	}

	// Token: 0x170002D3 RID: 723
	// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0000BD28 File Offset: 0x00009F28
	// (set) Token: 0x06000F62 RID: 3938 RVA: 0x0000BD1F File Offset: 0x00009F1F
	public float AILength
	{
		get
		{
			return this._aiLength;
		}
		set
		{
			this._aiLength = value;
		}
	}

	// Token: 0x170002D4 RID: 724
	// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0000BD39 File Offset: 0x00009F39
	// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0000BD30 File Offset: 0x00009F30
	public float Radius
	{
		get
		{
			return this._radius;
		}
		set
		{
			this._radius = value;
		}
	}

	// Token: 0x170002D5 RID: 725
	// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0000BD4A File Offset: 0x00009F4A
	// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0000BD41 File Offset: 0x00009F41
	public TrackPieceData.TRACK_PIECE_TYPE PieceType
	{
		get
		{
			return this._pieceType;
		}
		set
		{
			this._pieceType = value;
		}
	}

	// Token: 0x04000F6B RID: 3947
	public string _trackId;

	// Token: 0x04000F6C RID: 3948
	public float _length;

	// Token: 0x04000F6D RID: 3949
	public float _aiLength;

	// Token: 0x04000F6E RID: 3950
	public float _radius;

	// Token: 0x04000F6F RID: 3951
	public float _catchupTranslationMultiplier;

	// Token: 0x04000F70 RID: 3952
	public TrackPieceData.TRACK_PIECE_TYPE _pieceType;

	// Token: 0x02000267 RID: 615
	public enum TRACK_PIECE_TYPE
	{
		// Token: 0x04000F72 RID: 3954
		START,
		// Token: 0x04000F73 RID: 3955
		MID,
		// Token: 0x04000F74 RID: 3956
		MID_R90,
		// Token: 0x04000F75 RID: 3957
		MID_L90,
		// Token: 0x04000F76 RID: 3958
		END,
		// Token: 0x04000F77 RID: 3959
		TIRE_SPIKE,
		// Token: 0x04000F78 RID: 3960
		BOLLARD,
		// Token: 0x04000F79 RID: 3961
		MID_R180,
		// Token: 0x04000F7A RID: 3962
		FLIP_CAR
	}
}
