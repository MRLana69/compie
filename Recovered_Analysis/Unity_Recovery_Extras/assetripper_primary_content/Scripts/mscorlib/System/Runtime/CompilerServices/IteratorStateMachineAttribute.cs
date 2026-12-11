namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class IteratorStateMachineAttribute : StateMachineAttribute
{
	public IteratorStateMachineAttribute(Type stateMachineType)
		: base(null)
	{
	}
}
