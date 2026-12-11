using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class TutorialHoverboardPopup : CharacterPopup
	{
		[SerializeField]
		private UILabel _calloutLabel;

		[SerializeField]
		private UILabel _subtitleLabel;

		[SerializeField]
		private Layout _labelLayout;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private GameObject _tutorialMultiLinesPrefab;

		private TutorialMultilineLabelsHelper _tutorialLinesHelper;

		private string _hoverboardScreenType;

		private const int NUMBER_OF_FREE_HOVERBOARDS = 3;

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

		[UsedImplicitly]
		public void OkClicked()
		{
		}

		[UsedImplicitly]
		public void CloseClicked()
		{
		}
	}
}
