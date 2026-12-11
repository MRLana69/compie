using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class BaseChallengeWidget : MonoBehaviour
	{
		[SerializeField]
		protected RectTransform _tooltipContainer;

		protected ChallengeInstanceData _challengeInstance;

		protected Camera _renderCamera;

		protected Transform _renderModelsRoot;

		protected int _highestGroupId;

		protected int _indexOffset;

		protected int _currentGroupId;

		protected bool _accessEnabled;

		public virtual void DisplayChallenge(ChallengeInstanceData challengeInstance, Camera renderCamera, Transform renderModelsRoot, bool accessEnabled = true)
		{
		}

		protected void UpdateLastSeenScore(long newScore)
		{
		}
	}
}
