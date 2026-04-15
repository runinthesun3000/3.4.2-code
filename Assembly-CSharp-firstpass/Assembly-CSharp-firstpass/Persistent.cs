using System;
using UnityEngine;

// Token: 0x02000044 RID: 68
public class Persistent : MonoBehaviour
{
	// Token: 0x06000255 RID: 597 RVA: 0x000068A1 File Offset: 0x00004AA1
	public void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
	}
}
