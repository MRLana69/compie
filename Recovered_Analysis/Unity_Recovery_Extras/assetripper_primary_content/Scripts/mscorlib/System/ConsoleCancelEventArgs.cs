namespace System;

[Serializable]
public sealed class ConsoleCancelEventArgs : EventArgs
{
	private ConsoleSpecialKey _type;

	private bool _cancel;

	public bool Cancel => false;

	internal ConsoleCancelEventArgs(ConsoleSpecialKey type)
	{
	}

	internal ConsoleCancelEventArgs()
	{
	}
}
