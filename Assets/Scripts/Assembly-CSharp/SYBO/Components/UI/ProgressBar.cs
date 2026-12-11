using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace SYBO.Components.UI
{
	public class ProgressBar : Progress
	{
		public UnityEvent OnBeginAnimating;

		public UnityEvent OnDoneAnimating;

		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private Color _filledColorTop;

		[SerializeField]
		private Color _filledColorBottom;

		[SerializeField]
		private Image _filledImageTop;

		[SerializeField]
		private Image _filledImageBottom;

		[SerializeField]
		private bool _changeFilledColor;

		[SerializeField]
		[Space]
		private RectMask2D _rectMask;

		[SerializeField]
		private ProgressBarGrowDirection Direction;

		[SerializeField]
		private float _updateEntireBarTime;

		[SerializeField]
		private float _updateBarMinimumTime;

		[SerializeField]
		private AnimationCurve _updateBarCurve;

		private float _updateBarStartTime;

		private float _updateBarEndTime;

		private float _updateFillStartAmount;

		private bool _isUpdatingVisuals;

		private float _forcedAnimationTime;

		private Rect _maxRect;

		private float _currentValue;

		private Color _defaultColorBottom;

		private Color _defaultColorTop;

		public float DisplayedValue => 0f;

		public override void Initialize()
		{
		}

		private void OnRectTransformDimensionsChange()
		{
		}

		protected override void UpdateVisualsImmediate()
		{
		}

		private void UpdateBar()
		{
		}

		private void TrySwapCompletionColor()
		{
		}

		public void RestoreColor()
		{
		}

		protected override void UpdateVisualsAnimated()
		{
		}

		private void Update()
		{
		}

		public void ForceAnimationTime(float time)
		{
		}

		public void Reset()
		{
		}
	}
}
