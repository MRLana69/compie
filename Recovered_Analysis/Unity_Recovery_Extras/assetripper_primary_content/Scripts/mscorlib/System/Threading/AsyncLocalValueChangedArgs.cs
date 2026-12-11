namespace System.Threading;

public struct AsyncLocalValueChangedArgs<T>
{
	private T PreviousValue { set; }

	public T CurrentValue { get; private set; } = default;

	private bool ThreadContextChanged { set; }

	internal AsyncLocalValueChangedArgs(T previousValue, T currentValue, bool contextChanged)
	{
	}
}
