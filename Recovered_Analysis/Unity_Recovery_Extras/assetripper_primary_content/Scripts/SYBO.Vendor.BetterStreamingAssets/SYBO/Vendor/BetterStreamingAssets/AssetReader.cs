using System.IO;

namespace SYBO.Vendor.BetterStreamingAssets;

public class AssetReader : IAssetReader
{
	private static bool _initialized;

	public readonly string Root;

	public static AssetReader Make()
	{
		return null;
	}

	public static AssetReader MakeScoped(string path)
	{
		return null;
	}

	protected AssetReader(string path)
	{
	}

	public AssetReader ScopeTo(string path)
	{
		return null;
	}

	bool IAssetReader.FileExists(string path)
	{
		return false;
	}

	Stream IAssetReader.ReadStream(string path)
	{
		return null;
	}

	string IAssetReader.ReadString(string path)
	{
		return null;
	}

	private string PathTo(string path)
	{
		return null;
	}
}
