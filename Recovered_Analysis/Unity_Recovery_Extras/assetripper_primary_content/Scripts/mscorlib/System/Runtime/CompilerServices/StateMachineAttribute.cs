namespace System.Runtime.CompilerServices;

[Serializable]
public class StateMachineAttribute : Attribute
{
	private Type StateMachineType { set; }

	public StateMachineAttribute(Type stateMachineType)
	{
	}
}
