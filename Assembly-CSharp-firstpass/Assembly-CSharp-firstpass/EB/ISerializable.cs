using System;

namespace EB
{
	// Token: 0x020000AC RID: 172
	public interface ISerializable
	{
		// Token: 0x06000553 RID: 1363
		object Serialize();

		// Token: 0x06000554 RID: 1364
		void Deserialize(object src);
	}
}
