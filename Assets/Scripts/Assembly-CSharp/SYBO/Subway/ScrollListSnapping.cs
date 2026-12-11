using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScrollListSnapping : MonoBehaviour
	{
		private enum ScrollDirection
		{
			Vertical = 0,
			Horizontal = 1
		}

		[SerializeField]
		private RectTransform _scrollListContents;

		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private ScrollDirection _scrollDirection;

		[SerializeField]
		private float _minScrollTime;

		[SerializeField]
		private float _maxScrollTime;

		[SerializeField]
		private float _referenceScrollDistance;

		[SerializeField]
		private AnimationCurve _scrollEase;

		[SerializeField]
		private bool _debug;

		private Vector3[] _reusableCornersArray;

		private Rect _reusableElementRect;

		private RectTransform _viewPort;

		private RectTransform View => null;

		public void ScrollToElement(RectTransform element, float forceDuration = -1f, AnimationCurve forcedCurve = null)
		{
		}

		public Tween DOScroll(float endValue, float duration)
		{
			return null;
		}

		public void SetScrollPos(float value)
		{
		}

		public float GetNormalizedPos()
		{
			return 0f;
		}

		private Tween ScrollToElementVertical(RectTransform element, float forceDuration = -1f, AnimationCurve easing = null)
		{
			return null;
		}

		private Tween ScrollToElementHorizontal(RectTransform element, float forceDuration = -1f, AnimationCurve easing = null)
		{
			return null;
		}

		private float NormalizeScrollDistance(RectTransform viewRect, int axis, float distance)
		{
			return 0f;
		}

		private float GetScrollTime(float targetPos, float currentPos)
		{
			return 0f;
		}
	}
}
