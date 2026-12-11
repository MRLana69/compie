using System;
using System.Runtime.CompilerServices;
using DG.Tweening;
using SYBO.Common;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MilestoneWidgetController : CacheBehavior
	{
		[SerializeField]
		private string _groupId;

		[SerializeField]
		private MilestoneTickerWidget _milestoneWidget;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private float _hideDuration;

		[SerializeField]
		private float _hideEndY;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private float _showStartX;

		[SerializeField]
		private float _bannerShowDuration;

		[SerializeField]
		private float _bannerShowStartScale;

		[SerializeField]
		private AnimationCurve _bannerShowAlphaCurve;

		[SerializeField]
		private AnimationCurve _bannerShowScaleCurve;

		private RunVariableMilestoneProvider _currentProvider;

		[CompilerGenerated]
		private Action m_OnVisibleStateChanged;

		private Vector2 _startPos;

		public bool Hidden { get; private set; }

		public event Action OnVisibleStateChanged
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

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void UpdateNextMilestone()
		{
		}

		private void HandleMilestoneCompleted(Milestone milestone)
		{
		}

		private void SetToHiddenPosition()
		{
		}

		private void HandleMilestoneCompletedImmediate(Milestone milestone)
		{
		}

		private void CleanUp()
		{
		}

		public void Hide()
		{
		}

		public Tween Show()
		{
			return null;
		}
	}
}
