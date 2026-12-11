using System;
using System.IO;

namespace SYBO.Tower;

public class GamedataObject : IDisposable
{
	public GamedataObjectIdentifier Identifier;

	public Stream Stream;

	public void Dispose()
	{
	}
}
