using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterGridCell : SkinnableItemGridCell
	{
		private const string FallbackImage = "jake_silhouette";

		[SerializeField]
		private ImageLoader _imageLoader;

		private Transform _gridModelsRoot;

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

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier characterOutfit)
		{
		}

		protected override void RefreshSelected(string displayedSkin)
		{
		}

		public override void CleanupElement()
		{
		}

		public override void DisableCell()
		{
		}

		protected override void UpdateVisuals()
		{
		}
	}
}
