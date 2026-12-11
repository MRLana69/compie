using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public class NullBackendBuilder : IBackendBuilder
{
	public IAuthBackend Build(Log logger, IAuthClock clock)
	{
		return null;
	}
}
