using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class WildWednesdayPanel : DailyEventPanel
	{
		private const string CharacterCrewTextKey = "ui.dailyEvents.characterCrew";

		private const string BoardCollectionTextKey = "ui.dailyEvents.boardCollection";

		[SerializeField]
		private SYBOButton _syboButton;

		[SerializeField]
		private RenderImage _eventRender;

		[SerializeField]
		private MenuCharacter _eventCharacter;

		[SerializeField]
		private Transform _boardRoot;

		private HoverboardLoader _boardLoader;

		private bool _loadRequestCancelled;

		private Transform _modelsRoot;

		private RewardItemData _eventProductItem;

		private string _productName;

		private string _productCollectionName;

		private void Awake()
		{
		}

		public override void SetData(string eventId)
		{
		}

		public override void Cleanup()
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelsRoot)
		{
		}

		private void TryGetEventProduct()
		{
		}

		private void ShowProductDescriptionBox()
		{
		}

		protected override string GetDescriptionText()
		{
			return null;
		}

		protected override string GetHeadlineText()
		{
			return null;
		}

		private void ShowEventProduct()
		{
		}

		private void HandleHoverboardLoaded()
		{
		}

		public void NavigateToProductSpecificScreen()
		{
		}

		private void NavigateToCharacterView(string characterId)
		{
		}

		private void NavigateToBoardView(string boardId)
		{
		}
	}
}
