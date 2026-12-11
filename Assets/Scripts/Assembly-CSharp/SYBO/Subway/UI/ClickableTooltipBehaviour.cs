using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class ClickableTooltipBehaviour : MonoBehaviour
	{
		[SerializeField]
		private SYBOButton _button;

		[SerializeField]
		private TooltipPrefab _tooltip;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
