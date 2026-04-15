using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EB
{
	// Token: 0x0200008F RID: 143
	public static class Memory
	{
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x060004B2 RID: 1202 RVA: 0x000080B4 File Offset: 0x000062B4
		// (remove) Token: 0x060004B3 RID: 1203 RVA: 0x000080CB File Offset: 0x000062CB
		public static event Action OnBreach;

		// Token: 0x060004B4 RID: 1204 RVA: 0x00023D00 File Offset: 0x00021F00
		private static Memory.TypeInfo GetTypeInfo(Type type)
		{
			Dictionary<Type, Memory.TypeInfo> types = Memory._types;
			Memory.TypeInfo typeInfo;
			lock (types)
			{
				if (!Memory._types.TryGetValue(type, out typeInfo))
				{
					typeInfo = new Memory.TypeInfo(type);
					Memory._types[type] = typeInfo;
				}
			}
			return typeInfo;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x000080E2 File Offset: 0x000062E2
		public static void Lock(object instance)
		{
			Memory.Lock(instance, false);
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00023D5C File Offset: 0x00021F5C
		public static void Lock(object instance, bool deep)
		{
			if (instance == null)
			{
				return;
			}
			Memory.Locked locked = new Memory.Locked();
			locked.instance = instance;
			locked.info = Memory.GetTypeInfo(instance.GetType());
			locked.deep = deep;
			locked.hash = locked.info.GetHash(instance, locked.deep);
			List<Memory.Locked> locked2 = Memory._locked;
			lock (locked2)
			{
				Memory._locked.Add(locked);
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00023DE0 File Offset: 0x00021FE0
		public static void Unlock(object instance)
		{
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				Memory._locked.RemoveAll((Memory.Locked obj) => obj.instance == instance);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00023E3C File Offset: 0x0002203C
		public static void Update(int maxItems)
		{
			if (Memory.Breach)
			{
				return;
			}
			List<Memory.Locked> locked = Memory._locked;
			lock (locked)
			{
				maxItems = Mathf.Min(maxItems, Memory._locked.Count);
				for (int i = 0; i < maxItems; i++)
				{
					Memory._index = (Memory._index + 1) % Memory._locked.Count;
					Memory.Locked locked2 = Memory._locked[Memory._index];
					if (locked2.instance == null)
					{
						Memory._locked[Memory._index] = Memory._locked[Memory._locked.Count - 1];
						Memory._locked.RemoveAt(Memory._locked.Count - 1);
					}
					else
					{
						byte[] hash = locked2.info.GetHash(locked2.instance, locked2.deep);
						for (int j = 0; j < hash.Length; j++)
						{
							if (hash[j] != locked2.hash[j])
							{
								Memory.Breach = true;
								Debug.LogError(string.Concat(new object[]
								{
									"Breach detected! for object ",
									locked2.instance,
									" ",
									Encoding.ToHexString(hash, 0),
									" != ",
									Encoding.ToHexString(locked2.hash, 0)
								}), new object[0]);
								if (Memory.OnBreach != null)
								{
									Memory.OnBreach();
								}
								return;
							}
						}
					}
				}
			}
		}

		// Token: 0x04000346 RID: 838
		private static Dictionary<Type, Memory.TypeInfo> _types = new Dictionary<Type, Memory.TypeInfo>();

		// Token: 0x04000347 RID: 839
		private static List<Memory.Locked> _locked = new List<Memory.Locked>();

		// Token: 0x04000348 RID: 840
		private static int _index = 0;

		// Token: 0x04000349 RID: 841
		public static SafeBool Breach = false;

		// Token: 0x02000090 RID: 144
		private class TypeInfo
		{
			// Token: 0x060004B9 RID: 1209 RVA: 0x00023FDC File Offset: 0x000221DC
			public TypeInfo(Type type)
			{
				FieldInfo[] array = type.GetFields(BindingFlags.Instance | BindingFlags.Public);
				foreach (FieldInfo fieldInfo in array)
				{
					if (fieldInfo.GetCustomAttributes(typeof(UncheckedAttribute), true).Length == 0)
					{
						this.fields.Add(fieldInfo);
					}
				}
			}

			// Token: 0x060004BA RID: 1210 RVA: 0x00024044 File Offset: 0x00022244
			private void Hash(Digest digest, object value, bool deep)
			{
				if (value != null)
				{
					Type type = value.GetType();
					if (type.IsArray || value is IList)
					{
						IEnumerator enumerator = AOT.GetEnumerator(value);
						if (enumerator != null)
						{
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								this.Hash(digest, obj, deep);
							}
						}
					}
					else if (value is IDictionary)
					{
						IDictionaryEnumerator dictionaryEnumerator = AOT.GetDictionaryEnumerator(value);
						if (dictionaryEnumerator != null)
						{
							while (dictionaryEnumerator.MoveNext())
							{
								this.Hash(digest, dictionaryEnumerator.Key, deep);
								this.Hash(digest, dictionaryEnumerator.Value, deep);
							}
						}
					}
					else if (type == typeof(int))
					{
						digest.Update(BitConverter.GetBytes((int)value));
					}
					else if (type == typeof(uint))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(bool))
					{
						digest.Update(BitConverter.GetBytes((bool)value));
					}
					else if (type == typeof(ushort))
					{
						digest.Update(BitConverter.GetBytes((ushort)value));
					}
					else if (type == typeof(short))
					{
						digest.Update(BitConverter.GetBytes((short)value));
					}
					else if (type == typeof(float))
					{
						digest.Update(BitConverter.GetBytes((float)value));
					}
					else if (type == typeof(double))
					{
						digest.Update(BitConverter.GetBytes((double)value));
					}
					else if (type == typeof(ulong))
					{
						digest.Update(BitConverter.GetBytes((ulong)value));
					}
					else if (type == typeof(long))
					{
						digest.Update(BitConverter.GetBytes((uint)value));
					}
					else if (type == typeof(string))
					{
						digest.Update(Encoding.GetBytes((string)value));
					}
					else if (type.IsEnum)
					{
						digest.Update(BitConverter.GetBytes(Convert.ToInt32(value)));
					}
					else if (type.IsClass && deep)
					{
						Memory.TypeInfo typeInfo = Memory.GetTypeInfo(type);
						typeInfo._GetHash(digest, value, deep);
					}
				}
			}

			// Token: 0x060004BB RID: 1211 RVA: 0x000242B8 File Offset: 0x000224B8
			private void _GetHash(Digest digest, object instance, bool deep)
			{
				foreach (FieldInfo fieldInfo in this.fields)
				{
					object value = fieldInfo.GetValue(instance);
					this.Hash(digest, value, deep);
				}
			}

			// Token: 0x060004BC RID: 1212 RVA: 0x0002431C File Offset: 0x0002251C
			public byte[] GetHash(object instance, bool deep)
			{
				Digest digest = Digest.FNV64();
				this._GetHash(digest, instance, deep);
				return digest.Final();
			}

			// Token: 0x0400034B RID: 843
			public List<FieldInfo> fields = new List<FieldInfo>();
		}

		// Token: 0x02000091 RID: 145
		private class Locked
		{
			// Token: 0x0400034C RID: 844
			public object instance;

			// Token: 0x0400034D RID: 845
			public Memory.TypeInfo info;

			// Token: 0x0400034E RID: 846
			public byte[] hash;

			// Token: 0x0400034F RID: 847
			public bool deep;
		}
	}
}
