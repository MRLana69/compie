using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class AvailableCharacter : ISkinnableItem, INonConsumableItem
	{
		private Dictionary<string, ProductData> _outfitProducts;

		public CharacterData Data { get; set; }

		public OwnedCharacterState State { get; set; }

		public ItemAvailability Availability { get; set; }

		public ISkinnableItemData ItemData => null;

		public string LastSelectedOutfit
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string ID => null;

		public bool IsOwned => false;

		public int SkinCount => 0;

		public void Initialize(ProductDataCollection productCollection)
		{
		}

		public IReadOnlyCollection<ProductData> GetSkinProducts()
		{
			return null;
		}

		public bool IsOutfitOwned(string outfitId)
		{
			return false;
		}

		public bool IsSkinOwned(string skinId)
		{
			return false;
		}

		public ProductData GetProduct(string outfitId)
		{
			return null;
		}

		public string GetSkinId(int index)
		{
			return null;
		}

		public bool HasFreeOutfit()
		{
			return false;
		}

		public bool IsOutfitUnlockableByTokens(string outfitId)
		{
			return false;
		}

		public bool IsOutfitFree(string outfitId)
		{
			return false;
		}

		public bool IsOutfitLocked(string outfitId)
		{
			return false;
		}

		public bool IsUnlockableByTokens()
		{
			return false;
		}

		public OutfitData GetNextUnlockableOutfitData()
		{
			return null;
		}

		public string GetLastSelectedOutfitOrDefault()
		{
			return null;
		}

		public bool IsOutfitAvailable(string skindId)
		{
			return false;
		}
	}
}
