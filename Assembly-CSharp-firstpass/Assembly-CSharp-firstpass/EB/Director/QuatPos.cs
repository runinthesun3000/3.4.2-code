using System;
using UnityEngine;

namespace EB.Director
{
	// Token: 0x020000B7 RID: 183
	public struct QuatPos
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x000276D0 File Offset: 0x000258D0
		public static QuatPos FromTransformGlobal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.rotation;
			quatPos.pos = t.position;
			return quatPos;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x000276F8 File Offset: 0x000258F8
		public static QuatPos FromTransformLocal(Transform t)
		{
			QuatPos quatPos;
			quatPos.quat = t.localRotation;
			quatPos.pos = t.localPosition;
			return quatPos;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000884B File Offset: 0x00006A4B
		public static QuatPos FromTransform(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				return QuatPos.FromTransformLocal(t);
			}
			return QuatPos.FromTransformGlobal(t);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00027720 File Offset: 0x00025920
		public void Apply(Transform t, SpaceType space)
		{
			if (space == SpaceType.Local)
			{
				t.localPosition = this.pos;
				t.localRotation = this.quat;
			}
			else if (space == SpaceType.World)
			{
				t.position = this.pos;
				t.rotation = this.quat;
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00027770 File Offset: 0x00025970
		public static QuatPos Lerp(QuatPos from, QuatPos to, float t)
		{
			QuatPos quatPos;
			quatPos.quat = Quaternion.Lerp(from.quat, to.quat, t);
			quatPos.pos = Vector3.Lerp(from.pos, to.pos, t);
			return quatPos;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00008861 File Offset: 0x00006A61
		public override string ToString()
		{
			return "quat: " + this.quat.ToString() + " pos: " + this.pos.ToString();
		}

		// Token: 0x040003C3 RID: 963
		public Quaternion quat;

		// Token: 0x040003C4 RID: 964
		public Vector3 pos;
	}
}
