using System.Collections.Generic;
using Info;
using SYBO.Subway.Info;
using UnityEngine;

namespace InApp
{
	public class InAppItemModel
	{
		public enum ItemType
		{
			Undefined = 0,
			Character = 1,
			CharacterOutfit = 2,
			Board = 3,
			BoardAbility = 4,
			Coins = 5,
			Keys = 6,
			Bundle = 7,
			DoubleCoins = 8,
			Hoverboards = 9,
			Headstarts = 10,
			Scoreboosters = 11,
			Jetpack = 12,
			SuperSneakers = 13,
			CoinMagnet = 14,
			DoubleMultiplier = 15,
			Gachabox = 16,
			SkipMission = 17,
			CharacterToken = 18,
			Trophy = 19,
			AdRemoval = 20,
			CharacterSkip = 21,
			tokenMysteryBox = 22
		}

		public enum OfferType
		{
			Normal = 0,
			Sale = 1,
			Promotion = 2
		}

		public class BundleItem
		{
			private Boards.BoardId _boardId;

			private Characters.CharacterId _characterId;

			private HoverboardThemes.ThemeIdentifier _themeIdentifier;

			public ItemType type { get; private set; }

			public int amount { get; private set; }

			public bool isBoardTypeValid { get; private set; }

			public bool isCharacterTypeValid { get; private set; }

			public bool isThemeIdentifierValid { get; private set; }

			public Boards.BoardId boardId => Boards.BoardId.normal;

			public Characters.CharacterId characterId => Characters.CharacterId.slick;

			public HoverboardThemes.ThemeIdentifier themeIdentifier => HoverboardThemes.ThemeIdentifier.none;

			public BundleItem(ItemType type, int amount)
			{
			}

			public BundleItem(ItemType type, Characters.CharacterId characterId)
			{
			}

			public BundleItem(ItemType type, Boards.BoardId boardId)
			{
			}

			public BundleItem(ItemType type, Boards.BoardId boardId, HoverboardThemes.ThemeIdentifier themeIdentifier)
			{
			}
		}

		public string displayName;

		public string itemId;

		public int payoutAmount;

		public bool isConsumable;

		public string normalOfferId;

		public List<BundleItem> bundleContents;

		public ItemType itemType;

		public OfferType itemOfferType;

		private string _localizedPrize;

		public bool isValidated;

		public bool isDynamic;

		public string localizedPrice
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static ItemType GetItemTypeFromPowerup(UpgradeType upgradeType)
		{
			return ItemType.Undefined;
		}

		public string GetIconName()
		{
			return null;
		}

		public void ConvertToPromotion(int payoutIncrement)
		{
		}

		public List<int> GetAllThemesForBoard(Boards.BoardId boardId)
		{
			return null;
		}

		public static InAppItemModel Clone(InAppItemModel objectToClone)
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		private static void LogError(string msg, Object context = null)
		{
		}
	}
}
