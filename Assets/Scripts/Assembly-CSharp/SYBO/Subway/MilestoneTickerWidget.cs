using System.Text;
using DG.Tweening;
using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.ColorReceivers;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MilestoneTickerWidget : CacheBehavior
	{
		[SerializeField]
		private TextMeshProLocalized _titleText;

		[SerializeField]
		private TMPAutoSizeHelper _autoSizedScoreText;

		[SerializeField]
		private MilestoneColorReceiver _milestoneColorReceiver;

		[SerializeField]
		private ProfileImageLoaderWidget _profileImageLoader;

		[SerializeField]
		private ImageLoader _iconLoader;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private AnimationCurve _fadeCurve;

		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private float _fadeAlpha;

		private RunVariableMilestoneProvider _provider;

		private StringBuilder _scoreStringBuilder;

		private long _lastPointsEarned;

		private long _currentScore;

		private Tweener _currentTween;

		public virtual void Populate(RunVariableMilestoneProvider provider)
		{
		}

		private void PopulateScore()
		{
		}

		private void LoadImage()
		{
		}

		private void ClearImage()
		{
		}

		public void CleanUp()
		{
		}

		private void OnDestroy()
		{
		}

		private void Toggle(bool active)
		{
		}

		private void AnimateAlpha(float target)
		{
		}
	}
}
