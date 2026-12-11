using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class DataProtectionService : AppServiceBase
	{
		public DataProtectionService()
			: base(null)
		{
		}

		public Task<DataProcessingResponse> RequestDownload()
		{
			return null;
		}

		public Task<DataProcessingResponse> RequestDeletion(DeleteDataRequest request)
		{
			return null;
		}

		public Task<DataProcessingResponse> GetStatus()
		{
			return null;
		}
	}
}
