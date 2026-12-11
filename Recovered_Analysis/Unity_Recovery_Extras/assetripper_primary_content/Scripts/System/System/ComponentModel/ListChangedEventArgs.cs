namespace System.ComponentModel;

public class ListChangedEventArgs : EventArgs
{
	private ListChangedType listChangedType;

	private int newIndex;

	private int oldIndex;

	private PropertyDescriptor propDesc;

	public ListChangedType ListChangedType => ListChangedType.Reset;

	public int NewIndex => 0;

	public int OldIndex => 0;

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex)
	{
	}

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc)
	{
	}

	public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc)
	{
	}

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex)
	{
	}
}
