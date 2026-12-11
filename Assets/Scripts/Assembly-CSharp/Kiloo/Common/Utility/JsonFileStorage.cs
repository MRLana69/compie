using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public class JsonFileStorage : BaseFileStorage
	{
		private readonly IJsonSerializer _jsonSerializer;

		public JsonFileStorage([NotNull] IDirectory directory, [NotNull] IJsonSerializer jsonSerializer)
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
