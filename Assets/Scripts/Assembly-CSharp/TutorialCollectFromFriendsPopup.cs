using JetBrains.Annotations;
using UI.Popups;
using UnityEngine;

public class TutorialCollectFromFriendsPopup : CharacterPopup
{
	[SerializeField]
	private GameObject _centerAnchor;

	[SerializeField]
	private UILabel _topTitle;

	[SerializeField]
	private UILabel _buttonText;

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
