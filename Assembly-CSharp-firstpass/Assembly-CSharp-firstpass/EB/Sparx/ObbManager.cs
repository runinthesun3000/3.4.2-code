using System;
using System.Collections;
using System.IO;
using Ionic.Zlib;
using tar_cs;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001C4 RID: 452
	public class ObbManager
	{
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0000C230 File Offset: 0x0000A430
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0000C238 File Offset: 0x0000A438
		public string Error { get; private set; }

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0000C241 File Offset: 0x0000A441
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x0000C249 File Offset: 0x0000A449
		public Action<string> ProgessCallback { get; set; }

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0000C252 File Offset: 0x0000A452
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x0000C25A File Offset: 0x0000A45A
		public bool IsMounted { get; private set; }

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x0000B3EB File Offset: 0x000095EB
		private string BasePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "Content");
			}
		}

		// Token: 0x06000B77 RID: 2935 RVA: 0x0000C263 File Offset: 0x0000A463
		public Coroutine Check()
		{
			return Coroutines.Run(this.DoCheck());
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x00039E40 File Offset: 0x00038040
		private IEnumerator DoCheck()
		{
			this.Error = string.Empty;
			this.IsMounted = false;
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_CHECKING"));
			yield return 1;
			if (!GooglePlayDownloader.RunningOnAndroid())
			{
				yield break;
			}
			string expPath = GooglePlayDownloader.GetExpansionFilePath();
			if (string.IsNullOrEmpty(expPath))
			{
				this.Error = "ID_SPARX_OBB_ERROR";
				yield break;
			}
			Debug.Log("Ext Folder " + expPath);
			string extractFolder = Path.Combine(this.BasePath, GooglePlayDownloader.ObbVersion.ToString());
			if (this.CheckContent(extractFolder))
			{
				this.Mount(extractFolder);
				yield break;
			}
			string mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			if (string.IsNullOrEmpty(mainPath))
			{
				Debug.Log("Fetching main OBB ");
				GooglePlayDownloader.FetchOBB();
				yield return new WaitForSeconds(3f);
			}
			mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			if (string.IsNullOrEmpty(mainPath))
			{
				Debug.Log("Failed to download OBB");
				this.Error = "ID_SPARX_CONTENT_FAILED";
				yield break;
			}
			Debug.Log("Main Path: " + mainPath);
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_EXTRACTING"));
			yield return new WaitForFixedUpdate();
			yield return Coroutines.Run(this.Extract(extractFolder, mainPath));
			this.Mount(extractFolder);
			yield break;
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0000C270 File Offset: 0x0000A470
		private void Notify(string txt)
		{
			if (this.ProgessCallback != null)
			{
				this.ProgessCallback(txt);
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00039E5C File Offset: 0x0003805C
		private object ReadJsonFile(string path)
		{
			try
			{
				byte[] array = File.ReadAllBytes(path);
				return JSON.Parse(Encoding.GetString(array));
			}
			catch
			{
				Debug.Log("failed to load json file at path: " + path);
			}
			return null;
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x00039EB4 File Offset: 0x000380B4
		private void DeleteFolder(string path)
		{
			try
			{
				Directory.Delete(path, true);
			}
			catch
			{
			}
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x00039EE4 File Offset: 0x000380E4
		private bool CheckContent(string path)
		{
			Debug.Log("Checking content " + path);
			object obj = this.ReadJsonFile(Path.Combine(path, "files.json"));
			if (obj == null)
			{
				Debug.Log("Missing json file, path is no good", new object[0]);
				return false;
			}
			Hashtable hashtable = Dot.Object("files", obj, null);
			if (hashtable == null)
			{
				Debug.Log("Missing files entry, path is no good", new object[0]);
				return false;
			}
			foreach (object obj2 in hashtable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				string text = dictionaryEntry.Key.ToString();
				int num = int.Parse(dictionaryEntry.Value.ToString());
				try
				{
					FileInfo fileInfo = new FileInfo(Path.Combine(path, text));
					if (fileInfo.Length != (long)num)
					{
						Debug.Log("File size is bad " + text);
						return false;
					}
				}
				catch
				{
				}
			}
			return true;
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0003A010 File Offset: 0x00038210
		private bool Mount(string directory)
		{
			object obj = this.ReadJsonFile(Path.Combine(directory, "files.json"));
			if (obj == null)
			{
				Debug.Log("Missing json file, path is no good", new object[0]);
				return false;
			}
			ArrayList arrayList = Dot.Array("packs", obj, null);
			if (arrayList == null)
			{
				Debug.Log("Missing packs entry, path is no good");
				return false;
			}
			foreach (object obj2 in arrayList)
			{
				string text = (string)obj2;
				Loader.OverridePath(text, "file://" + Path.Combine(directory, text + Path.DirectorySeparatorChar));
			}
			Assets.AddDlcPacks((string[])arrayList.ToArray(typeof(string)));
			this.IsMounted = true;
			return true;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0003A0FC File Offset: 0x000382FC
		private IEnumerator Extract(string directory, string localPath)
		{
			Debug.Log("extracting " + localPath + " to " + directory, new object[0]);
			bool result = true;
			ThreadPool.AsyncTask async = ObbManager._pool.Queue(delegate(object obj)
			{
				try
				{
					this.DeleteFolder(directory);
					ArrayList arrayList = new ArrayList();
					FileStream fileStream = new FileStream(localPath, FileMode.Open, FileAccess.Read);
					GZipStream gzipStream = new GZipStream(fileStream, CompressionMode.Decompress);
					TarReader tarReader = new TarReader(gzipStream);
					while (tarReader.MoveNext(false))
					{
						ITarHeader fileInfo = tarReader.FileInfo;
						string text = Path.Combine(directory, fileInfo.FileName);
						string fileName = Path.GetFileName(text);
						string text2 = text.Remove(text.Length - fileName.Length);
						Directory.CreateDirectory(text2);
						Debug.Log("extracting " + fileName, new object[0]);
						using (FileStream fileStream2 = new FileStream(text, FileMode.Create, FileAccess.Write))
						{
							tarReader.Read(fileStream2);
						}
						arrayList.Add(new object[] { fileInfo.FileName, fileInfo.SizeInBytes });
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("extraction failed " + ex);
					result = false;
				}
			}, null);
			while (!async.done)
			{
				yield return 1;
			}
			if (!result)
			{
				Debug.Log("Failed to extract");
				this.Error = "ID_SPARX_CONTENT_FAILED_EXTRACT";
				this.DeleteFolder(directory);
			}
			yield break;
		}

		// Token: 0x040007B5 RID: 1973
		private static ThreadPool _pool = new ThreadPool(1);
	}
}
