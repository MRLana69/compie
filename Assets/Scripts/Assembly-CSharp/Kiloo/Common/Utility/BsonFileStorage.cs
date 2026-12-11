using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public class BsonFileStorage : BaseFileStorage
	{
		private readonly IBsonSerializer _bsonSerializer;

		public BsonFileStorage([NotNull] IDirectory directory, [NotNull] IBsonSerializer bsonSerializer)
			: base(null)
		{
		}

		protected override void WriteObject(object obj, Stream outputStream)
		{
		}

		protected override object ReadObject(Type type, Stream inputStream)
		{
			return null;
		}
	}
}
