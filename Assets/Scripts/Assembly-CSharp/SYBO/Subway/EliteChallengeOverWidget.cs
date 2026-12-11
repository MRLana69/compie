using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EliteChallengeOverWidget : MonoBehaviour
	{
		[SerializeField]
		private GameObject _groupClaimElite;

		[SerializeField]
		private GameObject _groupStartNew;

		[SerializeField]
		private GameObject _groupClaimOld;

		[SerializeField]
		private EliteChallengeTierClaimWidget _claimEliteTierWidgetBlue_Prefab;

		[SerializeField]
		private EliteChallengeTierClaimWidget _claimEliteTierWidgetGold_Prefab;

		[SerializeField]
		private EliteChallengeTierClaimWidget[] _claimEliteTierWidgets;

		[SerializeField]
		private SYBOButton _startNewButton;

		[SerializeField]
		private SYBOButton _claimOldButton;

		[SerializeField]
		private TextMeshProLocalized _mainBodyText;

		[SerializeField]
		private ChallengeHeaderScoreWidget _score;

		[SerializeField]
		private RectTransform _scrollViewContent;

		[SerializeField]
		private ScrollListSnapping _scrollSnapping;

		private Action _handleClaimAllPressed;

		private bool _hasUnclaimedNormalChallenges;

		private bool _hasUnclaimedEliteChallenges;

		private ChallengeInstanceData _instanceData;

		public void Initialize(ChallengeInstanceData instanceData, Action handleClaimAllPressed, Camera renderCamera, Transform renderModelsRoot)
		{
		}

		private void Clean()
		{
		}

		private string GetMainBodyText()
		{
			return null;
		}

		private string GetBodyTextRelatedToTierScore(int tierIndex)
		{
			return null;
		}

		private void OnNewClicked()
		{
		}

		private void OnClaimEliteTier(int index)
		{
		}
	}
}
