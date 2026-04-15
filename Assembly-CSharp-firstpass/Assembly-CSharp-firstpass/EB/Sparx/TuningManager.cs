using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace EB.Sparx
{
	// Token: 0x020001DA RID: 474
	public class TuningManager : SubSystem
	{
		// Token: 0x06000C13 RID: 3091 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Initialize(Config config)
		{
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x0003B888 File Offset: 0x00039A88
		public override IEnumerator LoadOfflineData()
		{
			yield break;
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0000C734 File Offset: 0x0000A934
		public override void Connect()
		{
			this.Refresh();
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x000055D5 File Offset: 0x000037D5
		public override void Disconnect(bool isLogout)
		{
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0003B89C File Offset: 0x00039A9C
		public void Refresh()
		{
			Request request = base.Hub.ApiEndPoint.Get("/tuning");
			base.Hub.ApiEndPoint.Service(request, delegate(Response res)
			{
				if (res.sucessful)
				{
					this.OnRefresh(string.Empty, res.arrayList);
				}
				else
				{
					this.OnRefresh(res.localizedError, null);
				}
			});
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0003B8E0 File Offset: 0x00039AE0
		private void OnRefresh(string error, ArrayList data)
		{
			if (!string.IsNullOrEmpty(error))
			{
				base.FatalError(error);
				return;
			}
			base.State = SubSystemState.Connected;
			this._data.Clear();
			foreach (object obj in data)
			{
				Hashtable hashtable = (Hashtable)obj;
				Dot.DeepCopy(hashtable, this._data);
			}
			Debug.Log("Got data: " + JSON.Stringify(this._data), new object[0]);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0003B98C File Offset: 0x00039B8C
		public void Apply(object instance, FieldInfo field, string name)
		{
			if (field.FieldType.IsPrimitive || field.FieldType == typeof(string))
			{
				object obj = Dot.Find(name, this._data);
				if (obj != null)
				{
					obj = Convert.ChangeType(obj, field.FieldType);
					if (obj != null)
					{
						field.SetValue(instance, obj);
					}
				}
			}
			else if (field.FieldType.IsEnum)
			{
				object obj2 = Dot.Find(name, this._data);
				if (obj2 != null)
				{
					obj2 = Enum.Parse(field.FieldType, obj2.ToString(), true);
					if (obj2 != null)
					{
						field.SetValue(instance, obj2);
					}
				}
			}
			else if (field.FieldType.IsArray || field.FieldType.IsSubclassOf(typeof(IList)))
			{
				IList list = (IList)field.GetValue(instance);
				if (list != null)
				{
					for (int i = 0; i < list.Count; i++)
					{
						string text = name + '.' + i;
						object obj3 = Dot.Find(text, this._data);
						if (obj3 != null)
						{
							object obj4 = list[i];
							if (obj4 != null)
							{
								if (obj4.GetType() == typeof(string))
								{
									list[i] = obj3.ToString();
								}
								else if (obj4.GetType().IsPrimitive)
								{
									obj3 = Convert.ChangeType(obj3, obj4.GetType());
									if (obj3 != null)
									{
										list[i] = obj3;
									}
								}
								else
								{
									this.Apply(obj4, text);
								}
							}
						}
					}
				}
			}
			else if (field.FieldType.IsClass)
			{
				Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(field.FieldType);
				if (classInfo != null)
				{
					object value = field.GetValue(instance);
					if (value != null)
					{
						this.Apply(value, name + "." + StringUtil.SafeKey(field.Name));
					}
				}
			}
			else if (instance != null)
			{
				Serialization.CachedClassInfo classInfo2 = Serialization.GetClassInfo(instance.GetType());
				if (classInfo2 != null)
				{
					this.Apply(instance, name);
				}
			}
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0003BBB8 File Offset: 0x00039DB8
		public void Apply(object instance, string name)
		{
			if (instance == null)
			{
				return;
			}
			Serialization.CachedClassInfo classInfo = Serialization.GetClassInfo(instance.GetType());
			if (classInfo != null)
			{
				foreach (KeyValuePair<string, FieldInfo> keyValuePair in classInfo.fields)
				{
					string text = name + "." + StringUtil.SafeKey(keyValuePair.Key);
					this.Apply(instance, keyValuePair.Value, text);
				}
			}
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0000C73C File Offset: 0x0000A93C
		public string GetString(string name, string defaultValue)
		{
			return Dot.String(name, this._data, defaultValue);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0000C74B File Offset: 0x0000A94B
		public int GetInt(string name, int defaultValue)
		{
			return Dot.Integer(name, this._data, defaultValue);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0000C75A File Offset: 0x0000A95A
		public bool GetBool(string name, bool defaultValue)
		{
			return Dot.Bool(name, this._data, defaultValue);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0000C769 File Offset: 0x0000A969
		public float GetFloat(string name, float defaultValue)
		{
			return Dot.Single(name, this._data, defaultValue);
		}

		// Token: 0x0400082A RID: 2090
		private Hashtable _data = new Hashtable();
	}
}
