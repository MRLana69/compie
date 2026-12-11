using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace System.Text.RegularExpressions;

[Serializable]
public class Regex : ISerializable
{
	protected internal string pattern;

	protected internal RegexRunnerFactory factory;

	protected internal RegexOptions roptions;

	[NonSerialized]
	private static readonly TimeSpan MaximumMatchTimeout;

	[NonSerialized]
	public static readonly TimeSpan InfiniteMatchTimeout;

	[OptionalField]
	protected internal TimeSpan internalMatchTimeout;

	private const string DefaultMatchTimeout_ConfigKeyName = "REGEX_DEFAULT_MATCH_TIMEOUT";

	[NonSerialized]
	internal static readonly TimeSpan FallbackDefaultMatchTimeout;

	[NonSerialized]
	internal static readonly TimeSpan DefaultMatchTimeout;

	protected internal Hashtable caps;

	protected internal Hashtable capnames;

	protected internal string[] capslist;

	protected internal int capsize;

	internal ExclusiveReference runnerref;

	internal SharedReference replref;

	internal RegexCode code;

	internal bool refsInitialized;

	internal static LinkedList<CachedCodeEntry> livecode;

	internal static int cacheSize;

	internal const int MaxOptionShift = 10;

	public RegexOptions Options => RegexOptions.None;

	public TimeSpan MatchTimeout => default;

	public bool RightToLeft => false;

	protected Regex()
	{
	}

	public Regex(string pattern)
	{
	}

	public Regex(string pattern, RegexOptions options)
	{
	}

	private Regex(string pattern, RegexOptions options, TimeSpan matchTimeout, bool useCache)
	{
	}

	protected Regex(SerializationInfo info, StreamingContext context)
	{
	}

	void ISerializable.GetObjectData(SerializationInfo si, StreamingContext context)
	{
	}

	protected internal static void ValidateMatchTimeout(TimeSpan matchTimeout)
	{
	}

	private static TimeSpan InitDefaultMatchTimeout()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public string GroupNameFromNumber(int i)
	{
		return null;
	}

	public int GroupNumberFromName(string name)
	{
		return 0;
	}

	public static bool IsMatch(string input, string pattern)
	{
		return false;
	}

	public static bool IsMatch(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
	{
		return false;
	}

	public bool IsMatch(string input)
	{
		return false;
	}

	public bool IsMatch(string input, int startat)
	{
		return false;
	}

	public static Match Match(string input, string pattern)
	{
		return null;
	}

	public static Match Match(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
	{
		return null;
	}

	public Match Match(string input)
	{
		return null;
	}

	public Match Match(string input, int startat)
	{
		return null;
	}

	public static MatchCollection Matches(string input, string pattern)
	{
		return null;
	}

	public static MatchCollection Matches(string input, string pattern, RegexOptions options, TimeSpan matchTimeout)
	{
		return null;
	}

	public MatchCollection Matches(string input)
	{
		return null;
	}

	public MatchCollection Matches(string input, int startat)
	{
		return null;
	}

	public static string Replace(string input, string pattern, string replacement)
	{
		return null;
	}

	public static string Replace(string input, string pattern, string replacement, RegexOptions options, TimeSpan matchTimeout)
	{
		return null;
	}

	public string Replace(string input, string replacement)
	{
		return null;
	}

	public string Replace(string input, string replacement, int count, int startat)
	{
		return null;
	}

	public static string Replace(string input, string pattern, MatchEvaluator evaluator)
	{
		return null;
	}

	public static string Replace(string input, string pattern, MatchEvaluator evaluator, RegexOptions options, TimeSpan matchTimeout)
	{
		return null;
	}

	public string Replace(string input, MatchEvaluator evaluator)
	{
		return null;
	}

	public string Replace(string input, MatchEvaluator evaluator, int count, int startat)
	{
		return null;
	}

	protected void InitializeReferences()
	{
	}

	internal Match Run(bool quick, int prevlen, string input, int beginning, int length, int startat)
	{
		return null;
	}

	private static CachedCodeEntry LookupCachedAndUpdate(string key)
	{
		return null;
	}

	private CachedCodeEntry CacheCode(string key)
	{
		return null;
	}

	protected bool UseOptionR()
	{
		return false;
	}

	internal bool UseOptionInvariant()
	{
		return false;
	}
}
