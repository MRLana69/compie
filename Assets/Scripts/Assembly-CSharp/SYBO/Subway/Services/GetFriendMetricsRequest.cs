using System;
using System.Collections.Generic;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GetFriendMetricsRequest
	{
		public List<string> uids;

		public static List<GetFriendMetricsRequest> GenerateRequests(List<string> uids, int maxRequestSize = 150)
		{
			return null;
		}
	}
}
