using Missions;
using UnityEngine;

public class AwardFinishedCellHelper : MonoBehaviour
{
	private const string AWARD_COMPLETE_DESCRIPTION_HEX_COLOR = "[549133]";

	private const string AWARD_COMPLETE_VALUE_HEX_COLOR = "[015A01]";

	private const string END_COLOR_SYMBOL = "[-]";

	private static readonly Color32 COMPLETED_TITLE_TEXT_COLOR;

	private static readonly Color32 COMPLETED_TITLE_TEXT_SHADOW_COLOR;

	private static readonly Color32 COMPLETE_SEGMENT_BACKGROUND_COLOR;

	[SerializeField]
	private UILabel _missionTitle;

	[SerializeField]
	private UILabel _missionTextDescription;

	[SerializeField]
	private GameObject _missionIconsDescriptionParent;

	[SerializeField]
	private UISprite _cellBackground;

	[SerializeField]
	private AwardCollectibleHelper _mainGoalElementsHelper;

	[SerializeField]
	private UISprite _mysteryBoxIcon;

	[SerializeField]
	private AwardCollectibleHelper[] _goalIcons;

	private string[] _mysteryBoxIconNames;

	private const string COMPLETED_ITEM_BACKGROUND_SPRITE_NAME = "icon_award_bg_completed";

	private const string COMPLETED_GOAL_ICON_BACKGROUND_SPRITE_NAME = "icon_award_bg_completed";

	private Award _currentAward;

	public void InitCell(Award award)
	{
	}

	private void SetupCellStructure()
	{
	}

	private void SetupCellContent()
	{
	}

	private void SetupCellColors()
	{
	}

	private string FindBackgroundToUse(bool mainGoalIcon)
	{
		return null;
	}
}
