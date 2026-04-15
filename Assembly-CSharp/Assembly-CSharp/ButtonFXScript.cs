using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020003CC RID: 972
public class ButtonFXScript : MonoBehaviour
{
	// Token: 0x060019D2 RID: 6610 RVA: 0x000AC0E8 File Offset: 0x000AA2E8
	private void Awake()
	{
		if (this.glares == null || this.glares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		List<GameObject> list = new List<GameObject>();
		foreach (GameObject gameObject in this.glares)
		{
			if (null != gameObject)
			{
				list.Add(gameObject);
			}
		}
		this._internalGlares = list.ToArray();
		if (this._internalGlares.Length == 0)
		{
			base.enabled = false;
			return;
		}
		this.EnableShaders(true);
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x000AC178 File Offset: 0x000AA378
	private void EnableShaders(bool bEnable)
	{
		foreach (GameObject gameObject in this._internalGlares)
		{
			gameObject.renderer.enabled = bEnable;
		}
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x000AC1B0 File Offset: 0x000AA3B0
	private void Update()
	{
		if (!this.delayActive)
		{
			this.currentTimer += Time.deltaTime;
			foreach (GameObject gameObject in this._internalGlares)
			{
				gameObject.renderer.material.SetFloat(this.shaderSpeedName, this.currentTimer);
			}
			if (this.currentTimer >= 1f)
			{
				this.currentTimer = 0f;
				this.EnableShaders(false);
				this.delayActive = true;
			}
		}
		else
		{
			this.delayTimer += Time.deltaTime;
			if (this.delayTimer >= this.timeBetweenEffect)
			{
				this.EnableShaders(true);
				this.delayTimer = 0f;
				this.delayActive = false;
			}
		}
	}

	// Token: 0x04001C40 RID: 7232
	public float timeBetweenEffect = 2f;

	// Token: 0x04001C41 RID: 7233
	public float currentTimer;

	// Token: 0x04001C42 RID: 7234
	public float delayTimer;

	// Token: 0x04001C43 RID: 7235
	public GameObject[] glares;

	// Token: 0x04001C44 RID: 7236
	public string shaderSpeedName = "_Speed0";

	// Token: 0x04001C45 RID: 7237
	private bool delayActive;

	// Token: 0x04001C46 RID: 7238
	private GameObject[] _internalGlares;
}
