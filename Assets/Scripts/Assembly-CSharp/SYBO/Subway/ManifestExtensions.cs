using SYBO.Tower;

namespace SYBO.Subway
{
	public static class ManifestExtensions
	{
		public static string GetMetadata(this ClientManifest manifest, string key, string fallback)
		{
			return null;
		}

		public static T GetMetadata<T>(this ClientManifest manifest, string key, T fallback)
		{
			return default;
		}
	}
}
