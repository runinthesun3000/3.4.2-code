using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace EB
{
	// Token: 0x020000AF RID: 175
	public static class Util
	{
		// Token: 0x06000567 RID: 1383 RVA: 0x0000866D File Offset: 0x0000686D
		public static T[] GetEnumValues<T>()
		{
			return (T[])Enum.GetValues(typeof(T));
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00026188 File Offset: 0x00024388
		public static Hashtable FromList(params object[] list)
		{
			if ((list.Length & 1) == 1)
			{
				throw new Exception("List must be even length!");
			}
			Hashtable hashtable = new Hashtable();
			int num = list.Length / 2;
			for (int i = 0; i < num; i++)
			{
				hashtable.Add(list[i * 2], list[i * 2 + 1]);
			}
			return hashtable;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x000261DC File Offset: 0x000243DC
		public static Rect RectFromPointSize(Vector2 pt, Vector2 size)
		{
			Vector2 vector = size * 0.5f;
			return new Rect(pt.x - vector.x, pt.y - vector.y, size.x, size.y);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00008683 File Offset: 0x00006883
		public static Vector2 ScreenSize
		{
			get
			{
				return new Vector2((float)Screen.width, (float)Screen.height);
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x00008696 File Offset: 0x00006896
		public static Vector2 ScreenCenter
		{
			get
			{
				return Util.ScreenSize * 0.5f;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00026228 File Offset: 0x00024428
		public static void SetActiveRecursive(GameObject obj, bool active)
		{
			if (obj != null)
			{
				obj.active = active;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetActiveRecursive(transform.gameObject, active);
				}
			}
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x000086A7 File Offset: 0x000068A7
		public static void SetActiveRecursive(GameObject obj, string name, bool active)
		{
			Util.SetActiveRecursive(Util.GetObject(obj, name, true), active);
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x000086B7 File Offset: 0x000068B7
		public static void SetLayerRecursive(GameObject obj, string name, int layer)
		{
			Util.SetLayerRecursive(Util.GetObject(obj, name), layer);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x000262A4 File Offset: 0x000244A4
		public static void SetLayerRecursive(GameObject obj, int layer)
		{
			if (obj != null)
			{
				obj.layer = layer;
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Util.SetLayerRecursive(transform.gameObject, layer);
				}
			}
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x000086C6 File Offset: 0x000068C6
		public static void SetLayerRecursiveCheckRoot(GameObject obj, string name, int layer)
		{
			if (obj != null && obj.layer != layer)
			{
				Util.SetLayerRecursive(obj, name, layer);
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000086E8 File Offset: 0x000068E8
		public static void SetLayerRecursiveCheckRoot(GameObject root, int layer)
		{
			if (root != null && root.layer != layer)
			{
				Util.SetLayerRecursive(root, layer);
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00026320 File Offset: 0x00024520
		public static T FindComponent<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					t = Util.FindComponent<T>(transform.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x000263D4 File Offset: 0x000245D4
		public static T FindComponentUpwards<T>(GameObject obj) where T : Component
		{
			if (obj != null)
			{
				T t = obj.GetComponent<T>();
				if (t != null)
				{
					return t;
				}
				Transform parent = obj.transform.parent;
				if (parent != null)
				{
					t = Util.FindComponentUpwards<T>(obj.transform.parent.gameObject);
					if (t != null)
					{
						return t;
					}
				}
			}
			return (T)((object)null);
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00026450 File Offset: 0x00024650
		public static T[] FindAllComponents<T>(GameObject obj) where T : Component
		{
			List<T> list = new List<T>();
			if (obj != null)
			{
				T[] array = obj.GetComponents<T>();
				if (array != null)
				{
					foreach (T t in array)
					{
						list.Add(t);
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					array = Util.FindAllComponents<T>(transform.gameObject);
					if (array != null)
					{
						foreach (T t2 in array)
						{
							list.Add(t2);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00008709 File Offset: 0x00006909
		public static void Parent(GameObject parent, string name, GameObject child)
		{
			Util.Parent(Util.GetObjectExactMatch(parent, name), child);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00026548 File Offset: 0x00024748
		public static void Parent(Transform parent, Transform child)
		{
			Vector3 localPosition = child.localPosition;
			Quaternion localRotation = child.localRotation;
			Vector3 localScale = child.localScale;
			child.parent = parent;
			child.localPosition = localPosition;
			child.localRotation = localRotation;
			child.localScale = localScale;
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00008718 File Offset: 0x00006918
		public static void Parent(GameObject parent, GameObject child)
		{
			if (parent != null && child != null)
			{
				Util.Parent(parent.transform, child.transform);
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00026588 File Offset: 0x00024788
		public static GameObject[] GetObjects(GameObject obj, string name = null)
		{
			List<GameObject> list = new List<GameObject>();
			if (obj == null)
			{
				return list.ToArray();
			}
			if (name == null || obj.name.Contains(name))
			{
				list.Add(obj);
			}
			foreach (object obj2 in obj.transform)
			{
				Transform transform = (Transform)obj2;
				GameObject[] objects = Util.GetObjects(transform.gameObject, name);
				foreach (GameObject gameObject in objects)
				{
					list.Add(gameObject);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00008743 File Offset: 0x00006943
		public static GameObject GetObject(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, false);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0000874D File Offset: 0x0000694D
		public static GameObject GetObjectExactMatch(GameObject obj, string name)
		{
			return Util.GetObject(obj, name, true);
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0002665C File Offset: 0x0002485C
		public static GameObject GetObject(GameObject obj, string name, bool bExactMatch)
		{
			if (obj == null || string.IsNullOrEmpty(name))
			{
				return null;
			}
			if (!bExactMatch)
			{
				if (obj.name.Contains(name))
				{
					return obj;
				}
			}
			else if (obj.name == name)
			{
				return obj;
			}
			if (obj.transform)
			{
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					if (transform)
					{
						GameObject @object = Util.GetObject(transform.gameObject, name, bExactMatch);
						if (@object != null)
						{
							return @object;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0002674C File Offset: 0x0002494C
		public static Material[] GatherMaterials(GameObject obj, string name)
		{
			List<Material> list = new List<Material>();
			if (obj != null)
			{
				if (obj.renderer != null)
				{
					if (string.IsNullOrEmpty(name))
					{
						foreach (Material material in obj.renderer.materials)
						{
							list.Add(material);
						}
					}
					else
					{
						foreach (Material material2 in obj.renderer.materials)
						{
							if (material2.name.Contains(name))
							{
								list.Add(material2);
							}
						}
					}
				}
				foreach (object obj2 in obj.transform)
				{
					Transform transform = (Transform)obj2;
					Material[] array = Util.GatherMaterials(transform.gameObject, name);
					foreach (Material material3 in array)
					{
						list.Add(material3);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00026898 File Offset: 0x00024A98
		public static int[] GetIntArray(ArrayList data)
		{
			List<int> list = new List<int>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						int num = 0;
						if (int.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00026920 File Offset: 0x00024B20
		public static void BroadcastMessage(string message)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00026970 File Offset: 0x00024B70
		public static void BroadcastMessage(string message, object value)
		{
			foreach (GameObject gameObject in global::UnityEngine.Object.FindObjectsOfType(typeof(GameObject)))
			{
				if (gameObject)
				{
					gameObject.SendMessage(message, value, SendMessageOptions.DontRequireReceiver);
				}
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x000269C0 File Offset: 0x00024BC0
		public static float[] GetFloatArray(ArrayList data)
		{
			List<float> list = new List<float>();
			if (data != null)
			{
				foreach (object obj in data)
				{
					if (obj != null)
					{
						float num = 0f;
						if (float.TryParse(obj.ToString(), out num))
						{
							list.Add(num);
						}
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00026A4C File Offset: 0x00024C4C
		public static Transform Ascend(string ancestorName, Transform child)
		{
			if (!(child.transform.parent != null))
			{
				return null;
			}
			if (child.transform.parent.name == ancestorName)
			{
				return child.transform.parent;
			}
			return Util.Ascend(ancestorName, child.transform.parent);
		}
	}
}
