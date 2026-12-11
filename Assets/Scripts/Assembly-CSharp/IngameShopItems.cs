using System;
using Info;
using UnityEngine;

public class IngameShopItems : ScriptableObject
{
	public enum IngameShopItemType
	{
		fillercharactertokens = 0,
		fillersupermysterybox = 1
	}

	[Serializable]
	public class IngameShopItem
	{
		public string nameStringID;

		public string descriptionStringID;

		public string mysteryBoxDescriptionStringID;

		[SerializeField]
		private int[] _prices;

		[SerializeField]
		private int[] _payoutAmounts;

		public PurchaseData.UnlockType priceType;

		public string iconNameMenu;

		public int weight;

		public int[] prices => null;

		public int[] payoutAmounts => null;
	}

	private static IngameShopItems _instance;

	[SerializeField]
	private IngameShopItem _fillerCharacterTokens;

	[SerializeField]
	private IngameShopItem _fillerSuperMysteryBox;

	public static IngameShopItems instance => null;

	public IngameShopItem GetItem(IngameShopItemType type)
	{
		return null;
	}
}
