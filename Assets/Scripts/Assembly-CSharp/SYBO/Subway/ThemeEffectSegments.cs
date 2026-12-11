using DG.Tweening;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class ThemeEffectSegments : ThemeEffectBaseChallenge
	{
		[SerializeField]
		private float _segmentSize;

		[SerializeField]
		private Transform _segmentA;

		[SerializeField]
		private Transform _segmentB;

		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		private float _distanceMultiplierForResetting;

		private float _quarterSegmentSize;

		protected Transform _activeSegment;

		protected Transform _inactiveSegment;

		private Tweener _activationTweener;

		protected float SegmentSize => 0f;

		public override void Initialize(Transform root)
		{
		}

		protected override void StartEffect()
		{
		}

		private void ResetSegmentPosition()
		{
		}

		public override void Stop()
		{
		}

		protected override void OnUpdateActiveEffect()
		{
		}

		protected virtual void OnSegmentSwap()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
