using System;
using SYBO.Common;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SYBO.Subway
{
	public class ScrollingSelectorElement : UIRecycleScrollingElement, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
	{
		private const float _interactionChangeThreshold = 50f;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _animationBlendParameter;

		private bool _isPointerOnTop;

		private bool _isPressed;

		private Action _selectedCallback;

		private ScrollingSelector _owner;

		private Vector2 _dragStartPosition;

		public void Initialize(ScrollingSelector owner, Action selectedCallback)
		{
		}

		public void SetDistanceFromCenter(float distance)
		{
		}

		public void Select()
		{
		}

		public void OnPointerDown(PointerEventData eventData)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
		}

		public void OnPointerExit(PointerEventData eventData)
		{
		}

		public void OnPointerUp(PointerEventData eventData)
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
	}
}
