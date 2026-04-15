using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using EB.Collections;
using EB.Net;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x020001E5 RID: 485
	public class HttpEndPoint : EndPoint
	{
		// Token: 0x06000C67 RID: 3175 RVA: 0x0003C57C File Offset: 0x0003A77C
		public HttpEndPoint(string endPoint, EndPointOptions options)
			: base(endPoint, options)
		{
			if (options.Key != null)
			{
				this._hmac = Hmac.Sha1(options.Key);
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0000CB89 File Offset: 0x0000AD89
		public override void Dispose()
		{
			this.StopKeepAlive();
			base.Dispose();
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x0003C5D4 File Offset: 0x0003A7D4
		public override void StartKeepAlive()
		{
			this.StopKeepAlive();
			if (base.Options.KeepAlive && base.Options.KeepAliveInterval > 0 && !string.IsNullOrEmpty(base.Options.KeepAliveUrl))
			{
				this._interval = Coroutines.SetInterval(new Action(this.OnInterval), base.Options.KeepAliveInterval * 1000 / 4);
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x0000CB97 File Offset: 0x0000AD97
		public override void StopKeepAlive()
		{
			Coroutines.ClearInterval(this._interval);
			this._interval = null;
			this._lastActivity = -1;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003C654 File Offset: 0x0003A854
		private void OnInterval()
		{
			if (this._lastActivity > 0 && Time.Now - this._lastActivity > base.Options.KeepAliveInterval)
			{
				Request request = this.Post(base.Options.KeepAliveUrl);
				this.Service(request, delegate(Response r)
				{
					if (!r.sucessful && r.fatal)
					{
						Hub.Instance.FatalError(r.localizedError);
					}
				});
			}
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x0000CBB2 File Offset: 0x0000ADB2
		public override void AddData(string name, string value)
		{
			this._data[name] = value;
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x0003C6C8 File Offset: 0x0003A8C8
		public override string GetData(string key)
		{
			object obj = this._data[key];
			if (obj != null)
			{
				return obj.ToString();
			}
			return string.Empty;
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x0003C6F4 File Offset: 0x0003A8F4
		private Request Prepare(Request r)
		{
			foreach (object obj in this._data)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				r.AddQuery(dictionaryEntry.Key.ToString(), dictionaryEntry.Value);
			}
			return r;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x0003C76C File Offset: 0x0003A96C
		public override int Service(Request request, Action<Response> callback)
		{
			request.userData = callback;
			request.id = this._nextId++;
			this._queue.Enqueue(request);
			this.ServiceNext();
			return request.id;
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x0000CBC1 File Offset: 0x0000ADC1
		public override bool IsDone(int requestId)
		{
			return this._doneId >= requestId;
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0003C7B0 File Offset: 0x0003A9B0
		private void ServiceNext()
		{
			if (this._current != null)
			{
				return;
			}
			if (this._queue.Count > 0)
			{
				this._current = this._queue.Dequeue();
				this.Prepare(this._current);
				Coroutines.Run(this.Fetch(this._current));
			}
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x0003C80C File Offset: 0x0003AA0C
		private string Sign(Request r, string method, string data)
		{
			if (base.Options.Key != null)
			{
				StringBuilder stringBuilder = new StringBuilder(2048);
				stringBuilder.Append(method);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.Host);
				stringBuilder.Append("\n");
				stringBuilder.Append(r.uri.Path);
				stringBuilder.Append("\n");
				stringBuilder.Append(data);
				stringBuilder.Append("\n");
				byte[] array = this._hmac.Hash(Encoding.GetBytes(stringBuilder.ToString()));
				return Encoding.ToBase64String(array);
			}
			return string.Empty;
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x0003C8C0 File Offset: 0x0003AAC0
		private WebRequest Generate(Request r, int retry)
		{
			if (Time.Valid)
			{
				r.AddQuery("ts", Time.Now);
			}
			if (retry > 0)
			{
				r.AddQuery("retry", retry);
			}
			WebRequest webRequest;
			if (r.isPost)
			{
				string text = JSON.Stringify(r.data);
				byte[] bytes = Encoding.GetBytes(text);
				string text2 = this.Sign(r, "POST", text);
				r.AddQuery("sig", text2);
				Hashtable hashtable = new Hashtable();
				hashtable["Content-Type"] = "application/json";
				Debug.Log("Post: " + r.url + "\n" + text, new object[0]);
				webRequest = new WebRequest(r.url, bytes, hashtable);
			}
			else
			{
				r.query.Remove("sig");
				string text3 = this.Sign(r, "GET", QueryString.StringifySorted(r.query));
				r.AddQuery("sig", text3);
				Debug.Log("Get: " + r.url, new object[0]);
				webRequest = new WebRequest(r.url);
			}
			webRequest.OnDataCallback = r.dataCallback;
			webRequest.OnHeaders = r.headersCallback;
			webRequest.Start();
			return webRequest;
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0003CA08 File Offset: 0x0003AC08
		private IEnumerator Fetch(Request req)
		{
			Response res = new Response(req);
			int kNumRetries = req.numRetries;
			for (int i = 0; i <= kNumRetries; i++)
			{
				if (!base.HasInternetConnectivity)
				{
					Debug.Log("No internet connectivity", new object[0]);
					res.error = "ID_SPARX_ERROR_NOT_CONNECTED";
					res.fatal = true;
					break;
				}
				if (i > 1)
				{
					yield return new WaitForSeconds(Mathf.Pow(2f, (float)i));
				}
				if (SafeValue.Breach || Memory.Breach)
				{
					res.fatal = true;
					res.error = "ID_SPARX_ERROR_UNKNOWN";
					break;
				}
				WebRequest www = this.Generate(req, i);
				while (!www.isDone)
				{
					yield return 1;
				}
				res.timeTaken = www.responseTime;
				if (string.IsNullOrEmpty(www.error) && req.dataCallback != null)
				{
					res.sucessful = true;
					res.fatal = false;
					res.sessionError = false;
					break;
				}
				if (string.IsNullOrEmpty(www.error) && !string.IsNullOrEmpty(www.text))
				{
					res.text = www.text ?? string.Empty;
					Debug.Log("Result: " + res.text, new object[0]);
					res.result = null;
					res.error = null;
					try
					{
						object obj = JSON.Parse(www.text);
						if (obj == null)
						{
							res.error = "Failed to decode json: " + www.text;
						}
						else if (obj is Hashtable)
						{
							Hashtable response = obj as Hashtable;
							res.result = response["result"];
							res.error = response["err"];
							Time.Now = Dot.Integer("ts", response, Time.Now);
							this._lastActivity = Time.Now;
						}
						else
						{
							res.error = "Obj is " + obj.ToString();
						}
					}
					catch (Exception ex2)
					{
						Exception ex = ex2;
						Debug.LogWarning("failed to decode www " + ex, new object[0]);
						res.error = ex;
					}
					if (res.result != null)
					{
						if (res.result is Hashtable)
						{
							res.hashtable = (Hashtable)res.result;
						}
						else if (res.result is ArrayList)
						{
							res.arrayList = (ArrayList)res.result;
						}
						else if (res.result is double)
						{
							res.number = (double)res.result;
						}
						else if (res.result is string)
						{
							res.str = (string)res.result;
						}
					}
					if (res.error == null)
					{
						res.sucessful = true;
						res.fatal = false;
						res.sessionError = false;
						break;
					}
					res.fatal = Dot.Bool("fatal", res.hashtable, true);
					res.sessionError = Dot.Bool("invalid_session", res.hashtable, false);
					if (!Dot.Bool("retry", res.hashtable, true))
					{
						Debug.LogWarning("skipping retry", new object[0]);
						break;
					}
				}
				else
				{
					if (www.statusCode != 0)
					{
						this.PrintError(req, www);
					}
					res.error = www.error ?? "unknown";
					res.fatal = true;
					if (www.statusCode >= 400 && www.statusCode <= 499)
					{
						break;
					}
				}
			}
			this.OnComplete(res);
			yield break;
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0003CA34 File Offset: 0x0003AC34
		private void PrintError(Request r, WebRequest www)
		{
			Debug.LogError(string.Concat(new object[]
			{
				"Url: ",
				r.url,
				" Error: ",
				www.error ?? "null",
				" Status: ",
				www.statusCode
			}), new object[0]);
			if (www.responseHeaders != null && www.responseHeaders.Count > 0)
			{
				foreach (KeyValuePair<string, string> keyValuePair in www.responseHeaders)
				{
					Debug.LogError("Error Header: {0}:{1}", new object[]
					{
						keyValuePair.Key ?? string.Empty,
						keyValuePair.Value ?? string.Empty
					});
				}
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x0003CB40 File Offset: 0x0003AD40
		private void OnComplete(Response result)
		{
			Request request = result.request;
			if (this._current != result.request)
			{
				Debug.LogError("Something went seriously wrong in the service queue", new object[0]);
			}
			if (request.userData != null && request.userData is Action<Response>)
			{
				Action<Response> action = (Action<Response>)request.userData;
				action(result);
			}
			this._doneId = this._current.id;
			this._current = null;
			this.ServiceNext();
		}

		// Token: 0x0400084D RID: 2125
		private const string SessionKey = "stoken";

		// Token: 0x0400084E RID: 2126
		private EB.Collections.Queue<Request> _queue = new EB.Collections.Queue<Request>();

		// Token: 0x0400084F RID: 2127
		private Hashtable _data = new Hashtable();

		// Token: 0x04000850 RID: 2128
		private Request _current;

		// Token: 0x04000851 RID: 2129
		private int _nextId = 1;

		// Token: 0x04000852 RID: 2130
		private int _doneId;

		// Token: 0x04000853 RID: 2131
		private object _interval;

		// Token: 0x04000854 RID: 2132
		private int _lastActivity = -1;

		// Token: 0x04000855 RID: 2133
		private Hmac _hmac;
	}
}
