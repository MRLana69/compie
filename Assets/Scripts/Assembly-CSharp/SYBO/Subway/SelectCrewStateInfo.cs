using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data.Challenge;

namespace SYBO.Subway
{
	public class SelectCrewStateInfo : StateInfo
	{
		public string[] Characters;

		public string[] Boards;

		public Action HandleTravel;

		public string ChallengeId;

		public ChallengeRequirements ChallengeRequirements;

		public ChallengeUIData UIData;
	}
}
