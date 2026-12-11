using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;

namespace SYBO.Subway
{
	public class TravelingStateInfo : StateInfo
	{
		public WorldTourStateInfo ChallengeStateInfo;

		public string TargetCityID;

		public ChallengeInstanceData TargetChallenge;

		public Action OnLoadCitySuccess;

		public Action OnLoadCityFailure;

		public bool IsReturning => false;

		public ChallengeInstanceData GetTargetChallengeOrDefault()
		{
			return null;
		}
	}
}
