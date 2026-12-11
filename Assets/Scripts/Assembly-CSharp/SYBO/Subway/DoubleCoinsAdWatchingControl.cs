using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class DoubleCoinsAdWatchingControl : RewardedAdWatchingControl
	{
		[SerializeField]
		private int _minDoubleCoinsValueOffered;

		[SerializeField]
		private int _maxDoubleCoinsValueOffered;

		[SerializeField]
		private GameObject _activeVisuals;

		[SerializeField]
		private GameObject _loadingVisuals;

		[SerializeField]
		private GameObject _failureVisuals;

		[SerializeField]
		private GameObject _freeCoinsGroup;

		[SerializeField]
		private TMP_Text _numberOfCoinsButtonText;

		[SerializeField]
		private GameObject _doubleCoinsGroup;

		[SerializeField]
		private Animation _animation;

		private AdVisualState _lastVisualState;

		private bool _rewardCapped;

		public override void Initialize(AdPlacementData data)
		{
		}

		protected override RewardItemData GetNextVideoReward()
		{
			return null;
		}

		protected override void UpdateVisuals()
		{
		}

		private void UpdateCappedRewards(bool value)
		{
		}

		protected override void WatchAdButton_OnWatchedAdSuccess()
		{
		}

		protected override void OnAdButtonStateChanged(AdVisualState state)
		{
		}

		public override AdPlacementOptionsId GetAdPlacementOptionsId()
		{
			return null;
		}
	}
}
