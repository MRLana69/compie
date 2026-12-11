using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class UpgradesList
	{
		[Required]
		public string UpgradeType;

		[Required]
		public string[] LevelIds;

		private string _UpgradesIdsKey;

		public ProductData[] Levels => null;
	}
}
