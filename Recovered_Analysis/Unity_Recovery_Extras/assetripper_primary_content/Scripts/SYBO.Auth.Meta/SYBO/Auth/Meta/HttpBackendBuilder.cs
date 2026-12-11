using System;
using SYBO.Core.Logging;
using SYBO.HTTP;

namespace SYBO.Auth.Meta;

public class HttpBackendBuilder : IBackendBuilder
{
	public Uri Endpoint;

	public string Version;

	public IHttpRequester Requester;

	[Obsolete]
	public TimeSpan Timeout;

	public HttpBackendBuilder(Uri endpoint, string version)
	{
	}

	public IAuthBackend Build(Log logger, IAuthClock clock)
	{
		return null;
	}
}
