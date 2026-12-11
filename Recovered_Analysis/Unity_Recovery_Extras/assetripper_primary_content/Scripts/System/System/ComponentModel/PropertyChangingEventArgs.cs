namespace System.ComponentModel;

public class PropertyChangingEventArgs : EventArgs
{
	private readonly string propertyName;

	public PropertyChangingEventArgs(string propertyName)
	{
	}
}
