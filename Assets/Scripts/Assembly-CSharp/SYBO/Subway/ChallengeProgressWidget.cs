using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeProgressWidget : BaseProgressWidget
	{
		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private RectTransform _challengeIcon;

		[SerializeField]
		private RectTransform _claimIconRoot;

		[SerializeField]
		private ChallengeTierColorSchemaReceiver _colorReceiver;

		private Transform _originalIconParent;

		private ChallengeInstanceData _challengeInstance;

		private void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void HandleRewardCollected(ChallengeInstanceData challengeInstance, RewardTierData tier, int tierIndex)
		{
		}

		protected override void LoadAddressableItems()
		{
		}

		protected override IRewardProgress GetCurrentProgress()
		{
			return null;
		}

		protected override IRewardProgress GetLastProgressSnapshot()
		{
			return null;
		}

		protected override bool HasAnyProgress(IRewardProgress progress)
		{
			return false;
		}

		protected override (long, long) GetProgressAndTarget(IRewardProgress progress, bool forceFill = false)
		{
			return default;
		}

		private void InitChallenge()
		{
		}

		protected override void UpdateProgressState(IRewardProgress progress)
		{
		}

		protected override void UpdateVisibleElements(IRewardProgress progress)
		{
		}

		public void Navigation()
		{
		}
	}
}
