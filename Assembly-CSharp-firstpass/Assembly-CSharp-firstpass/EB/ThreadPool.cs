using System;
using System.Collections.Generic;
using System.Threading;

namespace EB
{
	// Token: 0x020000A9 RID: 169
	public class ThreadPool
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0000851A File Offset: 0x0000671A
		public ThreadPool(int maxThreads)
		{
			this._maxThreads = maxThreads;
			this._queue = new Queue<ThreadPool.AsyncTask>(16);
			this._event = new AutoResetEvent(false);
			this.Start();
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x00025A74 File Offset: 0x00023C74
		public ThreadPool.AsyncTask Queue(Action<object> action, object state)
		{
			ThreadPool.AsyncTask asyncTask = new ThreadPool.AsyncTask();
			asyncTask.action = action;
			asyncTask.state = state;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				this._queue.Enqueue(asyncTask);
			}
			this.Wakeup();
			return asyncTask;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00008548 File Offset: 0x00006748
		public void Wait()
		{
			while (this.JoinForOne())
			{
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00025AD4 File Offset: 0x00023CD4
		private bool JoinForOne()
		{
			ThreadPool.AsyncTask asyncTask = null;
			Queue<ThreadPool.AsyncTask> queue = this._queue;
			lock (queue)
			{
				if (this._queue.Count > 0)
				{
					asyncTask = this._queue.Dequeue();
				}
			}
			if (asyncTask == null)
			{
				return false;
			}
			try
			{
				asyncTask.action(asyncTask.state);
			}
			catch (Exception ex)
			{
				asyncTask.exception = ex;
			}
			asyncTask.done = true;
			return true;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00025B68 File Offset: 0x00023D68
		private void _Thread()
		{
			try
			{
				Thread.CurrentThread.Name = "threadpool";
			}
			catch
			{
			}
			while (this._running)
			{
				if (!this.JoinForOne())
				{
					this._event.WaitOne();
				}
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00025BC8 File Offset: 0x00023DC8
		private void Start()
		{
			if (!this._running)
			{
				this._running = true;
				for (int i = 0; i < this._maxThreads; i++)
				{
					Thread thread = new Thread(new ThreadStart(this._Thread), 262144);
					thread.Start();
				}
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00025C1C File Offset: 0x00023E1C
		private void Wakeup()
		{
			try
			{
				this._event.Set();
			}
			catch
			{
			}
		}

		// Token: 0x0400036E RID: 878
		private readonly int _maxThreads;

		// Token: 0x0400036F RID: 879
		private Queue<ThreadPool.AsyncTask> _queue;

		// Token: 0x04000370 RID: 880
		private AutoResetEvent _event;

		// Token: 0x04000371 RID: 881
		private bool _running;

		// Token: 0x020000AA RID: 170
		public class AsyncTask
		{
			// Token: 0x04000372 RID: 882
			public Exception exception;

			// Token: 0x04000373 RID: 883
			public bool done;

			// Token: 0x04000374 RID: 884
			public Action<object> action;

			// Token: 0x04000375 RID: 885
			public object state;
		}
	}
}
