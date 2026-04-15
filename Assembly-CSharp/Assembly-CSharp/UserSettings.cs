using System;
using System.Collections;
using EB;

// Token: 0x02000210 RID: 528
public class UserSettings
{
	// Token: 0x06000D29 RID: 3369 RVA: 0x0000AAE5 File Offset: 0x00008CE5
	public UserSettings()
	{
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x0000AAF4 File Offset: 0x00008CF4
	public UserSettings(string data)
		: this(JSON.Parse(data) as Hashtable)
	{
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x0000AB07 File Offset: 0x00008D07
	public UserSettings(Hashtable obj)
	{
		this._difficulty = (UserSettings.DIFFICULTY)Dot.Integer("usd", obj, 0);
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0000AB31 File Offset: 0x00008D31
	// (set) Token: 0x06000D2C RID: 3372 RVA: 0x0000AB28 File Offset: 0x00008D28
	public UserSettings.DIFFICULTY Difficulty
	{
		get
		{
			return this._difficulty;
		}
		set
		{
			this._difficulty = value;
		}
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x00056FC4 File Offset: 0x000551C4
	public Hashtable ToHashtable()
	{
		Hashtable hashtable = new Hashtable();
		hashtable["usd"] = (int)this._difficulty;
		return hashtable;
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x0000AB39 File Offset: 0x00008D39
	public string ToJson()
	{
		return JSON.Stringify(this.ToHashtable());
	}

	// Token: 0x04000CCD RID: 3277
	private const string DIFFICULTY_TAG = "usd";

	// Token: 0x04000CCE RID: 3278
	private UserSettings.DIFFICULTY _difficulty = UserSettings.DIFFICULTY.MEDIUM;

	// Token: 0x02000211 RID: 529
	public enum DIFFICULTY
	{
		// Token: 0x04000CD0 RID: 3280
		NOVICE,
		// Token: 0x04000CD1 RID: 3281
		EASY,
		// Token: 0x04000CD2 RID: 3282
		MEDIUM,
		// Token: 0x04000CD3 RID: 3283
		HARD,
		// Token: 0x04000CD4 RID: 3284
		EXPERT
	}
}
