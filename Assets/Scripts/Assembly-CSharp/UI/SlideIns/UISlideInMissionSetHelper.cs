using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInMissionSetHelper : UISlideIn
	{
		[SerializeField]
		private UILabel line1;

		[SerializeField]
		private UILabel lineReward;

		[SerializeField]
		private UISprite superMysteryBox;

		[SerializeField]
		private UISprite mysteryBox;

		[SerializeField]
		private UISprite coinIcon;

		[SerializeField]
		private UILabel coinLabel;

		[SerializeField]
		private Layout _layout;

		[SerializeField]
		private Layout _coinLayout;

		private int _missionsInStoryLineSet;

		private void Awake()
		{
		}

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}

		public void NewCoinAmount(int coinAmount)
		{
		}

		private void NewCoinAmount(string coinAmount)
		{
		}

		private void EnableCoinLabel(bool enable)
		{
		}
	}
}
