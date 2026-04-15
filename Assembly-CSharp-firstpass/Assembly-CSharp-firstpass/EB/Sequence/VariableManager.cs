using System;
using System.Collections;
using EB.Sequence.Runtime;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000FA RID: 250
	public class VariableManager : MonoBehaviour
	{
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00009A87 File Offset: 0x00007C87
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x00009A8E File Offset: 0x00007C8E
		public static VariableManager Instance { get; private set; }

		// Token: 0x0600075A RID: 1882 RVA: 0x0002E920 File Offset: 0x0002CB20
		public void AddNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				this._listeners[name] = arrayList;
			}
			arrayList.Remove(node);
			arrayList.Add(node);
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0002E968 File Offset: 0x0002CB68
		public void RmvNode(Node node, string name)
		{
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				arrayList.Remove(node);
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00009A96 File Offset: 0x00007C96
		public void Awake()
		{
			VariableManager.Instance = this;
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x0002E994 File Offset: 0x0002CB94
		public double GetNumber(string name, double defaultV)
		{
			object variable = this.GetVariable(name);
			double num;
			if (variable != null && double.TryParse(variable.ToString(), out num))
			{
				return num;
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0002E9D4 File Offset: 0x0002CBD4
		public string GetString(string name, string defaultV)
		{
			object variable = this.GetVariable(name);
			if (variable != null)
			{
				return variable.ToString();
			}
			this.SetVariable(name, defaultV);
			return defaultV;
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00009A9E File Offset: 0x00007C9E
		public virtual object GetVariable(string name)
		{
			return this._values[name];
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00009AAC File Offset: 0x00007CAC
		public void RemoveVariable(string name)
		{
			this._values.Remove(name);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0002EA00 File Offset: 0x0002CC00
		public void SetVariable(string name, object value)
		{
			this._values[name] = value;
			ArrayList arrayList = (ArrayList)this._listeners[name];
			if (arrayList != null)
			{
				foreach (object obj in arrayList)
				{
					Node node = (Node)obj;
					node.GlobalValueChanged();
				}
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0002EA84 File Offset: 0x0002CC84
		public void Save(Hashtable data)
		{
			foreach (object obj in this._values)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				data[dictionaryEntry.Key] = dictionaryEntry.Value;
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00009ABA File Offset: 0x00007CBA
		public void Load(Hashtable data)
		{
			this._values = new Hashtable(data);
		}

		// Token: 0x040004EA RID: 1258
		private Hashtable _values = new Hashtable();

		// Token: 0x040004EB RID: 1259
		private Hashtable _listeners = new Hashtable();
	}
}
