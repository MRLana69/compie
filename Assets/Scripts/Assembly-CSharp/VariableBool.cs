using System.Collections.Generic;

public class VariableBool
{
	public delegate void OnChangeDelegate(bool value);

	private bool value;

	public OnChangeDelegate OnChange;

	private HashSet<object> objects;

	public bool Value => false;

	public void FireOnChange()
	{
	}

	private void NotifyOnChange()
	{
	}

	public void Add(object o)
	{
	}

	public void Remove(object o)
	{
	}

	public void Clear()
	{
	}

	private void UpdateValue()
	{
	}
}
