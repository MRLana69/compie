using System;

namespace SYBO.Tower;

public class TowerException : Exception
{
	public TowerException(string message)
	{
	}

	public TowerException(string message, Exception inner)
	{
	}
}
