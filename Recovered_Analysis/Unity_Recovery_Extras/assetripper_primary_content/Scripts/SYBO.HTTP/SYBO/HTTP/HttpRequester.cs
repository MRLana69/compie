using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.HTTP;

public class HttpRequester : IHttpRequester
{
	public class Configuration
	{
		public static readonly TimeSpan DefaultTimeout;

		public static readonly int DefaultConcurrency;

		public TimeSpan Timeout;

		public int Concurrency;

		public static Configuration Default => null;
	}

	private readonly Log _log;

	private readonly HttpClient _client;

	private readonly TimeSpan _timeout;

	private readonly SemaphoreSlim _semaphore;

	public HttpRequester(Log logger)
	{
	}

	public HttpRequester(Log logger, HttpClient client)
	{
	}

	public HttpRequester(Log logger, HttpClient client, Configuration config)
	{
	}

	~HttpRequester()
	{
	}

	public Task<HttpResponseMessage> Request(HttpRequestMessage request, CancellationToken ct)
	{
		return null;
	}
}
