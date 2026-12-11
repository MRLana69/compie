namespace System.Runtime.CompilerServices;

[Serializable]
public class CompilationRelaxationsAttribute : Attribute
{
	private int m_relaxations;

	public int CompilationRelaxations => 0;

	public CompilationRelaxationsAttribute(int relaxations)
	{
	}

	public CompilationRelaxationsAttribute(CompilationRelaxations relaxations)
	{
	}
}
