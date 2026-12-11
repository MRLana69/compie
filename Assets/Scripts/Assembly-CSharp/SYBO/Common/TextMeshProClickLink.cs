using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SYBO.Common
{
	public class TextMeshProClickLink : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
	{
		public Action<string, int> OnLinkClicked;

		[SerializeField]
		private Camera _camera;

		private TMP_Text _textComponent;

		public void OnPointerClick(PointerEventData eventData)
		{
		}
	}
}
