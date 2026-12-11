using SYBO.Core.Logging;

namespace SYBO.Auth.Meta;

public interface IStorageBuilder
{
	IAuthStorage Build(Log logger);
}
