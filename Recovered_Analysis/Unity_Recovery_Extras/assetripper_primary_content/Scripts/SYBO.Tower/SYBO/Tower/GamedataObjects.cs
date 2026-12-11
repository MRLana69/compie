using System;

namespace SYBO.Tower;

public class GamedataObjects : IDisposable
{
	private readonly GamedataObject[] _objects;

	public int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	public GamedataObject get_Item(int key)
	{
		return null;
	}

	public GamedataObjects(GamedataObject[] objects)
	{
	}

	public void Dispose()
	{
	}
}
