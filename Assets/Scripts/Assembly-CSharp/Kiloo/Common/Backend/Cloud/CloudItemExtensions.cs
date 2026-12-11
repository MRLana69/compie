using System.IO;

namespace Kiloo.Common.Backend.Cloud
{
	public static class CloudItemExtensions
	{
		public static byte[] GetBytes(this ICloudItem item)
		{
			return null;
		}

		public static int WriteToStream(this ICloudItem item, Stream stream)
		{
			return 0;
		}
	}
}
