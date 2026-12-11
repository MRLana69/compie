namespace System.ComponentModel;

[DesignerCategory]
public class Component : MarshalByRefObject
{
	private static readonly object EventDisposed;

	protected virtual bool CanRaiseEvents => false;

	internal bool CanRaiseEventsInternal => false;
}
