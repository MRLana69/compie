using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class BoardData : SkinnableItemData, ISkinData
	{
		private const string StringSeparatorDot = ".";

		private const string StringSeparator = "_";

		[JsonKey]
		[DataMember]
		public string ID;

		[DataMember]
		public BoardUpgradeData[] Upgrades;

		[DataMember]
		public BoardVariationData DefaultVariation;

		[DataMember]
		public bool ShowDescriptionLabel;

		[DataMember]
		public int Priority;

		public string UnlockProduct => null;

		public override string ItemId => null;

		public string SkinId => null;

		public string SkinProductId => null;

		public override int SkinCount => 0;

		public override RewardType ItemType => RewardType.Default;

		public BoardUpgradeData GetUpgrade(string upgradeId)
		{
			return null;
		}

		public BoardUpgradeData GetUpgrade(int index)
		{
			return null;
		}

		public override ISkinData GetSkinData(int index)
		{
			return null;
		}

		public string[] GetAllUpgradeIds()
		{
			return null;
		}

		public int GetUpgradeCount()
		{
			return 0;
		}

		public static BoardData CreateBoardDataFromID(string id, List<string> variationIds, int priority = 0)
		{
			return null;
		}
	}
}
