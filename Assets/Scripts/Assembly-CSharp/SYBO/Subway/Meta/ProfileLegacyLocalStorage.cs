using System.IO;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Storage;

namespace SYBO.Subway.Meta
{
	public class ProfileLegacyLocalStorage
	{
		private const string LegacyFileName = "local_storage.json";

		private FileStorage _storage;

		public bool Exist()
		{
			return false;
		}

		public Task<Stream> Read(CancellationToken ct)
		{
			return null;
		}

		public void Delete()
		{
		}
	}
}
