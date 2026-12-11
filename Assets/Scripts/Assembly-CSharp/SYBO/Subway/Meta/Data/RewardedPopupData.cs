using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public abstract class RewardedPopupData
	{
		[Required]
		public string ID;

		[Required]
		public string ViewId;

		[Required]
		public string AdPlacementID;
	}
}
