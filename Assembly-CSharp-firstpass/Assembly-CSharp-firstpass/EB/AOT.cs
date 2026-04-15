using System;
using System.Collections;
using System.Reflection;

namespace EB
{
	// Token: 0x0200004B RID: 75
	public static class AOT
	{
		// Token: 0x060002A6 RID: 678 RVA: 0x0001BCA8 File Offset: 0x00019EA8
		public static IEnumerator GetEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IEnumerable));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IEnumerator enumerator = null;
			try
			{
				enumerator = (IEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return enumerator;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0001BD6C File Offset: 0x00019F6C
		public static IDictionaryEnumerator GetDictionaryEnumerator(object obj)
		{
			if (obj == null)
			{
				return null;
			}
			Type[] interfaces = obj.GetType().GetInterfaces();
			Type type = Array.Find<Type>(interfaces, (Type x) => !x.IsGenericType && x == typeof(IDictionary));
			if (type == null)
			{
				Debug.LogError("Object does not implement IEnumerable interface: " + obj.GetType(), new object[0]);
				return null;
			}
			MethodInfo method = type.GetMethod("GetEnumerator");
			if (method == null)
			{
				Debug.LogError("Failed to get method on: " + obj.GetType(), new object[0]);
				return null;
			}
			IDictionaryEnumerator dictionaryEnumerator = null;
			try
			{
				dictionaryEnumerator = (IDictionaryEnumerator)method.Invoke(obj, null);
			}
			catch
			{
			}
			return dictionaryEnumerator;
		}
	}
}
