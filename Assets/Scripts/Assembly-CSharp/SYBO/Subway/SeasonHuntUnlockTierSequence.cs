using System;
using System.Collections;
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntUnlockTierSequence : MonoBehaviour, ITierVisualOverride
	{
		[SerializeField]
		private GameObject _inputBlocker;

		[SerializeField]
		private GameObject _tierUnlockedOverlay;

		[SerializeField]
		private SeasonHuntPanel _panel;

		[SerializeField]
		private ScrollListSnapping _scrollSnapping;

		[SerializeField]
		private float _firstTimeScrollDelay;

		[SerializeField]
		private float _firstTimeScrollDuration;

		[SerializeField]
		private AnimationCurve _firstTimeScrollEase;

		[SerializeField]
		private float _initialDelay;

		[SerializeField]
		private float _tierUnlockedOverlayDelay;

		[SerializeField]
		private float _scrollToTargetDelay;

		[SerializeField]
		private float _unlockTiersDelay;

		[SerializeField]
		private float _singleTierUnlockDelay;

		[SerializeField]
		private float _showDividerDelay;

		[SerializeField]
		private float _endDelay;

		[SerializeField]
		private float _scrollToTargetDuration;

		[SerializeField]
		private AnimationCurve _scrollToTargetEase;

		[CompilerGenerated]
		private Action m_SequenceEnded;

		private Sequence _unlockSequence;

		private int _previousTier;

		private int _targetTier;

		private bool _reachedTimeGate;

		private bool _isUnlockingTiers;

		private bool _hasQueuedFirstTimeScroll;

		private bool _hasQueuedUnlock;

		private SeasonHuntTierWidget _targetTierWidget;

		public bool HasAnimationToPlay => false;

		public event Action SequenceEnded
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

		public void PrepareSequence(int previousTier, int targetTier, bool reachedTimeGate)
		{
		}

		public void PrepareFirstTimeScroll()
		{
		}

		private void EndSequence()
		{
		}

		public void PlayAnimations()
		{
		}

		private void StartUnlockSequence()
		{
		}

		private void HideCurrentTierDivider()
		{
		}

		private void ShowCurrentTierDivider()
		{
		}

		private IEnumerator WaitToShowCurrentTierDividerRoutine()
		{
			return null;
		}

		private void ShowTierUnlockedOverlay()
		{
		}

		private void ScrollToPreviousTier()
		{
		}

		private void ScrollToTargetTier()
		{
		}

		private Tween DoFirstTimeScroll()
		{
			return null;
		}

		private void EndFirstTimeScroll()
		{
		}

		private void UnlockAllTiers()
		{
		}

		public SeasonHuntTierVisualState GetTierVisualStateOverride(int tierIndex)
		{
			return SeasonHuntTierVisualState.Default;
		}

		private bool IsBeingUnlocked(int tierIndex)
		{
			return false;
		}

		public bool IsTierDisplayedAsCurrent(int tierIndex)
		{
			return false;
		}

		public void HandleTierWidgetBuilt(SeasonHuntTierWidget tierWidget)
		{
		}

		protected void UnlockTier(SeasonHuntTierWidget tierWidget)
		{
		}

		protected virtual void OnSequenceEnded()
		{
		}
	}
}
