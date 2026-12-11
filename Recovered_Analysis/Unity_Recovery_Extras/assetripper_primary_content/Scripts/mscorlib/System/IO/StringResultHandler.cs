namespace System.IO;

internal class StringResultHandler : SearchResultHandler<string>
{
	private bool _includeFiles;

	private bool _includeDirs;

	internal StringResultHandler(bool includeFiles, bool includeDirs)
	{
	}

	internal override bool IsResultIncluded(SearchResult result)
	{
		return false;
	}

	internal override string CreateObject(SearchResult result)
	{
		return null;
	}
}
