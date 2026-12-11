using System;
using System.IO;
using JetBrains.Annotations;

namespace Kiloo.Common.Utility
{
	public abstract class BaseFileStorage : IStorage
	{
		private readonly IDirectory _directory;

		protected BaseFileStorage([NotNull] IDirectory directory)
		{
		}

		protected abstract void WriteObject([NotNull] object obj, Stream outputStream);

		protected abstract object ReadObject([NotNull] Type type, [NotNull] Stream inputStream);

		public void Save(string name, object obj)
		{
		}

		public object Load(Type type, string name)
		{
			return null;
		}

		public bool ItemExists(string name)
		{
			return false;
		}

		public void Delete(string name)
		{
		}

		public bool Revert(string name)
		{
			return false;
		}
	}
}
