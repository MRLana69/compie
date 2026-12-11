using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardGridCell : SkinnableItemGridCell
	{
		[SerializeField]
		private RenderImage _renderImage;

		[SerializeField]
		private Transform _boardRenderRoot;

		[SerializeField]
		private Transform _boardModelRoot;

		[SerializeField]
		private GameObject _loadingState;

		[SerializeField]
		private GameObject _loadingFailedState;

		private GameObject _displayedBoard;

		private Transform _gridModelsRoot;

		private HoverboardLoader _loader;

		protected override TemporaryMultiplierType MultiplierType => TemporaryMultiplierType.Default;

		public override IItemSkinIdentifier DisplayedItemIdentifier => null;

		protected override string GetNotificationPath()
		{
			return null;
		}

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public override void SetData(ISkinnableItem item, ISkinnableItemGrid itemGrid, bool isSelectedItem)
		{
		}

		public override void CleanupElement()
		{
		}

		public override void DisableCell()
		{
		}

		private void CleanupRenderImage()
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		protected override void UpdateVisuals()
		{
		}

		private void HandleBoardLoaded()
		{
		}

		private void HandleBoardFailed()
		{
		}

		private void RefreshBoardModel()
		{
		}

		public override void SetHighlightState(bool selected)
		{
		}

		private void HandleSelectedBoardChanged(AvailableBoard selectedBoard)
		{
		}

		protected override void RefreshSelected(string displayedSkin)
		{
		}

		private void HandleBoardUpgradeStateChanged(AvailableBoard upgradedBoard)
		{
		}

		private void DespawnDisplayedBoard()
		{
		}
	}
}
