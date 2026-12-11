using System.Collections;

namespace System.Net;

internal class HeaderInfoTable
{
	private static Hashtable HeaderHashTable;

	private static HeaderInfo UnknownHeaderInfo;

	private static HeaderParser SingleParser;

	private static HeaderParser MultiParser;

	// C# has no syntax for parameterized property 'Item'.
	internal HeaderInfo get_Item(string name)
	{
		return null;
	}

	private static string[] ParseSingleValue(string value)
	{
		return null;
	}

	private static string[] ParseMultiValue(string value)
	{
		return null;
	}

	static HeaderInfoTable()
	{
	}
}
