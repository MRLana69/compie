using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class PersistentStorageBuilder : IStorageBuilder
{
	public string Workspace;

	public IAuthStorage Build(Log logger)
	{
		return null;
	}
}
