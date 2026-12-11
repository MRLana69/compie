using System;
using System.Diagnostics;

namespace SYBO.Network.Connection;

internal class ServerTimeHelper
{
	private readonly object _syncLock;

	private DateTime _onlineServerTime;

	private Stopwatch _stopwatch;

	public bool HasFetchedServerTime => false;

	public DateTime ServerTime => default;

	public void UpdateServerTime(DateTimeOffset? dateTimeOffset)
	{
	}

	public void OnShutdown()
	{
	}
}
