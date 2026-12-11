using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public static class StorageExtensions
	{
		public static T Load<T>([NotNull] this IStorage storage, [NotNull] string name)
		{
			return default;
		}

		public static bool TryLoad<T>([NotNull] this IStorage storage, [NotNull] string name, out T obj)
		{
			obj = default;
			return false;
		}
	}
}
