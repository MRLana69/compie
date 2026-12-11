using System.Threading.Tasks;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	public class FriendsService : AppServiceBase
	{
		public FriendsService()
			: base(null)
		{
		}

		public Task<GetFriendsResponse> GetFriends()
		{
			return null;
		}

		public Task<BaseResponse> PostMetrics(PostMetricsRequest data)
		{
			return null;
		}

		public Task<GetFriendMetricsResponse> GetFriendMetrics(GetFriendMetricsRequest data)
		{
			return null;
		}
	}
}
