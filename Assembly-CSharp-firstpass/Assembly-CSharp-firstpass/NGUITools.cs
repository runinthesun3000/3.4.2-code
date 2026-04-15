using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000280 RID: 640
public static class NGUITools
{
	// Token: 0x17000222 RID: 546
	// (get) Token: 0x0600103F RID: 4159 RVA: 0x0000F6EB File Offset: 0x0000D8EB
	// (set) Token: 0x06001040 RID: 4160 RVA: 0x0000F716 File Offset: 0x0000D916
	public static float soundVolume
	{
		get
		{
			if (!NGUITools.mLoaded)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = PlayerPrefs.GetFloat("Sound", 1f);
			}
			return NGUITools.mGlobalVolume;
		}
		set
		{
			if (NGUITools.mGlobalVolume != value)
			{
				NGUITools.mLoaded = true;
				NGUITools.mGlobalVolume = value;
				PlayerPrefs.SetFloat("Sound", value);
			}
		}
	}

	// Token: 0x17000223 RID: 547
	// (get) Token: 0x06001041 RID: 4161 RVA: 0x0000F73A File Offset: 0x0000D93A
	public static bool fileAccess
	{
		get
		{
			return Application.platform != RuntimePlatform.WindowsWebPlayer && Application.platform != RuntimePlatform.OSXWebPlayer;
		}
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x0000F755 File Offset: 0x0000D955
	public static AudioSource PlaySound(AudioClip clip)
	{
		return NGUITools.PlaySound(clip, 1f, 1f);
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x0000F767 File Offset: 0x0000D967
	public static AudioSource PlaySound(AudioClip clip, float volume)
	{
		return NGUITools.PlaySound(clip, volume, 1f);
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x0004BA54 File Offset: 0x00049C54
	public static AudioSource PlaySound(AudioClip clip, float volume, float pitch)
	{
		volume *= NGUITools.soundVolume;
		if (clip != null && volume > 0.01f)
		{
			if (NGUITools.mListener == null)
			{
				NGUITools.mListener = global::UnityEngine.Object.FindObjectOfType(typeof(AudioListener)) as AudioListener;
				if (NGUITools.mListener == null)
				{
					Camera camera = Camera.main;
					if (camera == null)
					{
						camera = global::UnityEngine.Object.FindObjectOfType(typeof(Camera)) as Camera;
					}
					if (camera != null)
					{
						NGUITools.mListener = camera.gameObject.AddComponent<AudioListener>();
					}
				}
			}
			if (NGUITools.mListener != null)
			{
				AudioSource audioSource = NGUITools.mListener.audio;
				if (audioSource == null)
				{
					audioSource = NGUITools.mListener.gameObject.AddComponent<AudioSource>();
				}
				audioSource.pitch = pitch;
				audioSource.PlayOneShot(clip, volume);
				return audioSource;
			}
		}
		return null;
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x0004BB48 File Offset: 0x00049D48
	public static WWW OpenURL(string url)
	{
		WWW www = null;
		try
		{
			www = new WWW(url);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex.Message);
		}
		return www;
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x0004BB88 File Offset: 0x00049D88
	public static WWW OpenURL(string url, WWWForm form)
	{
		if (form == null)
		{
			return NGUITools.OpenURL(url);
		}
		WWW www = null;
		try
		{
			www = new WWW(url, form);
		}
		catch (Exception ex)
		{
			Debug.LogError((ex == null) ? "<null>" : ex.Message);
		}
		return www;
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x0000F775 File Offset: 0x0000D975
	public static int RandomRange(int min, int max)
	{
		if (min == max)
		{
			return min;
		}
		return global::UnityEngine.Random.Range(min, max + 1);
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x0004BBE4 File Offset: 0x00049DE4
	public static string GetHierarchy(GameObject obj)
	{
		string text = obj.name;
		while (obj.transform.parent != null)
		{
			obj = obj.transform.parent.gameObject;
			text = obj.name + "/" + text;
		}
		return "\"" + text + "\"";
	}

	// Token: 0x06001049 RID: 4169 RVA: 0x0004BC48 File Offset: 0x00049E48
	public static Color ParseColor(string text, int offset)
	{
		int num = (NGUIMath.HexToDecimal(text[offset]) << 4) | NGUIMath.HexToDecimal(text[offset + 1]);
		int num2 = (NGUIMath.HexToDecimal(text[offset + 2]) << 4) | NGUIMath.HexToDecimal(text[offset + 3]);
		int num3 = (NGUIMath.HexToDecimal(text[offset + 4]) << 4) | NGUIMath.HexToDecimal(text[offset + 5]);
		float num4 = 0.003921569f;
		return new Color(num4 * (float)num, num4 * (float)num2, num4 * (float)num3);
	}

	// Token: 0x0600104A RID: 4170 RVA: 0x0004BCCC File Offset: 0x00049ECC
	public static string EncodeColor(Color c)
	{
		int num = 16777215 & (NGUIMath.ColorToInt(c) >> 8);
		return NGUIMath.DecimalToHex(num);
	}

	// Token: 0x0600104B RID: 4171 RVA: 0x0004BCF0 File Offset: 0x00049EF0
	public static int ParseSymbol(string text, int index, List<Color> colors, bool premultiply)
	{
		int length = text.Length;
		if (index + 2 < length)
		{
			if (text[index + 1] == '-')
			{
				if (text[index + 2] == ']')
				{
					if (colors != null && colors.Count > 1)
					{
						colors.RemoveAt(colors.Count - 1);
					}
					return 3;
				}
			}
			else if (index + 7 < length && text[index + 7] == ']')
			{
				if (colors != null)
				{
					Color color = NGUITools.ParseColor(text, index + 1);
					if (NGUITools.EncodeColor(color) != text.Substring(index + 1, 6).ToUpper())
					{
						return 0;
					}
					color.a = ((colors.Count < 1) ? 1f : colors[colors.Count - 1].a);
					if (premultiply && color.a != 1f)
					{
						color = Color.Lerp(NGUITools.mInvisible, color, color.a);
					}
					colors.Add(color);
				}
				return 8;
			}
		}
		return 0;
	}

	// Token: 0x0600104C RID: 4172 RVA: 0x0004BE08 File Offset: 0x0004A008
	public static string StripSymbols(string text)
	{
		if (text != null)
		{
			text = text.Replace("\\n", "\n");
			int i = 0;
			int num = text.Length;
			while (i < num)
			{
				char c = text[i];
				if (c == '[')
				{
					int num2 = NGUITools.ParseSymbol(text, i, null, false);
					if (num2 > 0)
					{
						text = text.Remove(i, num2);
						num = text.Length;
						continue;
					}
				}
				i++;
			}
		}
		return text;
	}

	// Token: 0x0600104D RID: 4173 RVA: 0x0000F789 File Offset: 0x0000D989
	public static T[] FindActive<T>() where T : Component
	{
		return global::UnityEngine.Object.FindSceneObjectsOfType(typeof(T)) as T[];
	}

	// Token: 0x0600104E RID: 4174 RVA: 0x0004BE80 File Offset: 0x0004A080
	public static Camera FindCameraForLayer(int layer)
	{
		int num = 1 << layer;
		Camera[] array = NGUITools.FindActive<Camera>();
		int i = 0;
		int num2 = array.Length;
		while (i < num2)
		{
			Camera camera = array[i];
			if ((camera.cullingMask & num) != 0)
			{
				return camera;
			}
			i++;
		}
		return null;
	}

	// Token: 0x0600104F RID: 4175 RVA: 0x0004BEC8 File Offset: 0x0004A0C8
	public static BoxCollider AddWidgetCollider(GameObject go)
	{
		if (go != null)
		{
			Collider component = go.GetComponent<Collider>();
			BoxCollider boxCollider = component as BoxCollider;
			if (boxCollider == null)
			{
				if (component != null)
				{
					if (Application.isPlaying)
					{
						global::UnityEngine.Object.Destroy(component);
					}
					else
					{
						global::UnityEngine.Object.DestroyImmediate(component);
					}
				}
				boxCollider = go.AddComponent<BoxCollider>();
			}
			int num = NGUITools.CalculateNextDepth(go);
			Bounds bounds = NGUIMath.CalculateRelativeWidgetBounds(go.transform);
			boxCollider.isTrigger = true;
			boxCollider.center = bounds.center + Vector3.back * ((float)num * 0.25f);
			boxCollider.size = new Vector3(bounds.size.x, bounds.size.y, 0f);
			return boxCollider;
		}
		return null;
	}

	// Token: 0x06001050 RID: 4176 RVA: 0x0004BF9C File Offset: 0x0004A19C
	public static string GetName<T>() where T : Component
	{
		string text = typeof(T).ToString();
		if (text.StartsWith("UI"))
		{
			text = text.Substring(2);
		}
		else if (text.StartsWith("UnityEngine."))
		{
			text = text.Substring(12);
		}
		return text;
	}

	// Token: 0x06001051 RID: 4177 RVA: 0x0004BFF0 File Offset: 0x0004A1F0
	public static GameObject AddChild(GameObject parent)
	{
		GameObject gameObject = new GameObject();
		if (parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x06001052 RID: 4178 RVA: 0x0004C050 File Offset: 0x0004A250
	public static GameObject AddChild(GameObject parent, GameObject prefab)
	{
		GameObject gameObject = global::UnityEngine.Object.Instantiate(prefab) as GameObject;
		if (gameObject != null && parent != null)
		{
			Transform transform = gameObject.transform;
			transform.parent = parent.transform;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			gameObject.layer = parent.layer;
		}
		return gameObject;
	}

	// Token: 0x06001053 RID: 4179 RVA: 0x0004C0C4 File Offset: 0x0004A2C4
	public static int CalculateNextDepth(GameObject go)
	{
		int num = -1;
		UIWidget[] componentsInChildren = go.GetComponentsInChildren<UIWidget>();
		int i = 0;
		int num2 = componentsInChildren.Length;
		while (i < num2)
		{
			num = Mathf.Max(num, componentsInChildren[i].depth);
			i++;
		}
		return num + 1;
	}

	// Token: 0x06001054 RID: 4180 RVA: 0x0004C104 File Offset: 0x0004A304
	public static T AddChild<T>(GameObject parent) where T : Component
	{
		GameObject gameObject = NGUITools.AddChild(parent);
		gameObject.name = NGUITools.GetName<T>();
		return gameObject.AddComponent<T>();
	}

	// Token: 0x06001055 RID: 4181 RVA: 0x0004C12C File Offset: 0x0004A32C
	public static T AddWidget<T>(GameObject go) where T : UIWidget
	{
		int num = NGUITools.CalculateNextDepth(go);
		T t = NGUITools.AddChild<T>(go);
		t.depth = num;
		Transform transform = t.transform;
		transform.localPosition = Vector3.zero;
		transform.localRotation = Quaternion.identity;
		transform.localScale = new Vector3(100f, 100f, 1f);
		t.gameObject.layer = go.layer;
		return t;
	}

	// Token: 0x06001056 RID: 4182 RVA: 0x0004C1AC File Offset: 0x0004A3AC
	public static UISprite AddSprite(GameObject go, UIAtlas atlas, string spriteName)
	{
		UIAtlas.Sprite sprite = ((!(atlas != null)) ? null : atlas.GetSprite(spriteName));
		UISprite uisprite = ((sprite != null && !(sprite.inner == sprite.outer)) ? NGUITools.AddWidget<UISlicedSprite>(go) : NGUITools.AddWidget<UISprite>(go));
		uisprite.atlas = atlas;
		uisprite.spriteName = spriteName;
		return uisprite;
	}

	// Token: 0x06001057 RID: 4183 RVA: 0x0004C210 File Offset: 0x0004A410
	public static T FindInParents<T>(GameObject go) where T : Component
	{
		if (go == null)
		{
			return (T)((object)null);
		}
		object obj = go.GetComponent<T>();
		if (obj == null)
		{
			Transform transform = go.transform.parent;
			while (transform != null && obj == null)
			{
				obj = transform.gameObject.GetComponent<T>();
				transform = transform.parent;
			}
		}
		return (T)((object)obj);
	}

	// Token: 0x06001058 RID: 4184 RVA: 0x0004C284 File Offset: 0x0004A484
	public static void Destroy(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isPlaying)
			{
				if (obj is GameObject)
				{
					GameObject gameObject = obj as GameObject;
					gameObject.transform.parent = null;
				}
				global::UnityEngine.Object.Destroy(obj);
			}
			else
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
		}
	}

	// Token: 0x06001059 RID: 4185 RVA: 0x0000F79F File Offset: 0x0000D99F
	public static void DestroyImmediate(global::UnityEngine.Object obj)
	{
		if (obj != null)
		{
			if (Application.isEditor)
			{
				global::UnityEngine.Object.DestroyImmediate(obj);
			}
			else
			{
				global::UnityEngine.Object.Destroy(obj);
			}
		}
	}

	// Token: 0x0600105A RID: 4186 RVA: 0x0004C2D8 File Offset: 0x0004A4D8
	public static void Broadcast(string funcName)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x0600105B RID: 4187 RVA: 0x0004C31C File Offset: 0x0004A51C
	public static void Broadcast(string funcName, object param)
	{
		GameObject[] array = global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			array[i].SendMessage(funcName, param, SendMessageOptions.DontRequireReceiver);
			i++;
		}
	}

	// Token: 0x0600105C RID: 4188 RVA: 0x0004C360 File Offset: 0x0004A560
	public static bool IsChild(Transform parent, Transform child)
	{
		if (parent == null || child == null)
		{
			return false;
		}
		while (child != null)
		{
			if (child == parent)
			{
				return true;
			}
			child = child.parent;
		}
		return false;
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x0004C3B0 File Offset: 0x0004A5B0
	private static void Activate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, true);
		int i = 0;
		int childCount = t.GetChildCount();
		while (i < childCount)
		{
			Transform child = t.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				return;
			}
			i++;
		}
		int j = 0;
		int childCount2 = t.GetChildCount();
		while (j < childCount2)
		{
			Transform child2 = t.GetChild(j);
			NGUITools.Activate(child2);
			j++;
		}
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x0000F7C8 File Offset: 0x0000D9C8
	private static void Deactivate(Transform t)
	{
		NGUITools.SetActiveSelf(t.gameObject, false);
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x0000F7D6 File Offset: 0x0000D9D6
	public static void SetActive(GameObject go, bool state)
	{
		if (state)
		{
			NGUITools.Activate(go.transform);
		}
		else
		{
			NGUITools.Deactivate(go.transform);
		}
	}

	// Token: 0x06001060 RID: 4192 RVA: 0x0004C428 File Offset: 0x0004A628
	public static void SetActiveChildren(GameObject go, bool state)
	{
		Transform transform = go.transform;
		if (state)
		{
			int i = 0;
			int childCount = transform.GetChildCount();
			while (i < childCount)
			{
				Transform child = transform.GetChild(i);
				NGUITools.Activate(child);
				i++;
			}
		}
		else
		{
			int j = 0;
			int childCount2 = transform.GetChildCount();
			while (j < childCount2)
			{
				Transform child2 = transform.GetChild(j);
				NGUITools.Deactivate(child2);
				j++;
			}
		}
	}

	// Token: 0x06001061 RID: 4193 RVA: 0x0000F7F9 File Offset: 0x0000D9F9
	public static bool GetActive(GameObject go)
	{
		return go && go.activeInHierarchy;
	}

	// Token: 0x06001062 RID: 4194 RVA: 0x0000F80F File Offset: 0x0000DA0F
	public static void SetActiveSelf(GameObject go, bool state)
	{
		go.SetActive(state);
	}

	// Token: 0x06001063 RID: 4195 RVA: 0x0004C4A0 File Offset: 0x0004A6A0
	public static void SetLayer(GameObject go, int layer)
	{
		go.layer = layer;
		Transform transform = go.transform;
		int i = 0;
		int childCount = transform.GetChildCount();
		while (i < childCount)
		{
			Transform child = transform.GetChild(i);
			NGUITools.SetLayer(child.gameObject, layer);
			i++;
		}
	}

	// Token: 0x06001064 RID: 4196 RVA: 0x0000F818 File Offset: 0x0000DA18
	public static Vector3 Round(Vector3 v)
	{
		v.x = Mathf.Round(v.x);
		v.y = Mathf.Round(v.y);
		v.z = Mathf.Round(v.z);
		return v;
	}

	// Token: 0x06001065 RID: 4197 RVA: 0x0004C4E8 File Offset: 0x0004A6E8
	public static void MakePixelPerfect(Transform t)
	{
		UIWidget component = t.GetComponent<UIWidget>();
		if (component != null)
		{
			component.MakePixelPerfect();
		}
		else
		{
			t.localPosition = NGUITools.Round(t.localPosition);
			t.localScale = NGUITools.Round(t.localScale);
			int i = 0;
			int childCount = t.childCount;
			while (i < childCount)
			{
				NGUITools.MakePixelPerfect(t.GetChild(i));
				i++;
			}
		}
	}

	// Token: 0x06001066 RID: 4198 RVA: 0x0004C55C File Offset: 0x0004A75C
	public static bool Save(string fileName, byte[] bytes)
	{
		if (!NGUITools.fileAccess)
		{
			return false;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (bytes == null)
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return true;
		}
		FileStream fileStream = null;
		try
		{
			fileStream = File.Create(text);
		}
		catch (Exception ex)
		{
			NGUIDebug.Log(ex.Message);
			return false;
		}
		fileStream.Write(bytes, 0, bytes.Length);
		fileStream.Close();
		return true;
	}

	// Token: 0x06001067 RID: 4199 RVA: 0x0004C5EC File Offset: 0x0004A7EC
	public static byte[] Load(string fileName)
	{
		if (!NGUITools.fileAccess)
		{
			return null;
		}
		string text = Application.persistentDataPath + "/" + fileName;
		if (File.Exists(text))
		{
			return File.ReadAllBytes(text);
		}
		return null;
	}

	// Token: 0x06001068 RID: 4200 RVA: 0x0004C62C File Offset: 0x0004A82C
	public static Color ApplyPMA(Color c)
	{
		if (c.a != 1f)
		{
			c.r *= c.a;
			c.g *= c.a;
			c.b *= c.a;
		}
		return c;
	}

	// Token: 0x04000B70 RID: 2928
	private static AudioListener mListener;

	// Token: 0x04000B71 RID: 2929
	private static bool mLoaded = false;

	// Token: 0x04000B72 RID: 2930
	private static float mGlobalVolume = 1f;

	// Token: 0x04000B73 RID: 2931
	private static Color mInvisible = new Color(0f, 0f, 0f, 0f);
}
