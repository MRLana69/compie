using System.Collections.Generic;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.IO;

internal class FileSystemEnumerableIterator<TSource> : Iterator<TSource>
{
	private SearchResultHandler<TSource> _resultHandler;

	private List<Directory.SearchData> searchStack;

	private Directory.SearchData searchData;

	private string searchCriteria;

	private SafeFindHandle _hnd;

	private bool needsParentPathDiscoveryDemand;

	private bool empty;

	private string userPath;

	private SearchOption searchOption;

	private string fullPath;

	private string normalizedSearchPath;

	private bool _checkHost;

	internal FileSystemEnumerableIterator(string path, string originalUserPath, string searchPattern, SearchOption searchOption, SearchResultHandler<TSource> resultHandler, bool checkHost)
	{
	}

	private void CommonInit()
	{
	}

	private FileSystemEnumerableIterator(string fullPath, string normalizedSearchPath, string searchCriteria, string userPath, SearchOption searchOption, SearchResultHandler<TSource> resultHandler, bool checkHost)
	{
	}

	protected override Iterator<TSource> Clone()
	{
		return null;
	}

	protected override void Dispose(bool disposing)
	{
	}

	public override bool MoveNext()
	{
		return false;
	}

	private SearchResult CreateSearchResult(Directory.SearchData localSearchData, Win32Native.WIN32_FIND_DATA findData)
	{
		return null;
	}

	private void HandleError(int hr, string path)
	{
	}

	private void AddSearchableDirsToStack(Directory.SearchData localSearchData)
	{
	}

	internal void DoDemand(string fullPathToDemand)
	{
	}

	private static string NormalizeSearchPattern(string searchPattern)
	{
		return null;
	}

	private static string GetNormalizedSearchCriteria(string fullSearchString, string fullPathMod)
	{
		return null;
	}

	private static string GetFullSearchString(string fullPath, string searchPattern)
	{
		return null;
	}
}
