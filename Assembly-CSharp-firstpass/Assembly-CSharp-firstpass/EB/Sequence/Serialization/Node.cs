using System;
using System.Collections.Generic;
using UnityEngine;

namespace EB.Sequence.Serialization
{
	// Token: 0x0200012E RID: 302
	[Serializable]
	public class Node : ICloneable
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0000A58F File Offset: 0x0000878F
		// (set) Token: 0x0600080B RID: 2059 RVA: 0x0000A59C File Offset: 0x0000879C
		public Type RuntimeType
		{
			get
			{
				return Utils.GetTypeFromName(this.runtimeTypeName);
			}
			set
			{
				this.runtimeTypeName = value.Name;
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00030168 File Offset: 0x0002E368
		public int GetPropertyCount()
		{
			int num = this.properties.Count;
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				num += 1 + propertyArray.items.Count;
			}
			return num;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x000301D8 File Offset: 0x0002E3D8
		public Property FindByHint(string hint)
		{
			foreach (Property property in this.properties)
			{
				PropertyAttribute propertyAttribute = this.GetPropertyAttribute(property.name);
				if (propertyAttribute != null && propertyAttribute.Hint == hint)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0003025C File Offset: 0x0002E45C
		public PropertyAttribute GetPropertyAttribute(string name)
		{
			try
			{
				return Utils.GetPropertyAttribute(this.RuntimeType, name);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0003029C File Offset: 0x0002E49C
		public Property GetOrAddProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			Property property2 = new Property();
			property2.name = name;
			this.properties.Add(property2);
			return property2;
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00030324 File Offset: 0x0002E524
		public Property GetProperty(string name)
		{
			foreach (Property property in this.properties)
			{
				if (property.name == name)
				{
					return property;
				}
			}
			return null;
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x00030394 File Offset: 0x0002E594
		public PropertyArray GetPropertyArray(string name)
		{
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				if (propertyArray.name == name)
				{
					return propertyArray;
				}
			}
			return null;
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x00030404 File Offset: 0x0002E604
		public object Clone()
		{
			Node node = (Node)base.MemberwiseClone();
			node.properties = new List<Property>();
			node.propertyArrays = new List<PropertyArray>();
			foreach (Property property in this.properties)
			{
				node.properties.Add((Property)property.Clone());
			}
			foreach (PropertyArray propertyArray in this.propertyArrays)
			{
				node.propertyArrays.Add((PropertyArray)propertyArray.Clone());
			}
			return node;
		}

		// Token: 0x0400059E RID: 1438
		public NodeType nodeType;

		// Token: 0x0400059F RID: 1439
		public string comment = string.Empty;

		// Token: 0x040005A0 RID: 1440
		public Rect rect = new Rect(0f, 0f, 100f, 100f);

		// Token: 0x040005A1 RID: 1441
		public int id;

		// Token: 0x040005A2 RID: 1442
		public string runtimeTypeName = string.Empty;

		// Token: 0x040005A3 RID: 1443
		public List<Property> properties = new List<Property>();

		// Token: 0x040005A4 RID: 1444
		public List<PropertyArray> propertyArrays = new List<PropertyArray>();
	}
}
