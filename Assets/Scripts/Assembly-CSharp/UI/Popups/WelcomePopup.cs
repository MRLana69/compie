using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class WelcomePopup : CharacterPopup
	{
		[SerializeField]
		private UILabel _calloutLabel;

		[SerializeField]
		private UILabel _buttonText;

		[SerializeField]
		private UISprite _calloutBackgroundSprite;

		[SerializeField]
		private UISprite _calloutBackgroundTriangleSprite;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private GameObject _tutorialMultiLinesPrefab;

		private TutorialMultilineLabelsHelper _tutorialLinesHelper;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		[UsedImplicitly]
		public void OkClicked()
		{
		}

		public void UpdateColors()
		{
		}
	}
}
