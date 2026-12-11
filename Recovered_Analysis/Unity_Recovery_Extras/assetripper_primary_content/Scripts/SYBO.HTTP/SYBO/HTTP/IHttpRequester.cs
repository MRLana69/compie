using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace SYBO.HTTP;

public interface IHttpRequester
{
	Task<HttpResponseMessage> Request(HttpRequestMessage request, CancellationToken ct);
}
