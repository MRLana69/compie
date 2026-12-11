using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class TutorialFacebookPopup : CharacterPopup
	{
		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private UILabel _disclaimerLabel;

		[SerializeField]
		private UILabel _calloutLabel;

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
