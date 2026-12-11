using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class AddressableRewardVisuals : ScriptableObject
	{
		[SerializeField]
		protected RewardType _rewardType;

		private Action<RewardType> _onAssetsRefreshedCallback;

		public abstract AddressableItemVisualSet VisualSet { get; }

		public RewardType RewardType => RewardType.Default;

		public void PreloadAssets(Action<RewardType> onDone)
		{
		}

		private void HandleRewardVisualLoaded(bool success)
		{
		}

		private void NotifyDone()
		{
		}

		public void CleanupAssets()
		{
		}
	}
}
