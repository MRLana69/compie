using System;
using System.Collections.Generic;

namespace SYBO.Subway.Services
{
	[Serializable]
	public class BefriendPlayersRequest
	{
		public List<string> ids;

		public int provider;
	}
}
