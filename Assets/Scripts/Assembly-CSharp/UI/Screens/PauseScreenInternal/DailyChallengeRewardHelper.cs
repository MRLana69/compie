using UI.Generic.Layout;
using UnityEngine;

namespace UI.Screens.PauseScreenInternal
{
	public class DailyChallengeRewardHelper : MonoBehaviour
	{
		[SerializeField]
		private Layout _rewardLayout;

		[SerializeField]
		private UISprite _coinIcon;

		[SerializeField]
		private UISprite _checkmark;

		[SerializeField]
		private UILabel _rewardLabel;

		[SerializeField]
		private GameObject _3BagsReward;

		[SerializeField]
		private GameObject _6BagsReward;

		[SerializeField]
		private GameObject _mysteryBoxReward;

		[SerializeField]
		private GameObject _superMysteryBoxReward;

		public void Refresh()
		{
		}
	}
}
