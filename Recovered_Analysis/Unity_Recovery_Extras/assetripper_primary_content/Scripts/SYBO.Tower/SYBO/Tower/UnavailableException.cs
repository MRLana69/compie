using System;

namespace SYBO.Tower;

public class UnavailableException : TowerException
{
	public UnavailableException(string message)
		: base(null)
	{
	}

	public UnavailableException(string message, Exception inner)
		: base(null)
	{
	}
}
