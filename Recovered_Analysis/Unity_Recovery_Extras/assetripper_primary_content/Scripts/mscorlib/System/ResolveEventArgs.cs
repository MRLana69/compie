using System.Reflection;

namespace System;

public class ResolveEventArgs : EventArgs
{
	private string m_Name;

	private Assembly m_Requesting;

	public ResolveEventArgs(string name)
	{
	}

	public ResolveEventArgs(string name, Assembly requestingAssembly)
	{
	}
}
