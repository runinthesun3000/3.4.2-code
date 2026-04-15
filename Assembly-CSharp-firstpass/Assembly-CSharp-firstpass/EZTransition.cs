using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200000C RID: 12
[Serializable]
public class EZTransition
{
	// Token: 0x06000050 RID: 80 RVA: 0x000135C0 File Offset: 0x000117C0
	public EZTransition(string n)
	{
		this.name = n;
		this.runningAnims = null;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0000546F File Offset: 0x0000366F
	public void AddTransitionEndDelegate(EZTransition.OnTransitionEndDelegate del)
	{
		this.onEndDelegates = (EZTransition.OnTransitionEndDelegate)Delegate.Combine(this.onEndDelegates, del);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00005488 File Offset: 0x00003688
	public void RemoveTransitionEndDelegate(EZTransition.OnTransitionEndDelegate del)
	{
		this.onEndDelegates = (EZTransition.OnTransitionEndDelegate)Delegate.Remove(this.onEndDelegates, del);
	}

	// Token: 0x06000053 RID: 83 RVA: 0x0001361C File Offset: 0x0001181C
	public void Copy(EZTransition src)
	{
		this.initialized = false;
		if (src.animationTypes == null)
		{
			return;
		}
		this.animationTypes = new EZAnimation.ANIM_TYPE[src.animationTypes.Length];
		src.animationTypes.CopyTo(this.animationTypes, 0);
		this.animParams = new AnimParams[src.animParams.Length];
		for (int i = 0; i < this.animParams.Length; i++)
		{
			this.animParams[i] = new AnimParams(this);
			this.animParams[i].Copy(src.animParams[i]);
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000054 RID: 84 RVA: 0x000054A1 File Offset: 0x000036A1
	public EZLinkedList<EZLinkedListNode<GameObject>> SubSubjects
	{
		get
		{
			return this.subSubjects;
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000055 RID: 85 RVA: 0x000054A9 File Offset: 0x000036A9
	// (set) Token: 0x06000056 RID: 86 RVA: 0x000054B1 File Offset: 0x000036B1
	public GameObject MainSubject
	{
		get
		{
			return this.mainSubject;
		}
		set
		{
			this.mainSubject = value;
		}
	}

	// Token: 0x06000057 RID: 87 RVA: 0x000054BA File Offset: 0x000036BA
	public void AddSubSubject(GameObject go)
	{
		if (this.subSubjects == null)
		{
			this.subSubjects = new EZLinkedList<EZLinkedListNode<GameObject>>();
		}
		this.subSubjects.Add(new EZLinkedListNode<GameObject>(go));
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000136B0 File Offset: 0x000118B0
	public void RemoveSubSubject(GameObject go)
	{
		if (this.subSubjects == null)
		{
			return;
		}
		EZLinkedListNode<GameObject> ezlinkedListNode = this.subSubjects.Current;
		if (this.subSubjects.Rewind())
		{
			while (!(this.subSubjects.Current.val == go))
			{
				if (!this.subSubjects.MoveNext())
				{
					goto IL_006E;
				}
			}
			this.subSubjects.Remove(this.subSubjects.Current);
		}
		IL_006E:
		this.subSubjects.Current = ezlinkedListNode;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x00013738 File Offset: 0x00011938
	public void OnAnimEnd(EZAnimation anim)
	{
		EZLinkedListNode<EZAnimation> ezlinkedListNode = (EZLinkedListNode<EZAnimation>)anim.Data;
		if (ezlinkedListNode == null)
		{
			return;
		}
		if (this.runningAnims == null)
		{
			return;
		}
		ezlinkedListNode.val = null;
		this.runningAnims.Remove(ezlinkedListNode);
		this.idleAnims.Add(ezlinkedListNode);
		if (this.onEndDelegates == null || this.forcedStop)
		{
			return;
		}
		EZLinkedListNode<EZAnimation> ezlinkedListNode2 = this.runningAnims.Current;
		if (this.runningAnims.Rewind())
		{
			while (this.runningAnims.Current.val.Duration <= 0f)
			{
				if (!this.runningAnims.MoveNext())
				{
					goto IL_00A1;
				}
			}
			return;
		}
		IL_00A1:
		this.runningAnims.Current = ezlinkedListNode2;
		this.CallEndDelegates();
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000137F8 File Offset: 0x000119F8
	public EZLinkedListNode<EZAnimation> AddRunningAnim()
	{
		if (this.runningAnims == null)
		{
			this.runningAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();
			if (this.idleAnims == null)
			{
				this.idleAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();
			}
		}
		EZLinkedListNode<EZAnimation> ezlinkedListNode;
		if (this.idleAnims.Count > 0)
		{
			ezlinkedListNode = this.idleAnims.Head;
			this.idleAnims.Remove(ezlinkedListNode);
		}
		else
		{
			ezlinkedListNode = new EZLinkedListNode<EZAnimation>(null);
		}
		this.runningAnims.Add(ezlinkedListNode);
		return ezlinkedListNode;
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00013874 File Offset: 0x00011A74
	public void Start()
	{
		if (this.mainSubject == null)
		{
			if (this.subSubjects == null)
			{
				return;
			}
			if (this.subSubjects.Count < 1)
			{
				return;
			}
		}
		this.StopSafe();
		EZAnimator.instance.AddTransition(this);
		if (this.runningAnims != null)
		{
			if (this.runningAnims.Count >= 1)
			{
				return;
			}
		}
		this.CallEndDelegates();
	}

	// Token: 0x0600005C RID: 92 RVA: 0x000138F0 File Offset: 0x00011AF0
	public void End()
	{
		if (this.runningAnims == null)
		{
			return;
		}
		if (this.runningAnims.Rewind())
		{
			this.forcedStop = true;
			do
			{
				EZLinkedListNode<EZAnimation> ezlinkedListNode = this.runningAnims.Current;
				EZAnimation val = ezlinkedListNode.val;
				if (val != null)
				{
					val.CompletedDelegate = null;
					EZAnimator.instance.StopAnimation(val, true);
				}
				this.runningAnims.Remove(ezlinkedListNode);
				this.idleAnims.Add(ezlinkedListNode);
				ezlinkedListNode.val = null;
			}
			while (this.runningAnims.MoveNext());
			this.forcedStop = false;
			this.CallEndDelegates();
		}
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00013988 File Offset: 0x00011B88
	public void StopSafe()
	{
		if (this.runningAnims == null)
		{
			return;
		}
		EZLinkedListNode<EZAnimation> ezlinkedListNode = this.runningAnims.Current;
		if (this.runningAnims.Rewind())
		{
			this.forcedStop = true;
			do
			{
				EZLinkedListNode<EZAnimation> ezlinkedListNode2 = this.runningAnims.Current;
				EZAnimation val = ezlinkedListNode2.val;
				if (val != null)
				{
					val.CompletedDelegate = null;
					if (val.Mode == EZAnimation.ANIM_MODE.By)
					{
						EZAnimator.instance.StopAnimation(val, true);
					}
					else
					{
						EZAnimator.instance.StopAnimation(val, false);
					}
				}
				this.runningAnims.Remove(ezlinkedListNode2);
				this.idleAnims.Add(ezlinkedListNode2);
				ezlinkedListNode2.val = null;
			}
			while (this.runningAnims.MoveNext());
			this.forcedStop = false;
			this.CallEndDelegates();
		}
		this.runningAnims.Current = ezlinkedListNode;
	}

	// Token: 0x0600005E RID: 94 RVA: 0x00013A54 File Offset: 0x00011C54
	public void Pause()
	{
		EZLinkedListIterator<EZLinkedListNode<EZAnimation>> ezlinkedListIterator = this.runningAnims.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.val.paused = true;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x0600005F RID: 95 RVA: 0x00013A98 File Offset: 0x00011C98
	public void Unpause()
	{
		EZLinkedListIterator<EZLinkedListNode<EZAnimation>> ezlinkedListIterator = this.runningAnims.Begin();
		while (!ezlinkedListIterator.Done)
		{
			ezlinkedListIterator.Current.val.paused = false;
			ezlinkedListIterator.Next();
		}
	}

	// Token: 0x06000060 RID: 96 RVA: 0x000054E3 File Offset: 0x000036E3
	protected void CallEndDelegates()
	{
		if (this.forcedStop)
		{
			return;
		}
		if (this.onEndDelegates != null)
		{
			this.onEndDelegates(this);
		}
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00013ADC File Offset: 0x00011CDC
	public int Add()
	{
		this.initialized = true;
		List<EZAnimation.ANIM_TYPE> list = new List<EZAnimation.ANIM_TYPE>();
		if (this.animationTypes.Length > 0)
		{
			foreach (EZAnimation.ANIM_TYPE anim_TYPE in this.animationTypes)
			{
				list.Add(anim_TYPE);
			}
		}
		list.Add(EZAnimation.ANIM_TYPE.Translate);
		this.animationTypes = list.ToArray();
		List<AnimParams> list2 = new List<AnimParams>();
		if (this.animParams.Length > 0)
		{
			foreach (AnimParams animParams in this.animParams)
			{
				list2.Add(animParams);
			}
		}
		list2.Add(new AnimParams(this));
		this.animParams = list2.ToArray();
		return this.animationTypes.Length - 1;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x00013BA8 File Offset: 0x00011DA8
	public AnimParams AddElement(EZAnimation.ANIM_TYPE type)
	{
		int num = this.Add();
		this.animationTypes[num] = type;
		return this.animParams[num];
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00013BD0 File Offset: 0x00011DD0
	public void Remove(int index)
	{
		this.initialized = true;
		List<EZAnimation.ANIM_TYPE> list = new List<EZAnimation.ANIM_TYPE>();
		if (this.animationTypes.Length > 0)
		{
			foreach (EZAnimation.ANIM_TYPE anim_TYPE in this.animationTypes)
			{
				list.Add(anim_TYPE);
			}
		}
		list.RemoveAt(index);
		this.animationTypes = list.ToArray();
		List<AnimParams> list2 = new List<AnimParams>();
		if (this.animParams.Length > 0)
		{
			foreach (AnimParams animParams in this.animParams)
			{
				list2.Add(animParams);
			}
		}
		list2.RemoveAt(index);
		this.animParams = list2.ToArray();
	}

	// Token: 0x06000064 RID: 100 RVA: 0x00005508 File Offset: 0x00003708
	public void SetElementType(int index, EZAnimation.ANIM_TYPE type)
	{
		if (index >= this.animationTypes.Length)
		{
			return;
		}
		if (this.animationTypes[index] != type)
		{
			this.initialized = true;
		}
		this.animationTypes[index] = type;
	}

	// Token: 0x04000024 RID: 36
	public string name;

	// Token: 0x04000025 RID: 37
	public EZAnimation.ANIM_TYPE[] animationTypes = new EZAnimation.ANIM_TYPE[0];

	// Token: 0x04000026 RID: 38
	public AnimParams[] animParams = new AnimParams[0];

	// Token: 0x04000027 RID: 39
	[NonSerialized]
	protected EZLinkedList<EZLinkedListNode<EZAnimation>> runningAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();

	// Token: 0x04000028 RID: 40
	protected EZLinkedList<EZLinkedListNode<EZAnimation>> idleAnims = new EZLinkedList<EZLinkedListNode<EZAnimation>>();

	// Token: 0x04000029 RID: 41
	[NonSerialized]
	protected GameObject mainSubject;

	// Token: 0x0400002A RID: 42
	[NonSerialized]
	protected EZLinkedList<EZLinkedListNode<GameObject>> subSubjects = new EZLinkedList<EZLinkedListNode<GameObject>>();

	// Token: 0x0400002B RID: 43
	[NonSerialized]
	protected EZTransition.OnTransitionEndDelegate onEndDelegates;

	// Token: 0x0400002C RID: 44
	public bool initialized;

	// Token: 0x0400002D RID: 45
	protected bool forcedStop;

	// Token: 0x0200000D RID: 13
	// (Invoke) Token: 0x06000066 RID: 102
	public delegate void OnTransitionEndDelegate(EZTransition transition);
}
