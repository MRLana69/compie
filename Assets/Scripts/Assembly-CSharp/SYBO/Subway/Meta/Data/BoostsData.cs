using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class BoostsData
	{
		[Required]
		public string SingleUseGroupId;

		[Required]
		public UpgradesList[] UpgradesList;

		public ProductGroupData SingleUseGroup => null;
	}
}
