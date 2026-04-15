using System;
using System.Collections.Generic;
using System.Reflection;
using EB.Sequence.Runtime;
using EB.Sequence.Serialization;
using UnityEngine;

namespace EB.Sequence
{
	// Token: 0x020000F8 RID: 248
	public class Component : MonoBehaviour
	{
		// Token: 0x0600073E RID: 1854 RVA: 0x0002DF94 File Offset: 0x0002C194
		public EB.Sequence.Serialization.Node FindById(int id)
		{
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				if (node.id == id)
				{
					return node;
				}
			}
			return null;
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x00009955 File Offset: 0x00007B55
		public void Clear()
		{
			this.Nodes.Clear();
			this.Links.Clear();
			this.NextId = 1;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0002E000 File Offset: 0x0002C200
		public EB.Sequence.Serialization.Node AddNode(Type type, bool addToNodes = true)
		{
			EB.Sequence.Serialization.Node node = Utils.CreateSerializationNode(type, this.NextId++);
			if (addToNodes)
			{
				this.Nodes.Add(node);
			}
			return node;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0002E038 File Offset: 0x0002C238
		public EB.Sequence.Serialization.Node AddNode(EB.Sequence.Serialization.Node node)
		{
			node.id = this.NextId++;
			this.Nodes.Add(node);
			return node;
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0002E06C File Offset: 0x0002C26C
		public void RemoveNode(int nodeId)
		{
			EB.Sequence.Serialization.Node node = this.FindById(nodeId);
			if (node != null)
			{
				this.Nodes.Remove(node);
				this.Links.RemoveAll(new Predicate<Link>(new Component.LinkFinder(nodeId).Find));
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00009974 File Offset: 0x00007B74
		public void OnDestroy()
		{
			this.EndSequence();
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0000997C File Offset: 0x00007B7C
		public Link AddLink(EB.Sequence.Serialization.Node outNode, string outName, EB.Sequence.Serialization.Node inNode, string inName)
		{
			if (Utils.ValidateLink(outNode, outName, inNode, inName) == Utils.ValidateLinkResult.Ok)
			{
				return this.AddLink(outNode.id, outName, inNode.id, inName);
			}
			return null;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0002E0B4 File Offset: 0x0002C2B4
		private Link AddLink(int outId, string outName, int inId, string inName)
		{
			if (this.FindLink(outId, outName, inId, inName) != null)
			{
				return null;
			}
			Link link = new Link();
			link.outId = outId;
			link.outName = outName;
			link.inId = inId;
			link.inName = inName;
			this.Links.Add(link);
			return link;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0002E104 File Offset: 0x0002C304
		public Link FindLink(int outId, string outName, int inId, string inName)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == outId && link.inId == inId && link.outName == outName && link.inName == inName)
				{
					return link;
				}
			}
			return null;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x000099A4 File Offset: 0x00007BA4
		public void RmvLink(Link link)
		{
			this.Links.Remove(link);
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x000099B3 File Offset: 0x00007BB3
		private static string GoName(GameObject go)
		{
			return (!(go != null)) ? "null" : go.name;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x000099D1 File Offset: 0x00007BD1
		public static void Activate(GameObject instigator, object target, Type eventType)
		{
			EB.Sequence.Runtime.Event.Activate(instigator, target, eventType);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x000099DB File Offset: 0x00007BDB
		public void AddToUpdate(Operation node)
		{
			if (!this._activeOperations.Contains(node))
			{
				this._activeOperations.Add(node);
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0002E19C File Offset: 0x0002C39C
		public void VariableChanged(Variable variable)
		{
			foreach (Link link in this.Links)
			{
				if (link.outId == variable.Id)
				{
					EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
					if (node != null)
					{
						node.OnInputChanged();
					}
				}
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0002E21C File Offset: 0x0002C41C
		public EB.Sequence.Runtime.Node GetNode(int id)
		{
			EB.Sequence.Runtime.Node node;
			if (this._allNodes.TryGetValue(id, out node))
			{
				return node;
			}
			return null;
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0002E240 File Offset: 0x0002C440
		protected void Update()
		{
			if (this._activeOperations.Count > 0)
			{
				for (int i = 0; i < this._activeOperations.Count; i++)
				{
					Operation operation = this._activeOperations[i];
					if (!operation.Update())
					{
						this._removeList.Add(operation);
					}
				}
				if (this._removeList.Count > 0)
				{
					foreach (Operation operation2 in this._removeList)
					{
						operation2.IsActive = false;
						this._activeOperations.Remove(operation2);
					}
					this._removeList.Clear();
				}
			}
			if (this._kill)
			{
				this.EndSequence();
				this.DestroyMe();
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x000099FA File Offset: 0x00007BFA
		protected virtual void DestroyMe()
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00009A07 File Offset: 0x00007C07
		public void KillSequence()
		{
			if (!this._kill)
			{
				this._kill = true;
				Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceKilled));
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0002E334 File Offset: 0x0002C534
		protected void AllocateNodes()
		{
			if (this._allNodes.Count > 0)
			{
				return;
			}
			foreach (EB.Sequence.Serialization.Node node in this.Nodes)
			{
				this._allNodes[node.id] = Utils.CreateRuntimeNode(node, this);
			}
			Component._numNodes += this._allNodes.Count;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0002E3C8 File Offset: 0x0002C5C8
		public virtual void StartSequence()
		{
			if (this._dontDestroyOnLoad)
			{
				global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
			this.AllocateNodes();
			this.LinkNodes();
			this.ActivateVariables();
			Component.Activate(base.gameObject, base.gameObject, typeof(SequenceEvent_SequenceStarted));
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0002E418 File Offset: 0x0002C618
		protected void ActivateVariables()
		{
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				if (node is Variable)
				{
					this.VariableChanged((Variable)node);
				}
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0002E488 File Offset: 0x0002C688
		protected void LinkNodes()
		{
			foreach (Link link in this.Links)
			{
				EB.Sequence.Runtime.Node node = this.GetNode(link.inId);
				EB.Sequence.Runtime.Node node2 = this.GetNode(link.outId);
				if (node == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: inNode is null ", link.inId, " ", base.name }), new object[0]);
				}
				else if (node2 == null)
				{
					Debug.LogError(string.Concat(new object[] { "Invalid Link: outNode is null ", link.outId, " ", base.name }), new object[0]);
				}
				else
				{
					LinkFieldInfo linkFieldInfo = Utils.ParseField(link.inName);
					LinkFieldInfo linkFieldInfo2 = Utils.ParseField(link.outName);
					if (node2 is Variable && (link.outName == "Value" || link.outName == string.Empty))
					{
						FieldInfo field = node.GetType().GetField(linkFieldInfo.field);
						if (field != null)
						{
							if (field.FieldType.IsArray)
							{
								List<Variable> list = new List<Variable>();
								Variable[] array = (Variable[])field.GetValue(node);
								if (array != null)
								{
									foreach (Variable variable in array)
									{
										list.Add(variable);
									}
								}
								if (linkFieldInfo.index == -1)
								{
									list.Add((Variable)node2);
								}
								else
								{
									while (list.Count <= linkFieldInfo.index)
									{
										list.Add(Variable.Null);
									}
									list[linkFieldInfo.index] = (Variable)node2;
								}
								field.SetValue(node, list.ToArray());
							}
							else
							{
								field.SetValue(node, node2);
							}
						}
						else
						{
							Debug.LogWarning("Failed to find variable link: " + link.inName, new object[0]);
						}
					}
					else
					{
						FieldInfo field2 = node2.GetType().GetField(linkFieldInfo2.field);
						if (field2 != null)
						{
							Trigger trigger2;
							if (field2.FieldType.IsArray)
							{
								List<Trigger> list2 = new List<Trigger>();
								Trigger[] array3 = (Trigger[])field2.GetValue(node2);
								if (array3 != null)
								{
									foreach (Trigger trigger in array3)
									{
										list2.Add(trigger);
									}
								}
								if (linkFieldInfo2.index == -1)
								{
									trigger2 = new Trigger();
									list2.Add(trigger2);
								}
								else
								{
									while (list2.Count <= linkFieldInfo2.index)
									{
										list2.Add(new Trigger());
									}
									trigger2 = list2[linkFieldInfo2.index];
								}
								field2.SetValue(node2, list2.ToArray());
							}
							else
							{
								trigger2 = (Trigger)field2.GetValue(node2);
							}
							MethodInfo method = node.GetType().GetMethod(link.inName);
							if (method != null)
							{
								Delegate @delegate = Delegate.CreateDelegate(typeof(EB.Action), node, method, false);
								if (@delegate != null)
								{
									trigger2.trigger += (EB.Action)@delegate;
								}
								else
								{
									Debug.LogError("Failed to create delegate for function {0} on type {1}", new object[]
									{
										link.inName,
										node.GetType()
									});
								}
							}
							else
							{
								Debug.LogError("Failed to get methodInfo for function {0} on type {1}", new object[]
								{
									link.inName,
									node.GetType()
								});
							}
						}
						else
						{
							Debug.LogWarning("Failed to find link: " + link.outName, new object[0]);
						}
					}
				}
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0002E894 File Offset: 0x0002CA94
		public virtual void EndSequence()
		{
			Component._numNodes -= this._allNodes.Count;
			foreach (EB.Sequence.Runtime.Node node in this._allNodes.Values)
			{
				node.Dispose();
			}
			this._allNodes.Clear();
			this._activeOperations.Clear();
		}

		// Token: 0x040004E0 RID: 1248
		[HideInInspector]
		public int NextId = 1;

		// Token: 0x040004E1 RID: 1249
		public List<EB.Sequence.Serialization.Node> Nodes = new List<EB.Sequence.Serialization.Node>();

		// Token: 0x040004E2 RID: 1250
		public List<Link> Links = new List<Link>();

		// Token: 0x040004E3 RID: 1251
		public bool _dontDestroyOnLoad = true;

		// Token: 0x040004E4 RID: 1252
		protected List<Operation> _activeOperations = new List<Operation>();

		// Token: 0x040004E5 RID: 1253
		protected Dictionary<int, EB.Sequence.Runtime.Node> _allNodes = new Dictionary<int, EB.Sequence.Runtime.Node>();

		// Token: 0x040004E6 RID: 1254
		private List<Operation> _removeList = new List<Operation>();

		// Token: 0x040004E7 RID: 1255
		private bool _kill;

		// Token: 0x040004E8 RID: 1256
		private static int _numNodes;

		// Token: 0x020000F9 RID: 249
		private class LinkFinder
		{
			// Token: 0x06000755 RID: 1877 RVA: 0x00009A36 File Offset: 0x00007C36
			public LinkFinder(int id)
			{
				this._id = id;
			}

			// Token: 0x06000756 RID: 1878 RVA: 0x00009A45 File Offset: 0x00007C45
			public bool Find(Link link)
			{
				return link.inId == this._id || link.outId == this._id;
			}

			// Token: 0x040004E9 RID: 1257
			private int _id;
		}
	}
}
