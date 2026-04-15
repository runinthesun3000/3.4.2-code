using System;
using System.Collections.Generic;
using EB.Director;
using UnityEngine;

// Token: 0x020000BA RID: 186
public class DirectorInformation : MonoBehaviour
{
	// Token: 0x040003CA RID: 970
	public static bool Paused = false;

	// Token: 0x040003CB RID: 971
	public static string CameraToLerpFrom;

	// Token: 0x040003CC RID: 972
	public static Vector3 LastPosition = Vector3.zero;

	// Token: 0x040003CD RID: 973
	public static Quaternion LastRotation = Quaternion.identity;

	// Token: 0x040003CE RID: 974
	public static float LastFOV = 45f;

	// Token: 0x040003CF RID: 975
	public static float LastTimeScale = 1f;

	// Token: 0x040003D0 RID: 976
	public static bool ACameraIsLerping = false;

	// Token: 0x040003D1 RID: 977
	public static List<EB.Director.Component> LocalToWorldDirectors = new List<EB.Director.Component>();

	// Token: 0x040003D2 RID: 978
	public static bool LerpToNextCamera = false;

	// Token: 0x040003D3 RID: 979
	public static float LerpTime = 1f;

	// Token: 0x040003D4 RID: 980
	public static float LerpProgress = 0f;

	// Token: 0x040003D5 RID: 981
	public static DirectorInformation.RaceState CurrentRaceState = DirectorInformation.RaceState.NECK_WINNING;

	// Token: 0x020000BB RID: 187
	public enum RaceState
	{
		// Token: 0x040003D7 RID: 983
		REALLY_WINNING,
		// Token: 0x040003D8 RID: 984
		WINNING,
		// Token: 0x040003D9 RID: 985
		NECK_WINNING,
		// Token: 0x040003DA RID: 986
		NECK_LOSING,
		// Token: 0x040003DB RID: 987
		LOSING,
		// Token: 0x040003DC RID: 988
		REALLY_LOSING
	}
}
