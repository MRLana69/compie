using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class RewardSliceStateInfo : StateInfo
	{
		public RewardItemData RewardData;

		public ViewConfigId NextView;

		public Action RewardDisplayedCallback;

		public Action CloseCallback;

		public bool CloseAutomatically;
	}
}
