using JetBrains.Annotations;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class TutorialEndGameMissionPopup : CharacterPopup
	{
		[SerializeField]
		private UILabel _calloutLabel;

		[SerializeField]
		private UILabel _calloutSubtitle;

		[SerializeField]
		private Layout _labelLayout;

		[SerializeField]
		private GameObject _centerAnchor;

		[SerializeField]
		private GameObject _tutorialMultiLinesPrefab;

		[SerializeField]
		private UILabel _buttonText;

		private TutorialMultilineLabelsHelper _tutorialLinesHelper;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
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
