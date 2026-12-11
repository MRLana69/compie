using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class ChallengeNavigationContext : DefaultNavigationContextBase
	{
		private const string MenuItem = "ChallengeNavigationContext";

		[SerializeField]
		private int _challengeIndex;

		[SerializeField]
		private int _eventIndex;

		public override StateInfo GetStateInfo()
		{
			return null;
		}

		private int GetDefaultIndex()
		{
			return 0;
		}
	}
}
