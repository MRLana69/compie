using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class StaticStorageBuilder<T> : IStorageBuilder where T : IAuthStorage
{
	public T Storage;

	public StaticStorageBuilder(T storage)
	{
	}

	public IAuthStorage Build(Log logger)
	{
		return null;
	}
}
