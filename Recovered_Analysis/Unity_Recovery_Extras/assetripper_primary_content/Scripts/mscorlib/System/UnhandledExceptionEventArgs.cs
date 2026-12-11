namespace System;

[Serializable]
public class UnhandledExceptionEventArgs : EventArgs
{
	private object _Exception;

	private bool _IsTerminating;

	public object ExceptionObject => null;

	public bool IsTerminating => false;

	public UnhandledExceptionEventArgs(object exception, bool isTerminating)
	{
	}
}
