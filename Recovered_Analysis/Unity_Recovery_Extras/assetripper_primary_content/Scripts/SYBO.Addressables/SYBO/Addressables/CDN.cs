using System;
using UnityEngine.ResourceManagement.ResourceLocations;

namespace SYBO.Addressables;

public static class CDN
{
	public static readonly Uri DefaultBaseURI;

	private static string _baseURI;

	private static string _forceCatalogTag;

	public static string ForceCatalogTag
	{
		set
		{
		}
	}

	public static string InternalIdTransformFunc(IResourceLocation loc)
	{
		return null;
	}

	private static string URLForCatalog(string project, string identifier, string version, string resource)
	{
		return null;
	}

	private static string URLForBundle(string project, string identifier, string version, string resource)
	{
		return null;
	}

	private static string FormatBaseURI(Uri uri)
	{
		return null;
	}
}
