using System.IO;
using System.Threading;

namespace System.Net;

internal class FtpAsyncResult : IAsyncResult
{
	private FtpWebResponse response;

	private ManualResetEvent waitHandle;

	private Exception exception;

	private AsyncCallback callback;

	private Stream stream;

	private object state;

	private bool completed;

	private bool synch;

	private object locker;

	public object AsyncState => null;

	public WaitHandle AsyncWaitHandle => null;

	public bool CompletedSynchronously => false;

	public bool IsCompleted => false;

	internal bool GotException => false;

	internal Exception Exception => null;

	internal FtpWebResponse Response => null;

	internal Stream Stream
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public FtpAsyncResult(AsyncCallback callback, object state)
	{
	}

	internal bool WaitUntilComplete(int timeout, bool exitContext)
	{
		return false;
	}

	internal void SetCompleted(bool synch, Exception exc, FtpWebResponse response)
	{
	}

	internal void SetCompleted(bool synch, FtpWebResponse response)
	{
	}

	internal void SetCompleted(bool synch, Exception exc)
	{
	}

	internal void DoCallback()
	{
	}
}
