using System.IO;

namespace SYBO.Vendor.BetterStreamingAssets;

public interface IAssetReader
{
	bool FileExists(string path);

	Stream ReadStream(string path);

	string ReadString(string path);
}
