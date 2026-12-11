using System;
using SYBO.Subway.App;
using SYBO.Subway.Meta;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class GetFriendsResponse : BaseResponse
	{
		public FriendMetaPlayer[] friends;

		public int total;
	}
}
