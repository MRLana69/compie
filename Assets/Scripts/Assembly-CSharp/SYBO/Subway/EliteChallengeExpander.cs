using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class EliteChallengeExpander : MonoBehaviour
	{
		[SerializeField]
		private LayoutElement _layout;

		[SerializeField]
		private RectTransform _content;

		[SerializeField]
		private float _expandTime;

		[SerializeField]
		private float _widgetSize;

		[SerializeField]
		private float _descriptionSize;

		[SerializeField]
		private AnimationCurve _animation;

		private float _value;

		private int _tierCount;

		private ScrollListSnapping _scrollRect;

		private float _startScrollPos;

		public RectTransform Root => null;

		public void Expand()
		{
		}

		private float GetVal()
		{
			return 0f;
		}

		private void SetVal(float t)
		{
		}

		public void Setup(int tierCount, ScrollListSnapping scrollRect)
		{
		}
	}
}
