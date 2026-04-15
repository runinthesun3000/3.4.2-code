using System;
using System.Collections.Generic;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class PropertyArray : ICloneable
	{
		// Token: 0x06000807 RID: 2055 RVA: 0x0002FFE4 File Offset: 0x0002E1E4
		public bool Resize(int count)
		{
			bool flag = false;
			if (count < this.items.Count)
			{
				this.items.RemoveRange(count, this.items.Count - count);
				flag = true;
			}
			else
			{
				while (this.items.Count < count)
				{
					Property property = new Property();
					property.name = string.Format("{0}[{1}]", this.name, this.items.Count);
					property.type = this.type;
					this.items.Add(property);
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00030084 File Offset: 0x0002E284
		public object Clone()
		{
			PropertyArray propertyArray = (PropertyArray)base.MemberwiseClone();
			propertyArray.items = new List<Property>();
			foreach (Property property in this.items)
			{
				propertyArray.items.Add((Property)property.Clone());
			}
			return propertyArray;
		}

		// Token: 0x0400059B RID: 1435
		public string name = string.Empty;

		// Token: 0x0400059C RID: 1436
		public PropertyType type;

		// Token: 0x0400059D RID: 1437
		public List<Property> items = new List<Property>();
	}
}
