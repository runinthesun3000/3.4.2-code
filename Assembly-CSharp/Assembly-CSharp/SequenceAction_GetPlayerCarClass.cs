using System;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000AC RID: 172
[MenuItem(Path = "Actions/Get Player Car Class")]
public class SequenceAction_GetPlayerCarClass : EB.Sequence.Runtime.Action
{
	// Token: 0x06000487 RID: 1159 RVA: 0x00028F7C File Offset: 0x0002717C
	[Entry]
	public void In()
	{
		CarManager.CarRecord car = CarManager.Instance.GetCar(Profile.Instance.ActiveCarId, Profile.Instance.ActiveRecipeHash);
		if (car != null)
		{
			this._class.Value = (float)car.recipe.CarClass;
			this.Out.Invoke();
		}
		else
		{
			Debug.LogWarning("Car record not found! This can happen if we were disconnected - do nothing until we log back in again");
		}
	}

	// Token: 0x040004AA RID: 1194
	[Variable(ExpectedType = typeof(float), Direction = Direction.Out)]
	public Variable _class = new Variable();

	// Token: 0x040004AB RID: 1195
	[Trigger]
	public Trigger Out = new Trigger();
}
