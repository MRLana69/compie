using System;
using SYBO.Subway.App;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GetFriendMetricsResponse : BaseResponse
	{
		public FriendMetrics[] metrics;
	}
}
