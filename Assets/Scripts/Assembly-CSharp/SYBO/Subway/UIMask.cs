using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class UIMask : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public Action OnClickedInsideMask;

		public Action OnClickedOutsideMask;

		[SerializeField]
		private Image _mask;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private TextMeshProUGUI _label;

		[SerializeField]
		private float _labelOffset;

		public void SetActive(bool state)
		{
		}

		public void SetSize(Vector2 size)
		{
		}

		public void SetPosition(Vector3 position)
		{
		}

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
