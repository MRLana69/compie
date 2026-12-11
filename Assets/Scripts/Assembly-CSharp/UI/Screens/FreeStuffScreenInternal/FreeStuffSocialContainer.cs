using Info;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Screens.FreeStuffScreenInternal
{
	public class FreeStuffSocialContainer : MonoBehaviour
	{
		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private UISprite _outlineSprite;

		[SerializeField]
		private UISprite _glowSprite;

		[SerializeField]
		private UISprite _iconSprite;

		[SerializeField]
		private UISprite _logoSprite;

		[SerializeField]
		private UISprite _buttonCoinSprite;

		[SerializeField]
		private UISprite _logoPouchSprite;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UILabel _buttonGetLabel;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _noPriceLabel;

		[SerializeField]
		private HorizontalLayout _buttonLayout;

		[SerializeField]
		private HorizontalLayout _buttonLayoutCoins;

		private EarnCoinsData.EarnCurrencyProfile _earnCurrencyProfile;

		private const string FACEBOOK_LOGO_NAME = "social_facebook_logo";

		private const string TWITTER_LOGO_NAME = "social_twitter_logo";

		private const string YOUTUBE_LOGO_NAME = "social_youtube_logo";

		private const string KILOO_LOGO_NAME = "icon_kiloo_logo";

		private const string SYBO_LOGO_NAME = "icon_sybo_logo";

		private const string CUSTOM_LINK_LOGO_NAME = "social_generic_link_icon";

		public void Init(EarnCoinsData.EarnCurrencyProfile earnCurrencyProfile)
		{
		}

		private void SetColors()
		{
		}

		private void SetIcon()
		{
		}

		private void SetTitle()
		{
		}

		[UsedImplicitly]
		public void OnClick()
		{
		}
	}
}
