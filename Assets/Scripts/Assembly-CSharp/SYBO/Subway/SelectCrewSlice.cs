using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	public class SelectCrewSlice : Slice
	{
		private enum State
		{
			Default = 0,
			SelectingCharacter = 1,
			SelectingBoard = 2
		}

		private const string BackslashFormat = "{0}/{1}";

		[SerializeField]
		private GameObject _eventIconRoot;

		[SerializeField]
		private ImageLoader _eventIconLoader;

		[SerializeField]
		private CharacterGrid _characterGrid;

		[SerializeField]
		private CharacterDetailsWidget _characterDetailsWidget;

		[SerializeField]
		private CharacterCrewActionButtonWidget _characterCrewActionButton;

		[SerializeField]
		private BoardGrid _boardGrid;

		[SerializeField]
		private BoardDetailsWidget _boardDetailsWidget;

		[SerializeField]
		private BoardCrewActionButtonWidget _boardCrewActionButton;

		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private string _charactersHeaderKey;

		[SerializeField]
		private string _boardsHeaderKey;

		[SerializeField]
		private string _stagedHeaderKey;

		[SerializeField]
		private string _eventCompletedKey;

		[SerializeField]
		private ChallengeHeaderWidgetColorSchemaReceiver _colorReceiver;

		[SerializeField]
		private bool _showGridWhenSingleElement;

		[SerializeField]
		private StagesIndicatorWidget _stagesIndicator;

		[SerializeField]
		private GameObject[] _gridParts;

		[SerializeField]
		private float _yOffset;

		private State _currentState;

		private SelectCrewStateInfo _stateInfo;

		private string[] _itemIds;

		private ChallengeInstanceData _challengeInstance;

		private ChallengeUIData _uiData;

		private SkinnableItemGrid CurrentGrid => null;

		private SkinnableItemDetailsWidget CurrentDetailsWidget => null;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void UpdateEventIcon()
		{
		}

		private void ShowSelectingCharacter()
		{
		}

		private void ShowSelectingBoard()
		{
		}

		private CharacterOutfitIdentifier GetDefaultCharacter()
		{
			return default;
		}

		private BoardUpgradeIdentifier GetDefaultBoard()
		{
			return default;
		}

		private void HideCrewSelection(SkinnableItemDetailsWidget detailsWidget, SkinnableItemGrid grid, SkinnableItemActionButton button)
		{
		}

		private void ShowCrewSelection(SkinnableItemDetailsWidget detailsWidget, SkinnableItemGrid grid, SkinnableItemActionButton button, IItemSkinIdentifier defaultItem)
		{
		}

		private void HandleCellClicked(SkinnableItemGridCell gridCell)
		{
		}

		private void HandleBoardAdded(BoardUpgradeIdentifier boardUpgradeIdentifier, RewardOrigin origin)
		{
		}

		private string GetLocalizedHeaderText()
		{
			return null;
		}

		private bool IsItemInCrew(ISkinnableItem item)
		{
			return false;
		}

		private int SortItems(ISkinnableItem item1, ISkinnableItem item2)
		{
			return 0;
		}
	}
}
