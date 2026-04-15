using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x02000192 RID: 402
	public class Data
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x0000B4B9 File Offset: 0x000096B9
		public Data(Id id)
		{
			this.userId = id;
			this.data = new Hashtable();
			this.fragments = new Hashtable();
			this.fullFetch = false;
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0000B4E5 File Offset: 0x000096E5
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0000B4ED File Offset: 0x000096ED
		public Id userId { get; private set; }

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0000B4F6 File Offset: 0x000096F6
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x0000B4FE File Offset: 0x000096FE
		public Hashtable data { get; private set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x0000B507 File Offset: 0x00009707
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0000B50F File Offset: 0x0000970F
		public Hashtable fragments { get; private set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x0000B518 File Offset: 0x00009718
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x0000B520 File Offset: 0x00009720
		public bool fullFetch { get; private set; }

		// Token: 0x06000A1D RID: 2589 RVA: 0x00036C9C File Offset: 0x00034E9C
		public void Load(string key)
		{
			object json = SecurePrefs.GetJSON(key);
			if (json != null && json is Hashtable)
			{
				this.StoreResult((Hashtable)json, true);
			}
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00036CD0 File Offset: 0x00034ED0
		public void Save(string key)
		{
			string text = SecurePrefs.SetJSON(key, this.fragments);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00036CEC File Offset: 0x00034EEC
		public void StoreResult(Hashtable obj, bool full)
		{
			if (obj == null)
			{
				return;
			}
			if (full)
			{
				this.fullFetch = true;
			}
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string text = dictionaryEntry.Key.ToString();
				this.data[text] = dictionaryEntry.Value;
				this.fragments[text] = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
			}
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00036D94 File Offset: 0x00034F94
		public Hashtable Delta(Hashtable obj)
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj2 in obj)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				object obj3 = this.fragments[dictionaryEntry.Key];
				JSON.Fragment fragment = new JSON.Fragment(JSON.Stringify(dictionaryEntry.Value));
				if (obj3 == null || !this.Equal(obj3, fragment))
				{
					hashtable.Add(dictionaryEntry.Key, fragment);
				}
				else
				{
					Debug.Log("skipping save for key: " + dictionaryEntry.Key, new object[0]);
				}
			}
			return hashtable;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0000B529 File Offset: 0x00009729
		private bool Equal(object o1, object o2)
		{
			return JSON.Stringify(o1) == JSON.Stringify(o2);
		}
	}
}
