using System;
using UnityEngine;

// Token: 0x020002D0 RID: 720
public class OtherLevelsPlugin : MonoBehaviour
{
	// Token: 0x170002AA RID: 682
	// (get) Token: 0x060012A1 RID: 4769 RVA: 0x0001129D File Offset: 0x0000F49D
	// (set) Token: 0x060012A2 RID: 4770 RVA: 0x000112A4 File Offset: 0x0000F4A4
	public static OtherLevelsPlugin Instance { get; private set; }

	// Token: 0x170002AB RID: 683
	// (set) Token: 0x060012A3 RID: 4771 RVA: 0x0005A0D8 File Offset: 0x000582D8
	public string naid
	{
		set
		{
			string naid = this._naid;
			if (!string.IsNullOrEmpty(value))
			{
				this._naid = value;
				Debug.Log("setting naid to " + this._naid);
				if (!string.IsNullOrEmpty(this._naid) && !this._naid.Equals(naid))
				{
					this.UnregisterDevice();
				}
			}
		}
	}

	// Token: 0x170002AC RID: 684
	// (set) Token: 0x060012A4 RID: 4772 RVA: 0x000112AC File Offset: 0x0000F4AC
	public string deviceToken
	{
		set
		{
			this._deviceToken = value;
			Debug.Log("_deviceToken set to " + this._deviceToken);
		}
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x000112CA File Offset: 0x0000F4CA
	private void Awake()
	{
		OtherLevelsPlugin.Instance = this;
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x000112D2 File Offset: 0x0000F4D2
	public void InitSettings(string channel, string auth)
	{
		Debug.Log("OtherLevel InitSettings: channel = " + channel + " auth = " + auth);
		this._channel = channel;
		this._auth = auth;
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x0005A13C File Offset: 0x0005833C
	private void Update()
	{
		if (!this._initialized && OtherLevelsPlugin.enabledInTuning && !string.IsNullOrEmpty(this._channel) && !string.IsNullOrEmpty(this._auth) && !string.IsNullOrEmpty(this._naid) && !string.IsNullOrEmpty(this._deviceToken))
		{
			this._puid = this._naid + "-" + this._gameId;
			Debug.Log(string.Concat(new string[] { "Registering device with OtherLevels with deviceToken ", this._deviceToken, ", puid ", this._puid, ", channel ", this._channel, ", auth ", this._auth }));
			OtherLevelsSDK.RegisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			Debug.Log("Linking device with OtherLevels");
			OtherLevelsSDK.LinkDeviceWithTrackingId(this._puid);
			Debug.Log("OtherLevels done");
			this._initialized = true;
		}
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x0005A254 File Offset: 0x00058454
	private void UnregisterDevice()
	{
		if (this._initialized && OtherLevelsPlugin.enabledInTuning)
		{
			Debug.Log("Unregistering device with OtherLevels with puid " + this._puid);
			OtherLevelsSDK.UnlinkDeviceWithTrackingId(this._puid);
			OtherLevelsSDK.UnregisterDevice(this._deviceToken, this._puid, this._channel, this._auth);
			this._initialized = false;
			this._puid = string.Empty;
		}
	}

	// Token: 0x04000D6C RID: 3436
	private string _naid;

	// Token: 0x04000D6D RID: 3437
	private string _deviceToken;

	// Token: 0x04000D6E RID: 3438
	private string _gameId = "126";

	// Token: 0x04000D6F RID: 3439
	private string _channel;

	// Token: 0x04000D70 RID: 3440
	private string _auth;

	// Token: 0x04000D71 RID: 3441
	private bool _initialized;

	// Token: 0x04000D72 RID: 3442
	public static bool enabledInTuning;

	// Token: 0x04000D73 RID: 3443
	private string _puid = string.Empty;
}
