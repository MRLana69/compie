using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScrollListFrozenElement : MonoBehaviour
	{
		private enum Mode
		{
			Default = 0,
			FreezeBelowMinimum = 1,
			FreezeAboveMaximum = 2
		}

		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private RectTransform _frozenElement;

		[SerializeField]
		private Mode _mode;

		private RectTransform _referenceElement;

		private Rect _viewportWorldRect;

		private Rect _elementWorldRect;

		private Vector3[] _fourCornersArray;

		private void Start()
		{
		}

		public void Initialize(RectTransform referenceElement)
		{
		}

		public void Refresh()
		{
		}

		private void HandleScrollValueChanged(Vector2 scrollPos)
		{
		}

		private void RefreshVisibility()
		{
		}

		private bool RectContains(Rect container, Rect contained)
		{
			return false;
		}
	}
}
