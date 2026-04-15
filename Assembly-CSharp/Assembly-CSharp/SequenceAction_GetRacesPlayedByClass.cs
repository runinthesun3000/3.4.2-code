using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;

// Token: 0x020000AE RID: 174
[MenuItem(Path = "Actions/Get Races Played By Class")]
public class SequenceAction_GetRacesPlayedByClass : global::EB.Sequence.Runtime.Action
{
	// Token: 0x0600048B RID: 1163 RVA: 0x00028FE4 File Offset: 0x000271E4
	[Entry]
	public void In()
	{
		if (Profile.Instance != null)
		{
			float racesPlayedByClass = Profile.Instance.GetRacesPlayedByClass((MapManager.Class)this._mapClass);
			Debug.LogWarning("Races played in class {0} == {1}", new object[]
			{
				(MapManager.Class)this._mapClass,
				racesPlayedByClass
			});
			this._racesPlayed.Value = racesPlayedByClass;
		}
		this.Out.Invoke();
	}

	// Token: 0x040004AE RID: 1198
	[Property(MapTo = typeof(MapManager.Class))]
	public int _mapClass = 1;

	// Token: 0x040004AF RID: 1199
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _racesPlayed = new Variable();

	// Token: 0x040004B0 RID: 1200
	[Trigger]
	public Trigger Out = new Trigger();
}
