using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SYBO.Components.UI
{
	public abstract class Clickable : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
	{
		private const float _interactionChangeThreshold = 50f;

		[SerializeField]
		private ScrollRect _parentScrollRect;

		[SerializeField]
		private int _clickFrameDelay;

		private float currentDragDistance;

		private bool _didCheckForParentScrollRect;

		private bool _pointerExited;

		protected bool _isPointerOnTop;

		protected bool _isPressed;

		protected bool _isDragging;

		protected bool _interactionChanged;

		private static long _currentFrame;

		private Vector3 _parentScrollRectContentStartPosition;

		private Vector3 _parentScrollRectContentEndPosition;

		public ScrollRect ParentScrollRect
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
		}

		public void OnDrag(PointerEventData eventData)
		{
		}

		public void OnEndDrag(PointerEventData eventData)
		{
		}

		protected abstract void Clicked();

		public abstract void UpdateVisuals();
	}
}
