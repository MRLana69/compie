using System;

public class Variable<T> where T : IComparable
{
	public delegate void OnChangeDelegate(T value);

	private T value;

	public OnChangeDelegate OnChange;

	public T Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Variable(T initialValue)
	{
	}

	public void FireOnChange()
	{
	}

	private void NotifyOnChange()
	{
	}
}
