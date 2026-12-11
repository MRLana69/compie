namespace System.ComponentModel;

public sealed class EventHandlerList
{
	private sealed class ListEntry
	{
		internal ListEntry next;

		internal object key;

		internal Delegate handler;
	}

	private ListEntry head;

	private Component parent;

	// C# has no syntax for parameterized property 'Item'.
	public Delegate get_Item(object key)
	{
		return null;
	}

	private ListEntry Find(object key)
	{
		return null;
	}
}
