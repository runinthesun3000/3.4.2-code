using System;
using UnityEngine;

// Token: 0x02000026 RID: 38
[Serializable]
public class AnimParams
{
	// Token: 0x06000170 RID: 368 RVA: 0x00005F1E File Offset: 0x0000411E
	public AnimParams(EZTransition trans)
	{
		this.m_transition = trans;
	}

	// Token: 0x06000171 RID: 369 RVA: 0x00017E7C File Offset: 0x0001607C
	public void Copy(AnimParams src)
	{
		this.mode = src.mode;
		this.delay = src.delay;
		this.duration = src.duration;
		this.easing = src.easing;
		this.color = src.color;
		this.vec = src.vec;
		this.axis = src.axis;
		this.floatVal = src.floatVal;
		this.color2 = src.color2;
		this.vec2 = src.vec2;
		this.floatVal2 = src.floatVal2;
		this.strVal = src.strVal;
		this.pingPong = src.pingPong;
		this.repeatDelay = src.repeatDelay;
		this.restartOnRepeat = src.restartOnRepeat;
	}

	// Token: 0x1700001C RID: 28
	// (get) Token: 0x06000172 RID: 370 RVA: 0x00005F55 File Offset: 0x00004155
	// (set) Token: 0x06000173 RID: 371 RVA: 0x00005F5D File Offset: 0x0000415D
	public EZTransition transition
	{
		get
		{
			return this.m_transition;
		}
		set
		{
			this.m_transition = value;
		}
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00017F40 File Offset: 0x00016140
	public virtual void DrawGUI(EZAnimation.ANIM_TYPE type, GameObject go, IGUIHelper gui, bool inspector)
	{
		float num = 0f;
		float num2 = 0f;
		bool changed = GUI.changed;
		GUI.changed = false;
		this.delay = gui.FloatField("Delay:", this.delay);
		if (!inspector)
		{
			GUILayout.Space(num);
		}
		this.duration = gui.FloatField("Duration:", this.duration);
		if (this.duration < 0f)
		{
			this.repeatDelay = GUILayout.Toggle(this.repeatDelay, new GUIContent("Rep. Delay", "Repeats the delay on each loop iteration"), new GUILayoutOption[0]);
			if (type != EZAnimation.ANIM_TYPE.AnimClip || type != EZAnimation.ANIM_TYPE.Crash || type != EZAnimation.ANIM_TYPE.CrashRotation || type != EZAnimation.ANIM_TYPE.PunchPosition || type != EZAnimation.ANIM_TYPE.PunchRotation || type != EZAnimation.ANIM_TYPE.PunchScale || type != EZAnimation.ANIM_TYPE.Shake || type != EZAnimation.ANIM_TYPE.ShakeRotation || type != EZAnimation.ANIM_TYPE.SmoothCrash)
			{
				this.pingPong = GUILayout.Toggle(this.pingPong, new GUIContent("PingPong", "Ping-Pong: Causes the animated value to go back and forth as it loops."), new GUILayoutOption[0]);
			}
		}
		if (!inspector)
		{
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(new GUILayoutOption[0]);
			GUILayout.Space(num2);
		}
		if (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate)
		{
			this.easing = (EZAnimation.EASING_TYPE)gui.EnumField("Easing:", this.easing);
		}
		if (!inspector)
		{
			GUILayout.Space(num);
		}
		if (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate)
		{
			this.mode = (EZAnimation.ANIM_MODE)gui.EnumField("Mode:", this.mode);
		}
		if (this.duration < 0f && (type == EZAnimation.ANIM_TYPE.FadeMaterial || type == EZAnimation.ANIM_TYPE.FadeSprite || type == EZAnimation.ANIM_TYPE.FadeAudio || type == EZAnimation.ANIM_TYPE.TuneAudio || type == EZAnimation.ANIM_TYPE.FadeText || type == EZAnimation.ANIM_TYPE.Rotate || type == EZAnimation.ANIM_TYPE.Scale || type == EZAnimation.ANIM_TYPE.Translate))
		{
			this.restartOnRepeat = GUILayout.Toggle(this.restartOnRepeat, new GUIContent("Restart on Loop", "Resets the starting value on each loop iteration. Set this to false if you want something like continuous movement in the same direction without going back to the starting point."), new GUILayoutOption[0]);
		}
		if (!inspector)
		{
			GUILayout.EndHorizontal();
		}
		switch (type)
		{
		case EZAnimation.ANIM_TYPE.AnimClip:
			this.strVal = gui.TextField("Anim Clip:", this.strVal);
			if (!inspector)
			{
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				this.floatVal = Mathf.Clamp01(gui.FloatField("Blend Weight:", this.floatVal));
				GUILayout.Space(15f);
				this.floatVal = GUILayout.HorizontalSlider(this.floatVal, 0f, 1f, new GUILayoutOption[] { GUILayout.Width(200f) });
				GUILayout.EndHorizontal();
			}
			else
			{
				this.floatVal = Mathf.Clamp01(gui.FloatField("Blend Weight:", this.floatVal));
			}
			break;
		case EZAnimation.ANIM_TYPE.FadeSprite:
		case EZAnimation.ANIM_TYPE.FadeMaterial:
		case EZAnimation.ANIM_TYPE.FadeText:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.color = gui.ColorField("Start Color:", this.color);
				this.color2 = gui.ColorField("End Color:", this.color2);
			}
			else
			{
				this.color = gui.ColorField("Color:", this.color);
			}
			break;
		case EZAnimation.ANIM_TYPE.Translate:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Pos:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Pos:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else if (this.mode == EZAnimation.ANIM_MODE.By)
			{
				this.vec = gui.Vector3Field("Vector:", this.vec);
			}
			else
			{
				this.vec = gui.Vector3Field("Pos:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localPosition;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localPosition = this.vec;
				}
				GUILayout.EndHorizontal();
			}
			break;
		case EZAnimation.ANIM_TYPE.PunchPosition:
		case EZAnimation.ANIM_TYPE.Crash:
		case EZAnimation.ANIM_TYPE.PunchScale:
		case EZAnimation.ANIM_TYPE.PunchRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			break;
		case EZAnimation.ANIM_TYPE.SmoothCrash:
		case EZAnimation.ANIM_TYPE.CrashRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			this.vec2 = gui.Vector3Field("Oscillations:", this.vec2);
			break;
		case EZAnimation.ANIM_TYPE.Shake:
		case EZAnimation.ANIM_TYPE.ShakeRotation:
			this.vec = gui.Vector3Field("Magnitude:", this.vec);
			this.floatVal = gui.FloatField("Oscillations:", this.floatVal);
			break;
		case EZAnimation.ANIM_TYPE.Scale:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Scale:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localScale;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localScale = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Scale:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localScale;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localScale = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else
			{
				this.vec = gui.Vector3Field("Scale:", this.vec);
				if (this.mode == EZAnimation.ANIM_MODE.To)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
					{
						this.vec = go.transform.localScale;
						GUI.changed = true;
					}
					if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
					{
						go.transform.localScale = this.vec;
					}
					GUILayout.EndHorizontal();
				}
			}
			break;
		case EZAnimation.ANIM_TYPE.Rotate:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.vec = gui.Vector3Field("Start Angles:", this.vec);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec = go.transform.localEulerAngles;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localEulerAngles = this.vec;
				}
				GUILayout.EndHorizontal();
				this.vec2 = gui.Vector3Field("End Angles:", this.vec2);
				GUILayout.BeginHorizontal(new GUILayoutOption[0]);
				if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
				{
					this.vec2 = go.transform.localEulerAngles;
					GUI.changed = true;
				}
				if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
				{
					go.transform.localEulerAngles = this.vec2;
				}
				GUILayout.EndHorizontal();
			}
			else
			{
				this.vec = gui.Vector3Field("Angles:", this.vec);
				if (this.mode == EZAnimation.ANIM_MODE.To)
				{
					GUILayout.BeginHorizontal(new GUILayoutOption[0]);
					if (GUILayout.Button(new GUIContent("Use Current", "Uses the object's current value for this field"), new GUILayoutOption[0]))
					{
						this.vec = go.transform.localEulerAngles;
						GUI.changed = true;
					}
					if (GUILayout.Button(new GUIContent("Set as Current", "Applies the displayed values to the current object."), new GUILayoutOption[0]))
					{
						go.transform.localEulerAngles = this.vec;
					}
					GUILayout.EndHorizontal();
				}
			}
			break;
		case EZAnimation.ANIM_TYPE.FadeAudio:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.floatVal = gui.FloatField("Start Volume:", this.floatVal);
				this.floatVal2 = gui.FloatField("End Volume:", this.floatVal2);
			}
			else
			{
				this.floatVal = gui.FloatField("Volume:", this.floatVal);
			}
			break;
		case EZAnimation.ANIM_TYPE.TuneAudio:
			if (this.mode == EZAnimation.ANIM_MODE.FromTo)
			{
				this.floatVal = gui.FloatField("Start pitch:", this.floatVal);
				this.floatVal2 = gui.FloatField("End pitch:", this.floatVal2);
			}
			else
			{
				this.floatVal = gui.FloatField("Pitch:", this.floatVal);
			}
			break;
		}
		if (GUI.changed)
		{
			this.m_transition.initialized = true;
		}
		GUI.changed = changed || GUI.changed;
	}

	// Token: 0x040000F3 RID: 243
	public EZAnimation.ANIM_MODE mode = EZAnimation.ANIM_MODE.To;

	// Token: 0x040000F4 RID: 244
	public float delay;

	// Token: 0x040000F5 RID: 245
	public float duration;

	// Token: 0x040000F6 RID: 246
	public bool pingPong;

	// Token: 0x040000F7 RID: 247
	public bool restartOnRepeat;

	// Token: 0x040000F8 RID: 248
	public bool repeatDelay;

	// Token: 0x040000F9 RID: 249
	public EZAnimation.EASING_TYPE easing;

	// Token: 0x040000FA RID: 250
	[NonSerialized]
	protected EZTransition m_transition;

	// Token: 0x040000FB RID: 251
	public Color color = Color.white;

	// Token: 0x040000FC RID: 252
	public Color color2 = Color.white;

	// Token: 0x040000FD RID: 253
	public Vector3 vec;

	// Token: 0x040000FE RID: 254
	public Vector3 vec2;

	// Token: 0x040000FF RID: 255
	public Vector3 axis;

	// Token: 0x04000100 RID: 256
	public float floatVal;

	// Token: 0x04000101 RID: 257
	public float floatVal2;

	// Token: 0x04000102 RID: 258
	public string strVal = string.Empty;
}
