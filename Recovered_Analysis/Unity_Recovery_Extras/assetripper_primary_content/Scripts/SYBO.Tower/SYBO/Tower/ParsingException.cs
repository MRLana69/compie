using System;

namespace SYBO.Tower;

public class ParsingException : TowerException
{
	public ParsingException(Exception inner)
		: base(null)
	{
	}
}
