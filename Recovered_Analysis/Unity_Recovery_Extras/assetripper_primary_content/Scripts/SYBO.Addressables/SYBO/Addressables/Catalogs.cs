using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Addressables;

public static class Catalogs
{
	public enum CatalogUpdateStatus
	{
		None = 0,
		ExpiredData = 1,
		ContentTag = 2,
		NewBuild = 3,
		LocalBuild = 4
	}

	public static Task<CatalogUpdateStatus> GetCatalogUpdateStatus(string buildId, string contentTag, CancellationToken ctx, Log log = null)
	{
		return null;
	}

	public static Task Update(string buildId, string contentTag, CancellationToken ctx, Log log = null)
	{
		return null;
	}

	public static Task UpdateStoredContentTag(Log log, string buildId, string contentTag, CancellationToken ctx)
	{
		return null;
	}

	public static void DeleteCache(Log log = null)
	{
	}
}
