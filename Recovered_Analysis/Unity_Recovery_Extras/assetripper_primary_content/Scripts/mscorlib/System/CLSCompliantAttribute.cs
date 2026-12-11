namespace System;

[Serializable]
public sealed class CLSCompliantAttribute : Attribute
{
	private bool m_compliant;

	public CLSCompliantAttribute(bool isCompliant)
	{
	}
}
