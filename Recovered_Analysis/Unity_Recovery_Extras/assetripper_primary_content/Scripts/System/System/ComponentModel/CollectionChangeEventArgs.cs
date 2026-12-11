namespace System.ComponentModel;

public class CollectionChangeEventArgs : EventArgs
{
	private CollectionChangeAction action;

	private object element;

	public virtual CollectionChangeAction Action => (CollectionChangeAction)0;

	public virtual object Element => null;

	public CollectionChangeEventArgs(CollectionChangeAction action, object element)
	{
	}
}
