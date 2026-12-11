namespace System.Diagnostics;

[Serializable]
public sealed class ConditionalAttribute : Attribute
{
	private string m_conditionString;

	public ConditionalAttribute(string conditionString)
	{
	}
}
