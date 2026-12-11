using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EliteChallengeJoinReminder : MonoBehaviour
	{
		private int _eliteTooltipId;

		private bool _updateCheck;

		private float _tooltipScrollWait;

		private ScrollListSnapping _scrollSnapping;

		private ChallengeInstanceData _challengeInstance;

		private RectTransform _anchorPoint;

		private RectTransform _tooltipContainer;

		private void Awake()
		{
		}

		public void Setup(ChallengeInstanceData challengeInstance, ScrollListSnapping scrollSnapping, RectTransform anchorPoint, RectTransform tooltipContainer)
		{
		}

		private void AddTooltip()
		{
		}

		private void Update()
		{
		}

		private void OnClickTooltip()
		{
		}

		private void HideTooltip()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
