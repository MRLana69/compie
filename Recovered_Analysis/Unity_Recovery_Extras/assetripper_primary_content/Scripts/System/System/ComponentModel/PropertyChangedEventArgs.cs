namespace System.ComponentModel;

public class PropertyChangedEventArgs : EventArgs
{
	private readonly string propertyName;

	public PropertyChangedEventArgs(string propertyName)
	{
	}
}
