using System;
using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ChallengeAdrewardStateInfo : StateInfo
	{
		public List<RewardWithFallback> Rewards;

		public Action<bool> Callback;

		public int Multiplier;
	}
}
