using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200009F RID: 159
[MenuItem(Path = "Actions/Enable Button")]
public class SequenceAction_EnableButton : global::EB.Sequence.Runtime.Action
{
	// Token: 0x06000463 RID: 1123 RVA: 0x00028A20 File Offset: 0x00026C20
	[Entry]
	public void Enable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(true);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = true;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = true;
			}
		}
		this.OnEnable.Invoke();
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x00028ABC File Offset: 0x00026CBC
	[Entry]
	public void Disable()
	{
		GameObject gameObject = GameObject.Find(this._buttonName);
		if (gameObject == null)
		{
			return;
		}
		if (gameObject.GetComponent<ButtonScript>())
		{
			gameObject.GetComponent<ButtonScript>().SetEnabled(false);
		}
		else if (gameObject.GetComponent<UIButton>())
		{
			gameObject.GetComponent<UIButton>().isEnabled = false;
		}
		else
		{
			foreach (BoxCollider boxCollider in Util.FindAllComponents<BoxCollider>(gameObject))
			{
				boxCollider.enabled = false;
			}
		}
		this.OnDisable.Invoke();
	}

	// Token: 0x04000483 RID: 1155
	[Property]
	public string _buttonName = string.Empty;

	// Token: 0x04000484 RID: 1156
	[Trigger]
	public Trigger OnEnable = new Trigger();

	// Token: 0x04000485 RID: 1157
	[Trigger]
	public Trigger OnDisable = new Trigger();
}
