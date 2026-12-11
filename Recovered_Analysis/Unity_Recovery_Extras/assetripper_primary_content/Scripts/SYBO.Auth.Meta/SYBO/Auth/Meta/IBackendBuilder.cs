using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public interface IBackendBuilder
{
	IAuthBackend Build(Log logger, IAuthClock clock);
}
