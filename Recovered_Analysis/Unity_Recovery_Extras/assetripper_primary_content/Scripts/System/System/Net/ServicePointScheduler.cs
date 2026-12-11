using System.Collections.Generic;
using System.Threading.Tasks;

namespace System.Net;

internal class ServicePointScheduler
{
	private class ConnectionGroup
	{
		private readonly string Name;

		private static int nextId;

		public readonly int ID;

		private LinkedList<WebConnection> connections;

		private LinkedList<WebOperation> queue;

		public ServicePointScheduler Scheduler { get; }

		public ConnectionGroup(ServicePointScheduler scheduler, string name)
		{
		}

		public bool IsEmpty()
		{
			return false;
		}

		public void RemoveConnection(WebConnection connection)
		{
		}

		public void Cleanup()
		{
		}

		public void Close()
		{
		}

		public void EnqueueOperation(WebOperation operation)
		{
		}

		public WebOperation GetNextOperation()
		{
			return null;
		}

		public WebConnection FindIdleConnection(WebOperation operation)
		{
			return null;
		}

		public (WebConnection, bool) CreateOrReuseConnection(WebOperation operation, bool force)
		{
			return default;
		}
	}

	private class AsyncManualResetEvent
	{
		private TaskCompletionSource<bool> m_tcs;

		public Task<bool> WaitAsync(int millisecondTimeout)
		{
			return null;
		}

		public void Set()
		{
		}

		public void Reset()
		{
		}

		public AsyncManualResetEvent(bool state)
		{
		}
	}

	private int running;

	private int maxIdleTime;

	private AsyncManualResetEvent schedulerEvent;

	private ConnectionGroup defaultGroup;

	private Dictionary<string, ConnectionGroup> groups;

	private LinkedList<(ConnectionGroup, WebOperation)> operations;

	private LinkedList<(ConnectionGroup, WebConnection, Task)> idleConnections;

	private int currentConnections;

	private int connectionLimit;

	private DateTime idleSince;

	private static int nextId;

	public readonly int ID;

	public ServicePoint ServicePoint { get; }

	public int MaxIdleTime => 0;

	public int ConnectionLimit => 0;

	public ServicePointScheduler(ServicePoint servicePoint, int connectionLimit, int maxIdleTime)
	{
	}

	public void Run()
	{
	}

	private void StartScheduler()
	{
	}

	private void Cleanup()
	{
	}

	private void RunSchedulerIteration()
	{
	}

	private bool OperationCompleted(ConnectionGroup group, WebOperation operation, Task<(bool, WebOperation)> task)
	{
		return false;
	}

	private void CloseIdleConnection(ConnectionGroup group, WebConnection connection)
	{
	}

	private bool SchedulerIteration(ConnectionGroup group)
	{
		return false;
	}

	private void RemoveOperation(WebOperation operation)
	{
	}

	private void RemoveIdleConnection(WebConnection connection)
	{
	}

	public void SendRequest(WebOperation operation, string groupName)
	{
	}

	public bool CloseConnectionGroup(string groupName)
	{
		return false;
	}

	private ConnectionGroup GetConnectionGroup(string name)
	{
		return null;
	}

	private void OnConnectionCreated(WebConnection connection)
	{
	}

	private void OnConnectionClosed(WebConnection connection)
	{
	}
}
