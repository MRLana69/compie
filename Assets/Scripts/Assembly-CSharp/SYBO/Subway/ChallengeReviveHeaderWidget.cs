using SYBO.Common;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeReviveHeaderWidget : ChallengeHeaderWidget
	{
		[SerializeField]
		private BoolVariable _countdownActive;

		[SerializeField]
		private GameObject _mainGroup;

		public override void Initialize(ChallengeInstanceData challengeInstance)
		{
		}

		private void OnDisable()
		{
		}

		private void OnCountdownActiveChanged(bool active)
		{
		}
	}
}
