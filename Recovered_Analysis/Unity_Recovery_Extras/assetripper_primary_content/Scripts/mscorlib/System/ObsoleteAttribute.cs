namespace System;

[Serializable]
public sealed class ObsoleteAttribute : Attribute
{
	private string _message;

	private bool _error;

	public string Message => null;

	public ObsoleteAttribute()
	{
	}

	public ObsoleteAttribute(string message)
	{
	}

	public ObsoleteAttribute(string message, bool error)
	{
	}
}
