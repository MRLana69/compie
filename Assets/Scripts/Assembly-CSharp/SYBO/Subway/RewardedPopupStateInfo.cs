using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class RewardedPopupStateInfo : StateInfo
	{
		public RewardedPopupData RewardedPopupData;

		public ViewConfig ParentViewConfig;

		public Action ResultCallback;
	}
}
