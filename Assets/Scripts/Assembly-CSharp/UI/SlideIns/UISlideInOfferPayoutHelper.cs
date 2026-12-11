using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInOfferPayoutHelper : UISlideIn
	{
		[SerializeField]
		private UILabel _line1;

		[SerializeField]
		private UILabel _price;

		[SerializeField]
		private Layout _layout;

		[SerializeField]
		private Layout _line2Layout;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private FitSpriteToWidget _iconFit;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}
	}
}
