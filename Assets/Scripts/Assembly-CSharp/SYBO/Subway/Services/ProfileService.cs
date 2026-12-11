using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class ProfileService : AppServiceBase
	{
		public ProfileService()
			: base(null)
		{
		}

		public Task<GetProfileResponse> GetProfile()
		{
			return null;
		}

		public Task<RestResponse> StoreProfile(StoreProfileRequest data)
		{
			return null;
		}
	}
}
