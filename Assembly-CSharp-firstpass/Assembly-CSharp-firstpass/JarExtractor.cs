using System;
using System.Collections;
using System.IO;
using EB;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class JarExtractor
{
	// Token: 0x17000023 RID: 35
	// (get) Token: 0x06000193 RID: 403 RVA: 0x00005FED File Offset: 0x000041ED
	public static bool IsValid
	{
		get
		{
			if (JarExtractor.DetectAndroidJNI == null)
			{
				JarExtractor.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return JarExtractor.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000601C File Offset: 0x0000421C
	private static int GenerateJarLoadID(string jarPath, string filePath)
	{
		return Hash.StringHash(jarPath + ":" + filePath);
	}

	// Token: 0x06000195 RID: 405 RVA: 0x00018F20 File Offset: 0x00017120
	public static IEnumerator SyncLoadFromJar(string jarPath, string filePath, long fileSize, string outputPath, int expectedHash, global::EB.Action<bool> callback)
	{
		bool success = false;
		if (JarExtractor.IsValid)
		{
			long currentOutputSize = 0L;
			try
			{
				currentOutputSize = new FileInfo(outputPath).Length;
			}
			catch
			{
				currentOutputSize = 0L;
			}
			global::UnityEngine.Debug.Log(string.Format("SyncLoadFromJar JarSize:{0} OutputSize:{1}", fileSize, currentOutputSize));
			string hashfilePath = Path.Combine(Application.persistentDataPath, Path.GetFileName(filePath + ".hash"));
			FileInfo hashfileInfo = new FileInfo(hashfilePath);
			bool shouldExtract = false;
			if (hashfileInfo.Exists)
			{
				int readHash = JarExtractor.ReadHashData(hashfileInfo);
				shouldExtract = readHash != expectedHash;
				global::EB.Debug.Log(string.Concat(new object[]
				{
					"expectedHash: ",
					expectedHash,
					", got ",
					readHash,
					", ",
					(!shouldExtract) ? "match" : "mismatch"
				}), new object[0]);
			}
			else
			{
				shouldExtract = true;
				global::EB.Debug.Log("no hash information found", new object[0]);
			}
			if (shouldExtract)
			{
				AndroidJavaObject jarExtractionJNI = new AndroidJavaObject("com.explodingbarrel.android.JarExtraction", new object[] { jarPath, filePath, outputPath });
				if (jarExtractionJNI != null)
				{
					success = jarExtractionJNI.Call<bool>("StartExtractFromJar", new object[0]);
					if (success)
					{
						bool complete = false;
						do
						{
							yield return 1;
							complete = jarExtractionJNI.Call<bool>("StepExtractFromJar", new object[] { 51200 });
						}
						while (!complete);
						jarExtractionJNI.Call("CompleteExtractFromJar", new object[0]);
						global::EB.Debug.Log("writing hash information for " + filePath + " => " + hashfilePath, new object[0]);
						JarExtractor.WriteHashData(hashfileInfo, expectedHash);
					}
				}
			}
			else
			{
				success = true;
			}
		}
		callback(success);
		yield break;
	}

	// Token: 0x06000196 RID: 406 RVA: 0x00018F8C File Offset: 0x0001718C
	private static void WriteHashData(FileInfo fi, int hash)
	{
		try
		{
			fi.Delete();
			StreamWriter streamWriter = new StreamWriter(fi.Create());
			streamWriter.Write(hash);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("WriteHashData caught an exception, skipping write: " + ex.Message, new object[0]);
		}
	}

	// Token: 0x06000197 RID: 407 RVA: 0x00018FF0 File Offset: 0x000171F0
	private static int ReadHashData(FileInfo fi)
	{
		int num = 0;
		try
		{
			StreamReader streamReader = new StreamReader(fi.OpenRead());
			string text = streamReader.ReadToEnd();
			int.TryParse(text, out num);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("ReadHashData caught an exception, skipping read: " + ex.Message, new object[0]);
		}
		return num;
	}

	// Token: 0x0400011E RID: 286
	private static AndroidJavaClass DetectAndroidJNI;
}
