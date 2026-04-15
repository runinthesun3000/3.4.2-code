using System;
using System.Reflection;
using EB;
using UnityEngine;

// Token: 0x0200002E RID: 46
public class AudioEventAttach : MonoBehaviour
{
	// Token: 0x06000156 RID: 342 RVA: 0x00018290 File Offset: 0x00016490
	private void Start()
	{
		this._audioEmitter = base.GetComponent<AudioEmitter>();
		if (this._sourceInstance != null && !string.IsNullOrEmpty(this._delegateName))
		{
			FieldInfo field = this._sourceInstance.GetType().GetField(this._delegateName);
			if (field == null)
			{
				global::EB.Debug.LogWarning("COULD NOT FIND THE SPECIFIED DELEGATE " + this._delegateName, new object[0]);
			}
			else
			{
				MethodInfo method = base.GetType().GetMethod("OnEvent", BindingFlags.Instance | BindingFlags.NonPublic);
				Delegate @delegate = Delegate.CreateDelegate(field.FieldType, this, method);
				field.SetValue(this._sourceInstance, @delegate);
			}
		}
		else
		{
			global::EB.Debug.LogWarning(string.Concat(new object[] { "The source instance or delegate name could not be used to attach an AudioEvent : ", this._sourceInstance, ", ", this._delegateName }), new object[0]);
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x00003120 File Offset: 0x00001320
	private void OnEvent()
	{
		this._audioEmitter.Play(this._toPlay);
	}

	// Token: 0x04000135 RID: 309
	public MonoBehaviour _sourceInstance;

	// Token: 0x04000136 RID: 310
	public string _delegateName;

	// Token: 0x04000137 RID: 311
	public AudioEvent _toPlay;

	// Token: 0x04000138 RID: 312
	private AudioEmitter _audioEmitter;
}
