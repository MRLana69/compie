using System.IO;

namespace SYBO.Components.Json
{
	public class FileStringStorage : IStringStorage
	{
		private string _path;

		bool IStringStorage.CanRead => false;

		public FileStringStorage(string path)
		{
		}

		bool IStringStorage.Overwrite(string content)
		{
			return false;
		}

		string IStringStorage.Read()
		{
			return null;
		}

		private Stream CreateStream()
		{
			return null;
		}
	}
}
