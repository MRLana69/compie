using System.Text;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public abstract class BaseProgressWidget : MonoBehaviour
	{
		private const char ProgressSeparator = '/';

		[SerializeField]
		private TextMeshProUGUI _progressLabel;

		[SerializeField]
		private ProgressBar _progressBar;

		[SerializeField]
		private UnityEvent _onClicked;

		[SerializeField]
		private ProgressVisualStateElements[] _progressVisuals;

		[SerializeField]
		private Animation _animation;

		[SerializeField]
		private AnimationClip _claimButtonPopClip;

		private IRewardProgress _lastDisplayedProgress;

		protected ProgressVisualState _progressState;

		private readonly StringBuilder _progressStringBuilder;

		private int _currentBarTarget;

		private bool _syncProgressText;

		public IRewardProgress CurrentProgress { get; private set; }

		protected abstract IRewardProgress GetCurrentProgress();

		protected abstract IRewardProgress GetLastProgressSnapshot();

		protected abstract bool HasAnyProgress(IRewardProgress progress);

		protected virtual void OnEnable()
		{
		}

		private void Update()
		{
		}

		public void ShowProgress()
		{
		}

		public void PrepareProgressAnimation()
		{
		}

		public void AnimateProgress(float forcedDuration = -1f)
		{
		}

		public void ForceVisualState(ProgressVisualState state)
		{
		}

		protected virtual void LoadAddressableItems()
		{
		}

		protected virtual void SetState(IRewardProgress progress)
		{
		}

		protected virtual void UpdateProgressState(IRewardProgress progress)
		{
		}

		protected virtual void UpdateVisibleElements(IRewardProgress progress)
		{
		}

		private void RefreshVisualState()
		{
		}

		protected virtual (long, long) GetProgressAndTarget(IRewardProgress progress, bool forceFill = false)
		{
			return default;
		}

		private void ShowProgress(IRewardProgress progress, float forcedDuration = -1f, bool immediate = true, bool forceFill = false)
		{
		}

		private void UpdateProgressText(int relativeProgress, int nextTarget)
		{
		}

		private void HandleProgressFinishedAnimating()
		{
		}

		public void PlayClaimButtonPopAnimation()
		{
		}

		public void StopClaimButtonAnimation()
		{
		}

		public void Click()
		{
		}
	}
}
