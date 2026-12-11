using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class TooltipBehavior : MonoBehaviour
	{
		public TooltipLocation TooltipLocation;

		[SerializeField]
		private RectTransform _tooltipContainer;

		[SerializeField]
		private SYBOButton _linkedButton;

		private RectTransform _tooltipAnchorPoint;

		public RectTransform AnchorPoint => null;

		public RectTransform Container
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void OnLinkedButtonClick()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
