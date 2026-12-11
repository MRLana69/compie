using System.Reflection;

namespace System;

public class AssemblyLoadEventArgs : EventArgs
{
	private Assembly m_loadedAssembly;

	public AssemblyLoadEventArgs(Assembly loadedAssembly)
	{
	}
}
