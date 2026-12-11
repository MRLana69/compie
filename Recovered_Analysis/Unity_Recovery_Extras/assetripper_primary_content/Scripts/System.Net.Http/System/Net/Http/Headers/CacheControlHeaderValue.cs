using System.Collections.Generic;

namespace System.Net.Http.Headers;

public class CacheControlHeaderValue : ICloneable
{
	private List<NameValueHeaderValue> extensions;

	private List<string> no_cache_headers;

	private List<string> private_headers;

	public ICollection<NameValueHeaderValue> Extensions => null;

	public TimeSpan? MaxAge { get; set; }

	public bool MaxStale { get; set; }

	public TimeSpan? MaxStaleLimit { get; set; }

	public TimeSpan? MinFresh { get; set; }

	public bool MustRevalidate { get; set; }

	public bool NoCache { get; set; }

	public ICollection<string> NoCacheHeaders => null;

	public bool NoStore { get; set; }

	public bool NoTransform { get; set; }

	public bool OnlyIfCached { get; set; }

	public bool Private { get; set; }

	public ICollection<string> PrivateHeaders => null;

	public bool ProxyRevalidate { get; set; }

	public bool Public { get; set; }

	public TimeSpan? SharedMaxAge { get; set; }

	object ICloneable.Clone()
	{
		return null;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool TryParse(string input, out CacheControlHeaderValue parsedValue)
	{
		parsedValue = null;
		return false;
	}

	public override string ToString()
	{
		return null;
	}
}
