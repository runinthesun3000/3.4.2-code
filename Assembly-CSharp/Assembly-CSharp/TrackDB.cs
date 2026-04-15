using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000264 RID: 612
public class TrackDB
{
	// Token: 0x06000F54 RID: 3924 RVA: 0x0000BCA9 File Offset: 0x00009EA9
	static TrackDB()
	{
		TrackDB.Initialize();
	}

	// Token: 0x06000F55 RID: 3925 RVA: 0x0000BCBA File Offset: 0x00009EBA
	public static void Initialize()
	{
		TrackDB.LoadMetaData();
	}

	// Token: 0x06000F56 RID: 3926 RVA: 0x000635C4 File Offset: 0x000617C4
	public static void LoadMetaData()
	{
		TextAsset textAsset = Assets.Load("Bundles/environments/trackdb", typeof(TextAsset)) as TextAsset;
		object obj = JSON.Parse(textAsset.text);
		List<TrackDB.TrackMetaData> list = null;
		if (Serialization.Deserialize<List<TrackDB.TrackMetaData>>(Dot.Array("tmt", obj, null), ref list))
		{
			foreach (TrackDB.TrackMetaData trackMetaData in list)
			{
				if (!trackMetaData.trackId.Equals(string.Empty))
				{
					TrackDB._trackMetaDataDicById[trackMetaData.trackId] = trackMetaData;
				}
			}
		}
	}

	// Token: 0x06000F57 RID: 3927 RVA: 0x0006367C File Offset: 0x0006187C
	public static TrackDB.TrackMetaData GetTrackMetaData(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = null;
		if (TrackDB._trackMetaDataDicById.TryGetValue(trackId, out trackMetaData))
		{
			return trackMetaData;
		}
		return null;
	}

	// Token: 0x06000F58 RID: 3928 RVA: 0x000636A0 File Offset: 0x000618A0
	public static string GetTrackPrefabPath(string trackId)
	{
		TrackDB.TrackMetaData trackMetaData = TrackDB.GetTrackMetaData(trackId);
		if (trackMetaData != null)
		{
			return trackMetaData.trackPrefabPath;
		}
		return string.Empty;
	}

	// Token: 0x04000F66 RID: 3942
	public const string TRACK_METADATA_TAG = "tmt";

	// Token: 0x04000F67 RID: 3943
	private static Dictionary<string, TrackDB.TrackMetaData> _trackMetaDataDicById = new Dictionary<string, TrackDB.TrackMetaData>();

	// Token: 0x02000265 RID: 613
	[global::EB.Serializable]
	public class TrackMetaData
	{
		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0000BCC1 File Offset: 0x00009EC1
		public int Hash
		{
			get
			{
				if (this._hash == 0)
				{
					this._hash = global::EB.Hash.StringHash(this.trackId);
				}
				return this._hash;
			}
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x0000BCE5 File Offset: 0x00009EE5
		public override int GetHashCode()
		{
			return this.Hash;
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x0000BCED File Offset: 0x00009EED
		public override bool Equals(object obj)
		{
			return this.GetHashCode() == obj.GetHashCode();
		}

		// Token: 0x04000F68 RID: 3944
		[global::EB.Serializable(Tag = "ti")]
		public string trackId;

		// Token: 0x04000F69 RID: 3945
		[global::EB.Serializable(Tag = "tpp")]
		public string trackPrefabPath;

		// Token: 0x04000F6A RID: 3946
		private int _hash;
	}
}
