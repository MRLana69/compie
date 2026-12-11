namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class AsyncStateMachineAttribute : StateMachineAttribute
{
	public AsyncStateMachineAttribute(Type stateMachineType)
		: base(null)
	{
	}
}
