using System;
using JetBrains.Annotations;

namespace Kiloo.Common.HTTP
{
	public static class HTTPFactory
	{
		public static IRequest CreateGet([NotNull] Uri uri)
		{
			return null;
		}

		public static IRequest CreatePost([NotNull] Uri uri)
		{
			return null;
		}

		public static IRequest CreatePut([NotNull] Uri uri)
		{
			return null;
		}

		public static IRequest CreateDelete([NotNull] Uri uri)
		{
			return null;
		}

		public static IRequest CreateRequest([NotNull] string method, [NotNull] Uri uri, [CanBeNull] byte[] bytes = null)
		{
			return null;
		}

		public static IRequest CreateRequest([NotNull] string method, [NotNull] string uri, [CanBeNull] byte[] bytes = null)
		{
			return null;
		}

		public static IResponse CreateResponse([NotNull] Headers headers, [CanBeNull] byte[] bytes)
		{
			return null;
		}

		public static IResponse CreateResponse(int status, string message, [NotNull] Headers headers, [CanBeNull] byte[] bytes)
		{
			return null;
		}
	}
}
