using System;
using EB;
using EB.Sequence;
using UnityEngine;

// Token: 0x02000176 RID: 374
public class TaxiCarController : MonoBehaviour
{
	// Token: 0x060007F8 RID: 2040 RVA: 0x0003707C File Offset: 0x0003527C
	private void Start()
	{
		this._taxiCarColliderOffset = base.gameObject.GetComponentInChildren<BoxCollider>().size.y * 0.5f;
	}

	// Token: 0x060007F9 RID: 2041 RVA: 0x00008048 File Offset: 0x00006248
	private void Update()
	{
		if (!this._moveCar)
		{
			return;
		}
		this.UpdateTaxiCarSpeed(global::UnityEngine.Time.deltaTime);
		this.UpdateCarPosition(global::UnityEngine.Time.deltaTime);
	}

	// Token: 0x060007FA RID: 2042 RVA: 0x000370B0 File Offset: 0x000352B0
	private void UpdateTaxiCarSpeed(float deltaTime)
	{
		if (!this._updateSpeed)
		{
			return;
		}
		float num = Vector3.Distance(this._playerCarGameObj.transform.position, this._taxiCarCollisionPoint.transform.position);
		float num2 = num / this._playerCarEngine.Speed;
		float num3 = 0f;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			num3 = this._taxiCarColliderOffset;
		}
		float num4 = Vector3.Distance(base.transform.position, this._taxiCarCollisionPoint.transform.position) - num3;
		if (num4 > this.TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE)
		{
			this._taxiCarSpeed = num4 / num2;
		}
	}

	// Token: 0x060007FB RID: 2043 RVA: 0x00037150 File Offset: 0x00035350
	private void UpdateCarPosition(float deltaTime)
	{
		float num = this._taxiCarSpeed;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_TAXI && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.LEFT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SPEED_UP_MULTIPLIER;
			this._updateSpeed = false;
		}
		else if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR && this._playerController.CurrentSwerveType == PlayerController.SWERVE_TYPE.RIGHT)
		{
			num = this._taxiCarSpeed * this.TAXI_CAR_SLOW_DOWN_MULTIPLIER;
			this._updateSpeed = false;
		}
		base.gameObject.transform.Translate(deltaTime * num * base.transform.forward, Space.World);
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x000371F0 File Offset: 0x000353F0
	private void OnPlayerCarHit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		global::UnityEngine.Debug.Log("Firing Game Event: " + this._collisionType.ToString());
		Util.GetObjectExactMatch(GameObject.Find("LOCATOR_PLAYER"), "AnimNode").animation.Play("tbone_player_car");
		global::EB.Sequence.Component.Activate(base.gameObject, this._collisionType.ToString(), typeof(SequenceEvent_GameEvent));
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x0003727C File Offset: 0x0003547C
	private void OnTrafficEnter(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._playerCarGameObj = carObj;
		this._playerController = carObj.transform.root.GetComponentInChildren<PlayerController>();
		this._playerCarEngine = carObj.transform.root.GetComponentInChildren<CarEngine>();
		this._collisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		if (this._collisionType == TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR)
		{
			base.transform.Translate(new Vector3(4.5f, 0f, 0f));
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(2f, 0f, -4.5f));
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_PLAYER_CAR;
		}
		else
		{
			this._playerController.CollisionType = TaxiCarController.COLLISION_TYPE.T_BONE_TAXI;
			this._taxiCarCollisionPoint.transform.Translate(new Vector3(7f, 0f, 0f));
		}
		this._moveCar = true;
		this._updateSpeed = true;
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x0000806C File Offset: 0x0000626C
	private void OnTrafficExit(GameObject carObj)
	{
		if (carObj.tag == "AI")
		{
			return;
		}
		this._updateSpeed = false;
		this._taxiCarSpeed = 20f;
	}

	// Token: 0x04000801 RID: 2049
	private float TAXI_CAR_SLOW_DOWN_MULTIPLIER = 0.75f;

	// Token: 0x04000802 RID: 2050
	private float TAXI_CAR_SPEED_UP_MULTIPLIER = 1f;

	// Token: 0x04000803 RID: 2051
	private float TAXI_SPEED_CALCULATION_CUT_OFF_DISTANCE;

	// Token: 0x04000804 RID: 2052
	public GameObject _taxiCarCollisionPoint;

	// Token: 0x04000805 RID: 2053
	private CarEngine _playerCarEngine;

	// Token: 0x04000806 RID: 2054
	private PlayerController _playerController;

	// Token: 0x04000807 RID: 2055
	private GameObject _playerCarGameObj;

	// Token: 0x04000808 RID: 2056
	private bool _moveCar;

	// Token: 0x04000809 RID: 2057
	private bool _updateSpeed;

	// Token: 0x0400080A RID: 2058
	private float _taxiCarSpeed;

	// Token: 0x0400080B RID: 2059
	private float _taxiCarColliderOffset;

	// Token: 0x0400080C RID: 2060
	private int _playerCarInitialGear;

	// Token: 0x0400080D RID: 2061
	private TaxiCarController.COLLISION_TYPE _collisionType;

	// Token: 0x02000177 RID: 375
	public enum COLLISION_TYPE
	{
		// Token: 0x0400080F RID: 2063
		T_BONE_TAXI,
		// Token: 0x04000810 RID: 2064
		T_BONE_PLAYER_CAR
	}
}
