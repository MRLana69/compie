using System;
using System.Collections.Generic;
using System.Threading;

namespace SYBO.Components.Logging
{
	public class ThreadedAlternatingReadWriteQueue<T>
	{
		public class ThreadedAlternateReadWriteQueueException : Exception
		{
			public ThreadedAlternateReadWriteQueueException(string message)
			{
			}
		}

		private object _lockObject;

		private Queue<T> _readQueue;

		private Queue<T> _writeQueue;

		private Thread _readThread;

		public int ReadQueueCount => 0;

		public void SetReadThread(Thread thread)
		{
		}

		public void SwapQueues()
		{
		}

		public void Enqueue(T item)
		{
		}

		public T Dequeue()
		{
			return default;
		}

		public bool TryDequeue(out T item)
		{
			item = default;
			return false;
		}
	}
}
