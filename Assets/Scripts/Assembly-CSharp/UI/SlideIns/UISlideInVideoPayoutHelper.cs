using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInVideoPayoutHelper : UISlideIn
	{
		[SerializeField]
		private UILabel _line1;

		[SerializeField]
		private UILabel _prizeCount;

		[SerializeField]
		private Layout _layout;

		[SerializeField]
		private Layout _line2Layout;

		[SerializeField]
		private UISprite _rewardSprite;

		[SerializeField]
		private FitSpriteToWidget _spriteFitter;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
