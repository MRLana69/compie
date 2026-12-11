using System;
using JetBrains.Annotations;
using UI.Generic.Layout;
using UI.Popups;
using UnityEngine;

namespace TopRun.UI
{
	public class TopRunPopup : UIPopup
	{
		[Serializable]
		private class MedalCategory
		{
			public UILabel title;

			public UISprite background;
		}

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _line1Big;

		[SerializeField]
		private UILabel _line1Small;

		[SerializeField]
		private UILabel _buttonText;

		[SerializeField]
		private MedalCategory _diamond;

		[SerializeField]
		private MedalCategory _gold;

		[SerializeField]
		private MedalCategory _silver;

		[SerializeField]
		private MedalCategory _bronze;

		[SerializeField]
		private UISprite _topCountryFlag;

		[SerializeField]
		private UILabel _topCountryName;

		[SerializeField]
		private UISprite _infoTextBackground;

		[SerializeField]
		private Layout _textLayout;

		public const int NEWEST_TOPRUN_POPUP_VERSION_NUMBER = 2;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void SetupBasic()
		{
		}

		[UsedImplicitly]
		public void OKClicked()
		{
		}
	}
}
