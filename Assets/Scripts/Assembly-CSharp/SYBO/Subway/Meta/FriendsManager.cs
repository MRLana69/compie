using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class FriendsManager
	{
		private readonly List<FriendMetaPlayer> _friends;

		private Log _logger;

		public void Clear()
		{
		}

		public Task<bool> FetchAndCacheFriendsAsync()
		{
			return null;
		}

		public Task UpdateFriendsMetrics(Dictionary<string, FriendMetaPlayer> friends = null)
		{
			return null;
		}

		public List<FriendMetaPlayer> GetFriendsForLeaderboards()
		{
			return null;
		}
	}
}
