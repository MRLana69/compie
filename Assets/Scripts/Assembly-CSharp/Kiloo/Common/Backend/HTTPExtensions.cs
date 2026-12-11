using JetBrains.Annotations;
using Kiloo.Common.HTTP;
using Kiloo.Common.Utility;

namespace Kiloo.Common.Backend
{
	public static class HTTPExtensions
	{
		public static Error GetServiceError([NotNull] this IRequest request, [NotNull] IJsonSerializer jsonSerializer)
		{
			return null;
		}
	}
}
