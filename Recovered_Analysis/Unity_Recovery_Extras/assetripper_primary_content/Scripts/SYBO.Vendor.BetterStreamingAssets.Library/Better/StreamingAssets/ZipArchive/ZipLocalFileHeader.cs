using System.IO;
using System.Runtime.InteropServices;

namespace Better.StreamingAssets.ZipArchive;

[StructLayout((LayoutKind)0, Size = 1)]
internal struct ZipLocalFileHeader
{
	public static bool TrySkipBlock(BinaryReader reader)
	{
		return false;
	}
}
