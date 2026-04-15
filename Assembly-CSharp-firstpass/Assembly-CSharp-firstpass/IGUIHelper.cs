using System;
using UnityEngine;

// Token: 0x0200000E RID: 14
public interface IGUIHelper
{
	// Token: 0x06000069 RID: 105
	Enum EnumField(string label, Enum selected);

	// Token: 0x0600006A RID: 106
	Color ColorField(string label, Color color);

	// Token: 0x0600006B RID: 107
	Vector3 Vector3Field(string label, Vector3 val);

	// Token: 0x0600006C RID: 108
	float FloatField(string label, float val);

	// Token: 0x0600006D RID: 109
	string TextField(string label, string val);

	// Token: 0x0600006E RID: 110
	global::UnityEngine.Object ObjectField(string label, Type type, global::UnityEngine.Object obj);
}
