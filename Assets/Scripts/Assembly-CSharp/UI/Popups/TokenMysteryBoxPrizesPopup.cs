using System.Collections.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Popups
{
	public class TokenMysteryBoxPrizesPopup : UIPopup
	{
		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _subTitleLabel;

		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UISprite _gradientBackground;

		[SerializeField]
		private UISprite _bottomBackground;

		[SerializeField]
		private List<UISprite> _stripes;

		[SerializeField]
		private DefaultRenderTextureSetup _starParticleRenderTextureSetup;

		[SerializeField]
		private HorizontalLayout _subtitleLayout;

		protected override float screenOffset => 0f;

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		protected override void Init()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void SetupColors()
		{
		}

		private void SetupTexts()
		{
		}
	}
}
