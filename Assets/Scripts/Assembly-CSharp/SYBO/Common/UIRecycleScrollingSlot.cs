using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public class UIRecycleScrollingSlot : MonoBehaviour
	{
		[SerializeField]
		private LayoutElement _layoutElement;

		public LayoutElement LayoutElement => null;

		public UIRecycleScrollingElement ElementPrefab { get; set; }

		public UIRecycleScrollingElement Element { get; set; }

		public bool IsFilled => false;
	}
}
