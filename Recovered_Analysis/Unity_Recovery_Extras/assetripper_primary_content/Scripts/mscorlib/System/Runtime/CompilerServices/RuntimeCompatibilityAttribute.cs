namespace System.Runtime.CompilerServices;

[Serializable]
public sealed class RuntimeCompatibilityAttribute : Attribute
{
	private bool m_wrapNonExceptionThrows;

	public bool WrapNonExceptionThrows
	{
		set
		{
		}
	}
}
