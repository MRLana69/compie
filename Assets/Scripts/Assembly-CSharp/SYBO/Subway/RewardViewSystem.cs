using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class RewardViewSystem : ScriptableObjectSystem
	{
		private static readonly RewardItemData[] SingleItemArray;

		[SerializeField]
		private List<RewardViewPair> _defaultViews;

		[SerializeField]
		private List<RewardViewRule> _customViewRules;

		private List<IRewardViewProvider> _viewProviders;

		private RewardViewQueue _currentQueue;

		[CompilerGenerated]
		private Action m_OnLastRewardShown;

		public event Action OnLastRewardShown
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public override void Initialize()
		{
		}

		public bool IsDisplaying()
		{
			return false;
		}

		public void ShowRewardViewForProduct(ProductData productData, RewardPlacement rewardPlacement = RewardPlacement.Default, ViewConfigId nextView = default(ViewConfigId), RewardOrigin origin = RewardOrigin.Default)
		{
		}

		public NavigationContext ShowQueuedLootboxRewardView(PendingLootboxItem lootbox, RewardPlacement rewardPlacement = RewardPlacement.Default, ViewConfigId nextView = default(ViewConfigId))
		{
			return null;
		}

		public void ShowMultipleRewardViews(IEnumerable<RewardItemData> rewards, RewardPlacement rewardPlacement = RewardPlacement.Default, ViewConfigId nextView = default(ViewConfigId), StateInfo additionalStateInfo = null)
		{
		}

		public NavigationContext ShowRewardView(RewardItemData rewardItemData, RewardPlacement rewardPlacement = RewardPlacement.Default, ViewConfigId nextView = default(ViewConfigId), StateInfo additionalStateInfo = null)
		{
			return null;
		}

		public void QueueRewardView(RewardItemData rewardItemData, RewardPlacement rewardPlacement = RewardPlacement.Default, ViewConfigId nextView = default(ViewConfigId), StateInfo additionalStateInfo = null)
		{
		}

		private NavigationContext ShowView(RewardItemData rewardItemData, ViewConfigId view, ViewConfigId nextView, StateInfo additionalStateInfo)
		{
			return null;
		}

		private NavigationContext AddToQueue(RewardItemData rewardItemData, ViewConfigId view, ViewConfigId nextView, StateInfo additionalStateInfo)
		{
			return null;
		}

		private ViewConfigId GetRewardView(RewardType rewardType, RewardPlacement rewardPlacement)
		{
			return default;
		}

		private NavigationContext GetViewContext(RewardItemData rewardItemData, ViewConfigId view, ViewConfigId nextView, StateInfo additionalStateInfo, bool addCloseCallback)
		{
			return null;
		}
	}
}
