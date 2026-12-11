using System.Runtime.CompilerServices;

namespace System.Net.Sockets;

public class SocketAsyncEventArgs : EventArgs, IDisposable
{
	private bool disposed;

	internal int in_progress;

	internal EndPoint remote_ep;

	internal Socket current_socket;

	[CompilerGenerated]
	private EventHandler<SocketAsyncEventArgs> Completed;

	public Socket AcceptSocket { get; set; }

	internal int BytesTransferred { set; }

	public SocketError SocketError { set; }

	private void Dispose(bool disposing)
	{
	}

	public void Dispose()
	{
	}

	internal void Complete()
	{
	}

	protected virtual void OnCompleted(SocketAsyncEventArgs e)
	{
	}
}
